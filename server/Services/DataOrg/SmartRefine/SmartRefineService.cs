using System;
using System.Threading.Tasks;
using IServices;
using Model.Dtos.DataOrg;
using Model.Dtos.DataOrg.SmartRefine;
using Model.Entities.DataOrg;
using Model.Enums.System;
using Newtonsoft.Json;
using Services.DataOrg.SmartRefine.Processors;
using Services.DataOrg.SmartRefine.Processors.Llm;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Common.Infrastructure.Storage;
using Common.Infrastructure.IO.Abstractions;
using Model.Entities.System;
using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Constants;
using Model.Dtos.System;
using Model.Abstractions.Dtos;
using DBFactory.Database;
using Common.Enums;
using Microsoft.EntityFrameworkCore;
using DBFactory.Extensions;
using Common.Helpers;
using Common.Infrastructure.AI.Abstractions.Chat;
using System.IO.Compression;
using System.Xml.Linq;
using System.Text;
using Common.Infrastructure.Urls;
using Common.Infrastructure.Parsing;
using Services.DataOrg.SmartRefine.Loaders;
using Services.DataOrg.SmartRefine.Orchestrators;
using Services.DataOrg.SmartRefine.Analyzers;
using Services.DataOrg.SmartRefine.Constants;

namespace Services.DataOrg.SmartRefine
{
    public class SmartRefineService : ISmartRefineService
    {
        private readonly IJobService _jobService;
        private readonly IDbContextFactory _contextFactory;
        private readonly ILogger<SmartRefineService> _logger;
        private readonly LlmRefineProcessor _llmProcessor;
        private readonly RuleRefineProcessor _ruleProcessor;
        private readonly IFileAssetService _fileAssetService;
        private readonly IFileStorage _fileStorage;
        private readonly IRealtimeService _realtimeService;
        private readonly IChatClient _chatClient;
        private readonly SourceDataLoader _sourceDataLoader;
        private readonly RefineJobOrchestrator _orchestrator;
        private readonly TemplateAnalyzer _templateAnalyzer;

        public SmartRefineService(
            IJobService jobService,
            IDbContextFactory contextFactory,
            ILogger<SmartRefineService> logger,
            LlmRefineProcessor llmProcessor,
            RuleRefineProcessor ruleProcessor,
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IRealtimeService realtimeService,
            IChatClient chatClient,
            SourceDataLoader sourceDataLoader,
            RefineJobOrchestrator orchestrator,
            TemplateAnalyzer templateAnalyzer)
        {
            _jobService = jobService;
            _contextFactory = contextFactory;
            _logger = logger;
            _llmProcessor = llmProcessor;
            _ruleProcessor = ruleProcessor;
            _fileAssetService = fileAssetService;
            _fileStorage = fileStorage;
            _realtimeService = realtimeService;
            _chatClient = chatClient;
            _sourceDataLoader = sourceDataLoader;
            _orchestrator = orchestrator;
            _templateAnalyzer = templateAnalyzer;
        }

