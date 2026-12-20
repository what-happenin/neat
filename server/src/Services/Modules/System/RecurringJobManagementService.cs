using System.Text.Json;
using Contracts;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Core.Models;
using DataAccess.Repositories;
using Domain.Dtos.System;
using Domain.Entities.System;
using Hangfire;
using Hangfire.Storage;
using Hangfire.Storage.Monitoring;
using Microsoft.EntityFrameworkCore;
using Services.BackgroundJobs.Scheduling;
using Services.Foundation.Base;

namespace Services.Modules.System
{
    /// <summary>
    /// 周期任务管理服务（定时任务管理 API：配置 CRUD + 调度操作 + 执行历史/统计）
    /// </summary>
    /// <remarks>
    /// [L1 业务模块] 依赖 Hangfire 官方 API 做薄封装（IRecurringJobManager / IMonitoringApi / BackgroundJob），
    /// 不直写 Hangfire 表；配置唯一事实源 = SysRecurringJob 表（DB 优先，appsettings 仅首次种子导入兜底）。
    /// </remarks>
    public class RecurringJobManagementService(Repository repository, ICacheService cacheService,
        IRecurringJobManager recurringJobManager)
        : BaseService(repository, cacheService), IRecurringJobManagementService
    {
        private readonly IRecurringJobManager _recurringJobManager = recurringJobManager;

        /// <summary>监控接口（Hangfire 未注册 IMonitoringApi 到 DI，统一经 JobStorage.Current 获取）</summary>
        private IMonitoringApi MonitoringApi => JobStorage.Current.GetMonitoringApi();

        /// <summary>历史拉取窗口上限（Hangfire 监控接口按索引拉取，取最近窗口内数据内存分页）</summary>
        private const int HistoryWindowSize = 500;

        /// <inheritdoc />
        public async Task<PaginationList<RecurringJobViewDto>> GetPageAsync(PageParameter pageParam, RecurringJobQueryParameter searchParam)
        {
            var query = _repository.Query<SysRecurringJob>(asNoTracking: true);

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim().ToLower();
                query = query.Where(x => (x.DisplayName != null && x.DisplayName.ToLower().Contains(kw))
                                         || x.JobId.ToLower().Contains(kw));
            }

            if (!string.IsNullOrWhiteSpace(searchParam.JobId))
            {
                var jobId = searchParam.JobId.Trim();
                query = query.Where(x => x.JobId.Contains(jobId));
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Tag))
            {
                var tag = searchParam.Tag.Trim();
                query = query.Where(x => x.Tag == tag);
            }

            if (searchParam.Enabled.HasValue)
            {
                var enabled = searchParam.Enabled.Value;
                query = query.Where(x => x.Enabled == enabled);
            }

            if (searchParam.CreatedStart.HasValue)
            {
                var start = searchParam.CreatedStart.Value;
                query = query.Where(x => x.CreatedTime >= start);
            }

            if (searchParam.CreatedEnd.HasValue)
            {
                var end = searchParam.CreatedEnd.Value;
                query = query.Where(x => x.CreatedTime <= end);
            }

            // 排序（沿用批量排序扩展；默认按排序号 + 创建时间倒序）
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "SortOrder,-CreatedTime";
            query = Core.Extensions.LinqExtensions.OrderByBatch(query, orderBy);