        public async Task<long> CreateRefineJobAsync(SmartRefineJobMeta meta, long userId)
        {
            // 1. 模板快照逻辑 (Template Snapshot)
            if (meta.TemplateId.HasValue)
            {
                using var context = _contextFactory.CreateContext(WriteRoRead.Read);
                var template = await context.Set<RefineTemplate>().FindAsync(meta.TemplateId.Value);
                
                if (template != null)
                {
                    // 初始化 Config
                    if (meta.Config == null) meta.Config = new RefineConfig();

                    // 复制 Prompt
                    if (!string.IsNullOrEmpty(template.PromptContent))
                    {
                        meta.Config.PromptTemplate = template.PromptContent;
                    }

                    // 复制字段定义 (ResultSchema -> TargetFields)
                    if (!string.IsNullOrEmpty(template.ResultSchema))
                    {
                        try 
                        {
                            var fields = JsonConvert.DeserializeObject<List<TemplateField>>(template.ResultSchema);
                            if (fields != null)
                            {
                                meta.Config.TargetFields = fields;
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to parse ResultSchema for Template {TemplateId}", meta.TemplateId);
                        }
                    }
                    
                    // 记录快照来源名称 (可选)
                    meta.Config.TemplateName = template.Name; 
                }
            }

            // 预处理文件列表 (统一到 SourceFileIds)
            if (meta.SourceFileIds == null || !meta.SourceFileIds.Any())
            {
                if (meta.SourceFileId > 0)
                    meta.SourceFileIds = new List<long> { meta.SourceFileId };
                else
                    meta.SourceFileIds = new List<long>();
            }

            // 2. 创建任务 (挂起状态)
            // 先创建 Job 以便获取 JobId，但此时 Status 仍为 Pending
            var job = await _jobService.CreateJobAsync("DataOrg.SmartRefine", (int)userId, 0, JsonConvert.SerializeObject(meta));
            
            return job.Id;
        }

        public async Task ExecuteRefineJobAsync(long jobId)
        {
            string? userId = null;
            try
            {
                // 1. 获取并验证任务
                var (job, meta, uid) = await GetAndValidateJobAsync(jobId);
                if (job == null || meta == null) return;
                userId = uid;

                if (!string.IsNullOrEmpty(userId))
                    await SendLogAsync(userId, jobId, "任务开始执行");

                // 2. 选择处理器
                IRefineProcessor processor = meta.Config.ProcessorType == "Rule" ? _ruleProcessor : _llmProcessor;

                // 3. 读取源文件
                var allDataRows = await _sourceDataLoader.LoadSourceDataAsync(jobId, meta, userId);
                if (allDataRows == null || allDataRows.Count == 0)
                {
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "所有文件解析结果均为空");
                    return;
                }

                // 4. 批量处理数据
                await _orchestrator.ProcessDataInBatchesAsync(jobId, meta, allDataRows, processor, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "执行整理任务失败 {JobId}", jobId);
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, $"系统异常: {ex.Message}");
            }
        }

        #region 私有辅助方法 (Private Helper Methods)

        /// <summary>
        /// 获取并验证任务元数据
        /// </summary>
        private async Task<(Job? job, SmartRefineJobMeta? meta, string? userId)> GetAndValidateJobAsync(long jobId)
        {
            var job = await _jobService.GetAsync(jobId);
            if (job == null) return (null, null, null);

            if (string.IsNullOrEmpty(job.MetaJson))
            {
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "任务元数据为空");
                return (job, null, null);
            }