            var page = await PaginationList<SysRecurringJob>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, query);

            // 聚合 Hangfire 调度状态（recurring jobs，DB + 状态表两路合并）
            var recurringStates = GetRecurringJobStates();

            var items = page.Items.Select(x => ToViewDto(x, recurringStates)).ToList();
            return new PaginationList<RecurringJobViewDto>(page.TotalCount, page.PageIndex, page.PageSize, items);
        }

        /// <inheritdoc />
        public Task<List<RecurringJobCatalogDto>> GetCatalogAsync()
        {
            var items = RecurringJobCatalog.All
                .Select(x => new RecurringJobCatalogDto
                {
                    JobId = x.JobId,
                    DisplayName = x.DisplayName,
                    Tag = x.Tag,
                    Description = x.Description,
                })
                .ToList();

            return Task.FromResult(items);
        }

        /// <inheritdoc />
        public async Task<RecurringJobViewDto> AddAsync(RecurringJobSaveDto dto)
        {
            var jobId = dto.JobId?.Trim();
            if (string.IsNullOrWhiteSpace(jobId))
            {
                throw new ResponseException("任务 ID 不能为空");
            }

            // 仅允许已注册目录中的 JobId（注册器 switch 可分发）
            var catalog = RecurringJobCatalog.Get(jobId);
            if (catalog == null || !catalog.Registered)
            {
                throw new ResponseException($"任务 ID（{jobId}）不在可调度目录中，无法新增");
            }

            if (string.IsNullOrWhiteSpace(dto.Cron))
            {
                throw new ResponseException("Cron 表达式不能为空");
            }

            var exists = await _repository.ExistsAsync<SysRecurringJob>(x => x.JobId == jobId);
            if (exists)
            {
                throw new ResponseException($"任务 ID（{jobId}）已存在");
            }

            var entity = new SysRecurringJob
            {
                JobId = jobId,
                DisplayName = string.IsNullOrWhiteSpace(dto.DisplayName) ? catalog.DisplayName : dto.DisplayName.Trim(),
                Description = Clear(dto.Description),
                Remark = Clear(dto.Remark),
                Tag = Clear(dto.Tag) ?? catalog.Tag,
                Cron = dto.Cron.Trim(),
                Enabled = dto.Enabled,
                TimeoutSeconds = dto.TimeoutSeconds <= 0 ? 600 : dto.TimeoutSeconds,
                MaxRetry = dto.MaxRetry < 0 ? 3 : dto.MaxRetry,
                ArgsJson = SerializeArgs(dto.Args),
                SortOrder = dto.SortOrder,
            };

            await _repository.AddAsync(entity);

            // 同步注册到调度器（启用 → AddOrUpdate；停用 → 移除）
            SyncScheduler(entity);

            return ToViewDto(entity, GetRecurringJobStates());
        }

        /// <inheritdoc />
        public async Task<RecurringJobViewDto> UpdateAsync(int id, RecurringJobSaveDto dto)
        {
            var entity = await _repository.QueryAsync<SysRecurringJob>(x => x.Id == id)
                         ?? throw new ResponseException("定时任务不存在或已被删除");

            if (dto.Cron != null && string.IsNullOrWhiteSpace(dto.Cron))
            {
                throw new ResponseException("Cron 表达式不能为空");
            }

            if (!string.IsNullOrWhiteSpace(dto.DisplayName))
            {
                entity.DisplayName = dto.DisplayName.Trim();
            }

            if (dto.Description != null)
            {
                entity.Description = Clear(dto.Description);
            }

            if (dto.Remark != null)
            {
                entity.Remark = Clear(dto.Remark);
            }

            if (dto.Tag != null)
            {
                entity.Tag = Clear(dto.Tag);
            }

            if (dto.Cron != null && !string.IsNullOrWhiteSpace(dto.Cron))
            {
                entity.Cron = dto.Cron.Trim();
            }

            entity.Enabled = dto.Enabled;
            entity.TimeoutSeconds = dto.TimeoutSeconds <= 0 ? entity.TimeoutSeconds : dto.TimeoutSeconds;
            entity.MaxRetry = dto.MaxRetry < 0 ? entity.MaxRetry : dto.MaxRetry;
            entity.SortOrder = dto.SortOrder;
            if (dto.Args != null)
            {
                entity.ArgsJson = SerializeArgs(dto.Args);
            }

            await _repository.SaveAsync();

            // 同步调度器
            SyncScheduler(entity);

            return ToViewDto(entity, GetRecurringJobStates());
        }

        /// <inheritdoc />
        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.QueryAsync<SysRecurringJob>(x => x.Id == id)
                         ?? throw new ResponseException("定时任务不存在或已被删除");

            // 从调度器移除（仅删调度，不影响已生成的执行历史）
            _recurringJobManager.RemoveIfExists(entity.JobId);

            await _repository.DeleteAsync<SysRecurringJob>(x => x.Id == id);
        }

        /// <inheritdoc />
        public async Task TriggerAsync(int id)
        {
            var entity = await _repository.QueryAsync<SysRecurringJob>(x => x.Id == id)
                         ?? throw new ResponseException("定时任务不存在或已被删除");
            if (!entity.Enabled)
            {
                throw new ResponseException("任务已停用，无法立即执行（请先启用）");
            }

            _recurringJobManager.Trigger(entity.JobId);
        }

        /// <inheritdoc />
        public async Task<PaginationList<RecurringJobHistoryDto>> GetHistoryPageAsync(PageParameter pageParam, RecurringJobHistoryQueryParameter searchParam)
        {
            // 从监控接口拉取最近窗口（成功 + 失败），内存统一过滤、排序、分页
            var succeeded = MonitoringApi.SucceededJobs(0, HistoryWindowSize)
                .Select(kv => new RecurringJobHistoryDto
                {
                    JobId = kv.Key ?? string.Empty,
                    TaskId = ResolveTaskId(kv.Key),
                    DisplayName = ResolveDisplayName(kv.Key, kv.Value),
                    RunAt = FormatTime(kv.Value.SucceededAt),
                    Status = "success",
                    DurationMs = kv.Value.TotalDuration,
                });

            var failed = MonitoringApi.FailedJobs(0, HistoryWindowSize)
                .Select(kv => new RecurringJobHistoryDto
                {
                    JobId = kv.Key ?? string.Empty,
                    TaskId = ResolveTaskId(kv.Key),
                    DisplayName = ResolveDisplayName(kv.Key, kv.Value),
                    RunAt = FormatTime(kv.Value.FailedAt),
                    Status = "failed",
                    DurationMs = null,
                    Exception = BuildExceptionSummary(kv.Value.ExceptionDetails, kv.Value.ExceptionMessage),
                });

            var all = succeeded.Concat(failed).ToList();

            // 筛选
            if (!string.IsNullOrWhiteSpace(searchParam.TaskId))
            {
                var taskId = searchParam.TaskId.Trim();
                all = all.Where(x => x.TaskId == taskId || x.DisplayName.Contains(taskId)).ToList();
            }

            if (searchParam.RunStatus is "success" or "failed")
            {
                var status = searchParam.RunStatus;
                all = all.Where(x => x.Status == status).ToList();
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim().ToLower();
                all = all.Where(x => x.JobId.ToLower().Contains(kw) || x.DisplayName.ToLower().Contains(kw)).ToList();
            }

            if (searchParam.RunStart.HasValue)
            {
                var start = searchParam.RunStart.Value;
                all = all.Where(x => DateTime.TryParse(x.RunAt, out var t) && t >= start).ToList();
            }

            if (searchParam.RunEnd.HasValue)
            {
                var end = searchParam.RunEnd.Value;
                all = all.Where(x => DateTime.TryParse(x.RunAt, out var t) && t <= end).ToList();
            }

            // 时间倒序分页
            all = all
                .Where(x => DateTime.TryParse(x.RunAt, out _))
                .OrderByDescending(x => x.RunAt)
                .ToList();

            var total = all.Count;
            var items = all
                .Skip((pageParam.PageIndex - 1) * pageParam.PageSize)
                .Take(pageParam.PageSize)
                .ToList();

            return PaginationList<RecurringJobHistoryDto>.Create(pageParam.PageIndex, pageParam.PageSize, total, items);
        }

        /// <inheritdoc />
        public Task RequeueAsync(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
            {
                throw new ResponseException("作业 ID 不能为空");
            }

            BackgroundJob.Requeue(jobId);
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public async Task<RecurringJobStatsDto> GetStatsAsync()
        {
            var total = await _repository.CountAsync<SysRecurringJob>(_ => true);
            var enabled = await _repository.CountAsync<SysRecurringJob>(x => x.Enabled);

            var successful = MonitoringApi.SucceededJobs(0, HistoryWindowSize).Select(x => x.Value).ToList();
            var failedList = MonitoringApi.FailedJobs(0, HistoryWindowSize).Select(x => x.Value).ToList();

            var totalRuns = successful.Count + failedList.Count;
            var today = DateTime.Now.Date;
            var todayRuns = CountInWindow(successful.Select(x => x.SucceededAt), today, today.AddDays(1))
                            + CountInWindow(failedList.Select(x => x.FailedAt), today, today.AddDays(1));

            var sevenDaysAgo = DateTime.Now.AddDays(-7);
            var failed7d = failedList.Count(x => x.FailedAt >= sevenDaysAgo);

            var durations = successful.Where(x => x.TotalDuration is > 0).Select(x => x.TotalDuration!.Value).ToList();
            var avg = durations.Count > 0 ? durations.Average() : 0;

            return new RecurringJobStatsDto
            {
                Total = total,
                Enabled = enabled,
                TotalRuns = totalRuns,
                TodayRuns = todayRuns,
                Failed7d = failed7d,
                AvgDurationMs = Math.Round(avg, 2),
            };
        }

        /* ---------------- private helpers ---------------- */

        private void SyncScheduler(SysRecurringJob entity)
        {
            if (entity.Enabled && !string.IsNullOrWhiteSpace(entity.Cron))
            {
                // 在线改 Cron/启用：AddOrUpdate 覆盖或新建
                HangfireJobRegistrar.RegisterRecurringJobs(_recurringJobManager, [entity],
                    Microsoft.Extensions.Logging.Abstractions.NullLogger.Instance);
            }
            else
            {
                _recurringJobManager.RemoveIfExists(entity.JobId);
            }
        }

        /// <summary>
        /// 读取全部周期任务的 Hangfire 实时调度状态（RecurringJobDto 列表 → 按 Id 字典）
        /// </summary>
        private Dictionary<string, RecurringJobDto> GetRecurringJobStates()
        {
            using var connection = JobStorage.Current.GetConnection();
            return connection.GetRecurringJobs()
                .ToDictionary(x => x.Id, x => x, StringComparer.OrdinalIgnoreCase);
        }

        private static RecurringJobViewDto ToViewDto(SysRecurringJob entity, IReadOnlyDictionary<string, RecurringJobDto> states)
        {
            RecurringJobDto? state = null;
            if (states.TryGetValue(entity.JobId, out var s))
            {
                state = s;
            }

            var lastResult = state?.LastJobState;
            string result = lastResult switch
            {
                "Succeeded" => "success",
                "Failed" => "failed",
                _ => "none",
            };

            return new RecurringJobViewDto
            {
                Id = entity.Id,
                JobId = entity.JobId,
                DisplayName = string.IsNullOrWhiteSpace(entity.DisplayName) ? entity.JobId : entity.DisplayName,
                Description = entity.Description,
                Remark = entity.Remark,
                Tag = entity.Tag,
                Cron = entity.Cron,
                Enabled = entity.Enabled,
                TimeoutSeconds = entity.TimeoutSeconds,
                MaxRetry = entity.MaxRetry,
                Args = DeserializeArgs(entity.ArgsJson),
                SortOrder = entity.SortOrder,
                CreatedAt = entity.CreatedTime,
                LastRunAt = state?.LastExecution.HasValue == true ? FormatTime(state.LastExecution) : null,
                LastRunResult = result,
                NextRunAt = state?.NextExecution.HasValue == true ? FormatTime(state.NextExecution) : null,
                LastError = result == "failed" ? "上次执行失败，可在执行历史查看详情" : null,
                RunCount = 0,
                SuccessRate = 0,
            };
        }

        private static string FormatTime(DateTime? time)
            => time.HasValue ? time.Value.ToString("yyyy-MM-dd HH:mm:ss") : string.Empty;

        private string? ResolveTaskId(string? jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
            {
                return null;
            }

            // Hangfire 一次性作业 jobId 形如 "123:456"；周期任务触发形如 "recurring:xxx"。按冒号取首段
            var idx = jobId.IndexOf(':');
            var segment = idx > 0 ? jobId[..idx] : jobId;

            var catalog = RecurringJobCatalog.Get(segment);
            return catalog != null ? segment : null;
        }

        private string ResolveDisplayName(string? jobId, object? dto = null)
        {
            if (!string.IsNullOrWhiteSpace(jobId))
            {
                var idx = jobId.IndexOf(':');
                var segment = idx > 0 ? jobId[..idx] : jobId;
                var catalog = RecurringJobCatalog.Get(segment);
                if (catalog != null)
                {
                    return catalog.DisplayName;
                }
            }

            return jobId ?? string.Empty;
        }

        private static string? BuildExceptionSummary(string? exceptionDetails, string? exceptionMessage)
        {
            if (!string.IsNullOrWhiteSpace(exceptionDetails))
            {
                return exceptionDetails.Length > 500 ? exceptionDetails[..500] + "…" : exceptionDetails;
            }

            return !string.IsNullOrWhiteSpace(exceptionMessage) ? exceptionMessage : null;
        }

        private static int CountInWindow(IEnumerable<DateTime?> times, DateTime start, DateTime end)
            => times.Count(t => t.HasValue && t.Value >= start && t.Value < end);

        private static string? Clear(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static string? SerializeArgs(List<RecurringJobArgDto>? args)
        {
            if (args == null || args.Count == 0)
            {
                return null;
            }

            var dict = args.Where(a => !string.IsNullOrWhiteSpace(a.Key))
                .ToDictionary(a => a.Key.Trim(), a => a.Value ?? string.Empty);
            return dict.Count > 0 ? JsonSerializer.Serialize(dict) : null;
        }

        private static List<RecurringJobArgDto> DeserializeArgs(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            try
            {
                var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                return dict == null
                    ? []
                    : dict.Select(kv => new RecurringJobArgDto { Key = kv.Key, Value = kv.Value }).ToList();
            }
            catch (JsonException)
            {
                return [];
            }
        }
    }
}