            var meta = JsonConvert.DeserializeObject<SmartRefineJobMeta>(job.MetaJson);
            if (meta == null)
            {
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "无法解析任务元数据");
                return (job, null, null);
            }

            await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Running, startedAt: DateTime.Now);

            // 确定用户 ID (支持匿名 ClientId)
            // 优先使用真实的 CreateId (如果非 0/非空)
            // 如果是匿名用户 (CreateId=0)，则使用 ClientId
            var userId = job.CreateId.ToString();
            
            // 假设 0 或 "0" 代表匿名/系统用户
            bool isAnonymous = job.CreateId <= 0; 
            
            if (isAnonymous && !string.IsNullOrEmpty(meta.ClientId))
            {
                userId = meta.ClientId;
            }

            return (job, meta, userId);
        }


        
        public async Task<RefineResult> TestRefineAsync(object sourceData, RefineConfig config)
        {
            IRefineProcessor processor = config.ProcessorType == "Rule" ? _ruleProcessor : _llmProcessor;
            return await processor.ProcessAsync(sourceData, config);
        }

        private async Task SendLogAsync(string? userId, long jobId, string message)
        {
            if (string.IsNullOrEmpty(userId))
            {
                // 记录日志到系统日志作为兜底
                _logger.LogWarning("[SmartRefine] SendLogAsync Skip: userId is null/empty. JobId={JobId}, Msg={Msg}", jobId, message);
                return;
            }

            try
            {
                await _realtimeService.SendToUserAsync(userId, "job.log", new
                {
                    jobId,
                    msg = message,
                    time = DateTime.Now.ToString("HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                // 避免日志发送失败影响主流程
                _logger.LogError(ex, "[SmartRefine] SendLogAsync Failed. UserId={UserId}, JobId={JobId}", userId, jobId);
            }
        }

        #endregion

        /// <summary>
        /// 获取任务详情
        /// </summary>
        public async Task<SmartRefineJobDto?> GetJobDetailsAsync(long jobId)
        {
            using var context = _contextFactory.CreateContext(WriteRoRead.Read);
            var job = await context.Set<Job>().FirstOrDefaultAsync(x => x.Id == jobId);
            if (job == null) return null;

            var dto = new SmartRefineJobDto
            {
                Id = job.Id,
                JobType = job.JobCategory,
                Status = job.Status,
                CreateTime = job.CreatedTime,
                StartTime = job.StartedAt,
                EndTime = job.FinishedAt,
                Progress = job.Progress,
                Total = job.Total,
                Succeeded = job.Succeeded,
                Failed = job.Failed,
                ResultMessage = job.MetaJson,
            };

            if (!string.IsNullOrEmpty(job.MetaJson))
            {
                try
                {
                    var meta = JsonConvert.DeserializeObject<SmartRefineJobMeta>(job.MetaJson);
                    if (meta != null)
                    {
                        dto.TemplateName = meta.Config?.TemplateName;
                        dto.FileCount = meta.SourceFileIds?.Count ?? (meta.SourceFileId > 0 ? 1 : 0);
                    }
                }
                catch { }
            }

            return dto;
        }

        /// <summary>
        /// 获取任务统计数据
        /// </summary>
        public async Task<RefineTaskStatsDto?> GetTaskStatisticsAsync(long jobId)
        {
            using var context = _contextFactory.CreateContext(WriteRoRead.Read);
            var job = await context.Set<Job>().FirstOrDefaultAsync(x => x.Id == jobId);
            if (job == null) return null;

            var items = await context.Set<JobItem>().Where(x => x.JobId == jobId).ToListAsync();

            var stats = new RefineTaskStatsDto
            {
                Total = items.Count,
                Success = items.Count(x => x.Status == JobItemStatus.Succeeded),
                Failed = items.Count(x => x.Status == JobItemStatus.Failed)
            };

            // Error Distribution
            var errorCounts = new Dictionary<string, int>();
            foreach (var item in items)
            {
                if (item.Status == JobItemStatus.Failed && !string.IsNullOrEmpty(item.IssuesJson))
                {
                    try 
                    {
                        var issues = JsonConvert.DeserializeObject<List<RefineIssue>>(item.IssuesJson);
                        if (issues != null)
                        {
                            foreach (var issue in issues)
                            {
                                var key = issue.Code ?? "Unknown";
                                if (!errorCounts.ContainsKey(key)) errorCounts[key] = 0;
                                errorCounts[key]++;
                            }
                        }
                    } catch {}
                }
            }

            if (stats.Failed > 0)
            {
                foreach (var kvp in errorCounts)
                {
                    stats.ErrorDistribution.Add(new RefineErrorStatsDto
                    {
                        Type = kvp.Key,
                        Count = kvp.Value,
                        Percent = Math.Round((double)kvp.Value / stats.Failed * 100, 1)
                    });
                }
                
                // Sort by count descending
                stats.ErrorDistribution = stats.ErrorDistribution.OrderByDescending(x => x.Count).ToList();
            }

            return stats;
        }

        /// <summary>
        /// 获取全局看板统计数据
        /// </summary>
        public async Task<RefineDashboardStatsDto> GetGlobalStatisticsAsync(long userId, int days = 7)
        {
            using var context = _contextFactory.CreateContext(WriteRoRead.Read);
            long uid = userId;
            
            // 计算时间范围
            var startDate = DateTime.Today.AddDays(-(days - 1));

            // 1. 获取时间范围内的任务
            var jobs = await context.Set<Job>()
                .Where(x => x.JobCategory == "DataOrg.SmartRefine" && x.CreateId == uid && !x.IsDeleted)
                .Where(x => x.CreatedTime >= startDate)
                .OrderByDescending(x => x.CreatedTime)
                .ToListAsync();

            var stats = new RefineDashboardStatsDto
            {
                TotalTasks = jobs.Count,
                AverageDurationSeconds = 0,
                SuccessRate = 0,
                EstimatedLaborSavedHours = 0
            };

            if (jobs.Count == 0) return stats;

            // 2. 基础统计
            long totalItems = jobs.Sum(x => x.Total);
            long successItems = jobs.Sum(x => x.Succeeded);
            
            // 修改：成功率改为按任务计算，且包含部分成功
            if (jobs.Count > 0)
            {
                long successJobs = jobs.Count(x => x.Status == JobStatus.Succeeded || x.Status == JobStatus.PartiallySucceeded);
                stats.SuccessRate = Math.Round((double)successJobs / jobs.Count * 100, 2);
            }

            // if (totalItems > 0)
            //    stats.SuccessRate = Math.Round((double)successItems / totalItems * 100, 2);

            // 耗时 (Job 级别平均)
            var finishedJobs = jobs.Where(x => x.FinishedAt.HasValue && x.StartedAt.HasValue).ToList();
            if (finishedJobs.Any())
            {
                stats.AverageDurationSeconds = Math.Round(finishedJobs.Average(x => (x.FinishedAt!.Value - x.StartedAt!.Value).TotalSeconds), 2);
            }
            
            // 预估节省人工 (假设人工处理一条数据平均需要 3 分钟)
            // TODO: 后续可将此系数做成可配置项
            double secondsPerItem = 180; 
            double totalSavedSeconds = successItems * secondsPerItem;
            stats.EstimatedLaborSavedHours = Math.Round(totalSavedSeconds / 3600, 1);

            // 3. 趋势 (Daily Trend) - 补全日期
            var trendDict = jobs
                .GroupBy(x => x.CreatedTime.Date)
                .ToDictionary(g => g.Key, g => new RefineDailyStatsDto 
                {
                    Date = g.Key.ToString("MM-dd"),
                    // 修复 Total 可能为 0 的问题：取 Max(Total, Success + Failed)
                    Total = Math.Max(g.Sum(x => x.Total), g.Sum(x => x.Succeeded) + g.Sum(x => x.Failed)),
                    Success = g.Sum(x => x.Succeeded),
                    Failed = g.Sum(x => x.Failed)
                });
            
            var trendList = new List<RefineDailyStatsDto>();
            // 循环生成每天的数据，确保图表 X 轴连续
            for (int i = 0; i < days; i++)
            {
                var date = startDate.AddDays(i);
                if (trendDict.TryGetValue(date, out var dto))
                {
                    trendList.Add(dto);
                }
                else
                {
                    trendList.Add(new RefineDailyStatsDto 
                    { 
                        Date = date.ToString("MM-dd"),
                        Total = 0, Success = 0, Failed = 0 
                    });
                }
            }
            stats.WeeklyTrend = trendList;

            // 4. Top 错误 (仅统计最近 20 个失败/部分失败的任务，避免全量扫描 JobItem)
            var failedJobIds = jobs
                .Where(x => x.Status == JobStatus.Failed || x.Status == JobStatus.PartiallySucceeded)
                .Take(20)
                .Select(x => x.Id)
                .ToList();

            if (failedJobIds.Any())
            {
                var issues = await context.Set<JobItem>()
                    .Where(x => failedJobIds.Contains(x.JobId) && x.Status == JobItemStatus.Failed && x.IssuesJson != null)
                    .Select(x => x.IssuesJson)
                    .ToListAsync();

                foreach (var json in issues)
                {
                    if (string.IsNullOrEmpty(json)) continue;
                    try 
                    {
                        var list = JsonConvert.DeserializeObject<List<RefineIssue>>(json);
                        if (list != null)
                        {
                            foreach (var issue in list)
                            {
                                var key = issue.Code ?? "Unknown";
                                if (!stats.TopErrorTypes.ContainsKey(key)) stats.TopErrorTypes[key] = 0;
                                stats.TopErrorTypes[key]++;
                            }
                        }
                    } catch {}
                }
                
                // Sort and take top 5
                stats.TopErrorTypes = stats.TopErrorTypes.OrderByDescending(x => x.Value).Take(5).ToDictionary(x => x.Key, x => x.Value);
            }

            return stats;
        }

        /// <summary>
        /// 获取任务结果预览 (分页)
        /// </summary>
        public async Task<SmartRefineResultDto?> GetPagedResultAsync(long jobId, SmartRefineResultQuery query)
        {
            var job = await _jobService.GetAsync(jobId);
            if (job == null) return null;

            // 使用 EF Core 直接查询，避免 Service 间的横向调用
            using var context = _contextFactory.CreateContext(WriteRoRead.Read);
            var q = context.Set<JobItem>()
                           .WhereJobId(jobId)
                           .WhereStatus(query.Status);

            // 排序 (默认按 Id)
            q = q.OrderBy(x => x.Id);

            var pagedList = await PaginationList<JobItem>.CreateAsync(query.PageIndex, query.PageSize, q);
            
            var rows = new List<Dictionary<string, object>>();
            
            // 包含 "Issues" 列如果状态是 Failed 或 All
            bool includeIssues = query.Status <= 0 || query.Status == (int)JobItemStatus.Failed;

            // 1. 解析所有行
            var rawRows = new List<Dictionary<string, object>>();
            foreach (var item in pagedList.Items)
            {
                var rowData = ParseJobItem(item);
                if (rowData != null)
                {
                    // 添加状态列以便在混合视图中查看
                    rowData["_Status"] = item.Status.ToString();
                    rawRows.Add(rowData);
                }
            }

            // 2. 规范化行数据 (统一 Key 大小写并补全缺失列)
            rows = NormalizeRows(rawRows);

            // 3. 生成 Columns
            var columns = new List<Dictionary<string, string>>();
            if (rows.Count > 0)
            {
                // 使用第一行的数据生成列 (因为已经规范化，所有行的 Key 结构是一致的)
                var firstRow = rows[0];
                foreach (var key in firstRow.Keys)
                {
                    if (key == "_Error" || key == "_Status") continue; // 跳过系统列

                    columns.Add(new Dictionary<string, string> 
                    { 
                        { "prop", key }, 
                        { "label", key } 
                    });
                }
                
                // 添加系统列
                columns.Add(new Dictionary<string, string> { { "prop", "_Status" }, { "label", "状态" } });
                if (includeIssues)
                {
                    columns.Add(new Dictionary<string, string> { { "prop", "_Error" }, { "label", "错误信息" } });
                }
            }

            return new SmartRefineResultDto
            {
                Total = job.Total,
                Success = job.Succeeded,
                Failed = job.Failed,
                Status = job.Status.ToString(),
                Progress = job.Progress,
                PagedTotal = pagedList.TotalCount,
                Columns = columns,
                Rows = rows
            };
        }

        /// <summary>
        /// 获取任务结果用于导出 (全量)
        /// </summary>
        public async Task<List<Dictionary<string, object>>> GetExportDataAsync(long jobId)
        {
            // 使用 EF Core 直接查询，避免 Service 间的横向调用
            using var context = _contextFactory.CreateContext(WriteRoRead.Read);
            var successItems = await context.Set<JobItem>()
                                            .WhereJobId(jobId)
                                            .WhereSucceeded()
                                            .OrderBy(x => x.Id)
                                            .ToListAsync();

            var rawRows = new List<Dictionary<string, object>>();
            foreach (var item in successItems)
            {
                if (!string.IsNullOrEmpty(item.ResultJson))
                {
                    try
                    {
                        var row = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.ResultJson);
                        if (row != null)
                        {
                            rawRows.Add(row);
                        }
                    }
                    catch { }
                }
            }

            // 规范化数据 (统一大小写，补全缺失字段)
            return NormalizeRows(rawRows);
        }

        /// <summary>
        /// 规范化行数据：统一 Key 大小写 (CamelCase)，并补全缺失的字段
        /// </summary>
        private List<Dictionary<string, object>> NormalizeRows(List<Dictionary<string, object>> rawRows)
        {
            if (rawRows == null || rawRows.Count == 0) return new List<Dictionary<string, object>>();

            // 1. 收集所有唯一的 Key (忽略大小写)
            var distinctKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in rawRows)
            {
                foreach (var key in row.Keys)
                {
                    distinctKeys.Add(key);
                }
            }

            // 2. 构建规范化的行
            var normalizedRows = new List<Dictionary<string, object>>();
            foreach (var rawRow in rawRows)
            {
                var newRow = new Dictionary<string, object>();
                // 创建不区分大小写的字典以便查找
                var rawRowCaseInsensitive = new Dictionary<string, object>(rawRow, StringComparer.OrdinalIgnoreCase);

                foreach (var key in distinctKeys)
                {
                    // 跳过系统字段的规范化 (保持原样)
                    if (key.StartsWith("_"))
                    {
                        if (rawRowCaseInsensitive.TryGetValue(key, out var val))
                        {
                            newRow[key] = val;
                        }
                        continue;
                    }

                    // 统一转首字母小写 (CamelCase)
                    var standardizedKey = char.ToLower(key[0]) + key.Substring(1);
                    
                    if (rawRowCaseInsensitive.TryGetValue(key, out var value))
                    {
                        newRow[standardizedKey] = value;
                    }
                    else
                    {
                        // 补全缺失字段为 null，避免 MiniExcel 导出报错
                        newRow[standardizedKey] = null; 
                    }
                }
                normalizedRows.Add(newRow);
            }

            return normalizedRows;
        }

        private Dictionary<string, object>? ParseJobItem(JobItem item)
        {
            Dictionary<string, object>? rowData = null;

            if (item.Status == JobItemStatus.Succeeded && !string.IsNullOrEmpty(item.ResultJson))
            {
                try 
                {
                    rowData = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.ResultJson);
                }
                catch { /* Ignore parse error */ }
            }
            else if (item.Status == JobItemStatus.Failed)
            {
                // 对于失败的项，尝试显示原始 payload + 错误
                try
                {
                    if (!string.IsNullOrEmpty(item.PayloadJson))
                    {
                        rowData = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.PayloadJson);
                    }
                }
                catch { }

                if (rowData == null) rowData = new Dictionary<string, object>();
                
                // 添加错误信息
                if (!string.IsNullOrEmpty(item.IssuesJson))
                {
                    rowData["_Error"] = item.IssuesJson; 
                }
            }
            return rowData;
        }
        public async Task<TemplateAnalysisResult> AnalyzeTemplateAsync(long fileId)
        {
            return await _templateAnalyzer.AnalyzeAsync(fileId);
        }

        // public async Task<PagedResult<SmartRefineJobDto>> GetMyJobsAsync(long userId, SmartRefineJobQuery query)
        // {
        //     using var context = _contextFactory.CreateContext(WriteRoRead.Read);
        //     var dbSet = context.Set<Job>();
            
        //     var q = dbSet.AsNoTracking()
        //         .Where(x => x.JobCategory == "DataOrg.SmartRefine" && x.CreateId == userId);

        //     if (!string.IsNullOrEmpty(query.Keyword))
        //     {
        //         if (long.TryParse(query.Keyword, out long searchId))
        //         {
        //             q = q.Where(x => x.Id == searchId);
        //         }
        //     }

        //     if (query.Status.HasValue)
        //     {
        //         q = q.Where(x => x.Status == query.Status.Value);
        //     }

        //     var total = await q.CountAsync();
        //     var items = await q
        //         .OrderByDescending(x => x.Id)
        //         .Skip((query.PageIndex - 1) * query.PageSize)
        //         .Take(query.PageSize)
        //         .ToListAsync();

        //     var dtos = new List<SmartRefineJobDto>();
        //     foreach (var item in items)
        //     {
        //         var dto = new SmartRefineJobDto
        //         {
        //             Id = item.Id,
        //             JobType = item.JobCategory,
        //             Status = item.Status,
        //             CreateTime = item.CreatedTime,
        //             StartTime = item.StartedAt,
        //             EndTime = item.FinishedAt,
        //             Progress = item.Progress,
        //             Total = item.Total,
        //             Succeeded = item.Succeeded,
        //             Failed = item.Failed
        //         };

        //         // Parse Meta for TemplateName and FileCount
        //         if (!string.IsNullOrEmpty(item.MetaJson))
        //         {
        //             try
        //             {
        //                 var meta = JsonConvert.DeserializeObject<SmartRefineJobMeta>(item.MetaJson);
        //                 if (meta != null)
        //                 {
        //                     dto.TemplateName = meta.Config?.TemplateName;
        //                     dto.FileCount = meta.SourceFileIds?.Count ?? (meta.SourceFileId > 0 ? 1 : 0);
        //                 }
        //             }
        //             catch { }
        //         }

        //         dtos.Add(dto);
        //     }

        //     return new PagedResult<SmartRefineJobDto>(dtos, total);
        // }

        

    }
}
