using DataAccess.Repositories;
using Contracts;
using Microsoft.EntityFrameworkCore;
using Core.Infrastructure.Cache;
using Core.Exceptions;
using Domain.Enums.System;
using Core.Extensions;
using Core.Models;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Services.Foundation.Jobs
{
    /// <summary>
    /// 通用任务服务实现（统一任务域）
    /// </summary>
    /// <remarks>
    /// [L0 基础服务]
    /// 1. 负责系统后台任务调度
    /// 2. 严禁引用 L1 业务模块
    /// </remarks>
    public class JobService(Repository repository, ICacheService cacheService, ITextProvider textProvider)
        : BaseService(repository, cacheService), IJobService
    {
        private readonly ITextProvider _textProvider = textProvider;

        public async Task<PaginationList<Job>> QueryJobsAsync(PageParameter pageParam, JobParameter searchParam)
        {
            var q = _repository.Query<Job>();

            if (!string.IsNullOrWhiteSpace(searchParam.Category))
            {
                q = q.Where(x => x.JobCategory == searchParam.Category);
            }

            if (!string.IsNullOrWhiteSpace(searchParam.Keyword))
            {
                var kw = searchParam.Keyword.Trim();
                q = q.Where(x => (x.JobCategory != null && x.JobCategory.Contains(kw)) ||
                                 (x.MetaJson != null && x.MetaJson.Contains(kw)));
            }

            if (searchParam.Status > 0)
            {
                q = q.Where(x => x.Status == (JobStatus)searchParam.Status);
            }

            if (searchParam.StartedAtStart.HasValue)
            {
                q = q.Where(x => x.StartedAt >= searchParam.StartedAtStart);
            }

            if (searchParam.StartedAtEnd.HasValue)
            {
                q = q.Where(x => x.StartedAt <= searchParam.StartedAtEnd);
            }

            // 排序（使用批量排序扩展）
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "-CreatedTime";
            q = LinqExtensions.OrderByBatch(q, orderBy);

            // 分页
            var page = await PaginationList<Job>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, q);
            return page;
        }

        public async Task<PaginationList<JobItem>> QueryJobItemsAsync(long jobId, PageParameter pageParam, JobItemParameter searchParam)
        {
            var q = _repository.Query<JobItem>().Where(x => x.JobId == jobId);

            if (searchParam.Status > 0)
            {
                q = q.Where(x => x.Status == (JobItemStatus)searchParam.Status);
            }

            // 完成时间范围筛选
            if (searchParam.FinishedTimeStart.HasValue)
            {
                q = q.Where(x => x.FinishedTime >= searchParam.FinishedTimeStart);
            }

            if (searchParam.FinishedTimeEnd.HasValue)
            {
                q = q.Where(x => x.FinishedTime <= searchParam.FinishedTimeEnd);
            }

            // 排序（默认按 Id 升序）
            var orderBy = !string.IsNullOrWhiteSpace(searchParam.OrderBy) ? searchParam.OrderBy : "Id";
            q = LinqExtensions.OrderByBatch(q, orderBy);

            var page = await PaginationList<JobItem>.CreateAsync(pageParam.PageIndex, pageParam.PageSize, q);
            return page;
        }

        public async Task UpdateJobItemPartialAsync(long itemId, string? resultJson, string? issuesJson)
        {
            var item = await _repository.QueryAsync<JobItem>(x => x.Id == itemId)
                       ?? throw new ResponseException(_textProvider.Get("Foundation.Job.ItemNotFound", itemId));
            if (resultJson != null)
            {
                item.ResultJson = resultJson;
            }

            if (issuesJson != null)
            {
                item.IssuesJson = issuesJson;
            }

            await SaveAsync();
        }


        /// <summary>
        /// 创建任务（最小化：仅创建记录，不做调度）
        /// </summary>
        public async Task<Job> CreateJobAsync(string jobCategory, int userId, int total, string? metaJson = null)
        {
            var now = DateTime.Now;
            var job = new Job
            {
                JobCategory = jobCategory,
                Status = JobStatus.Pending,
                Total = total,
                Succeeded = 0,
                Failed = 0,
                Progress = 0,
                MetaJson = metaJson,
                CreatedTime = now,
                CreateId = userId,
                CreatedBy = null
            };
            await _repository.AddAsync(job, autoSave: false);
            await SaveAsync();
            return job;
        }

        /// <summary>
        /// 获取任务
        /// </summary>
        public async Task<Job?> GetAsync(long id)
        {
            return await _repository.QueryAsync<Job>(x => x.Id == id);
        }

        /// <summary>
        /// 获取任务明细列表
        /// </summary>
        public async Task<List<JobItem>> GetItemsAsync(long jobId)
        {
            return await _repository.Query<JobItem>()
                                 .Where(x => x.JobId == jobId)
                                 .OrderBy(x => x.Id)
                                 .ToListAsync();
        }

        /// <summary>
        /// 任务进度查询（轮询）
        /// </summary>
        public async Task<QoProgressDto> GetProgressAsync(long id)
        {
            var job = await GetAsync(id) ?? throw new ResponseException(_textProvider.Get("Foundation.Job.NotFoundOrNoPermission", id));
            return new QoProgressDto
            {
                JobId = id,
                Status = job.Status,
                Total = job.Total,
                Succeeded = job.Succeeded,
                Failed = job.Failed,
                Progress = job.Progress
            };
        }

        public async Task UpdateJobStatusAsync(long jobId, JobStatus status, string? message = null, DateTime? startedAt = null, DateTime? finishedAt = null)
        {
            // 后台作业环境无 HttpContext/数据权限上下文，需绕过全局查询过滤器（租户/数据权限）
            var job = await _repository.QueryAsync<Job>(x => x.Id == jobId)
                      ?? throw new ResponseException(_textProvider.Get("Foundation.Job.NotFound", jobId));
            job.Status = status;
            // if (message != null) job.Remark = message; // TODO: Add Remark field to Job entity
            if (startedAt.HasValue)
            {
                job.StartedAt = startedAt;
            }

            if (finishedAt.HasValue)
            {
                job.FinishedAt = finishedAt;
            }

            await SaveAsync();
        }

        public async Task UpdateJobProgressAsync(long jobId, int succeeded, int failed, int progress)
        {
            var job = await _repository.QueryAsync<Job>(x => x.Id == jobId)
                      ?? throw new ResponseException(_textProvider.Get("Foundation.Job.NotFound", jobId));
            job.Succeeded = succeeded;
            job.Failed = failed;
            job.Progress = Math.Min(Math.Max(progress, 0), 100);
            await SaveAsync();
        }

        public async Task<JobItem> CreateJobItemAsync(long jobId, string? payloadJson = null)
        {
            var item = new JobItem
            {
                JobId = jobId,
                Status = JobItemStatus.Pending,
                PayloadJson = payloadJson,
                CreatedTime = DateTime.Now
            };
            await _repository.AddAsync(item, autoSave: false);
            await SaveAsync();
            return item;
        }

        public async Task UpdateJobItemAsync(long itemId, JobItemStatus status, string? resultJson = null, string? issuesJson = null, DateTime? finishedTime = null)
        {
            var item = await _repository.QueryAsync<JobItem>(x => x.Id == itemId)
                      ?? throw new ResponseException(_textProvider.Get("Foundation.Job.ItemNotFound", itemId));
            item.Status = status;
            if (resultJson != null)
            {
                item.ResultJson = resultJson;
            }

            if (issuesJson != null)
            {
                item.IssuesJson = issuesJson;
            }

            if (finishedTime.HasValue)
            {
                item.FinishedTime = finishedTime;
            }

            await SaveAsync();
        }

        public async Task<List<JobItem>> CreateJobItemsAsync(long jobId, IEnumerable<string> payloads)
        {
            var now = DateTime.Now;
            var list = payloads.Select(p => new JobItem
            {
                JobId = jobId,
                Status = JobItemStatus.Pending,
                PayloadJson = p,
                CreatedTime = now
            }).ToList();
            await _repository.AddRangeAsync(list, autoSave: false);
            await SaveAsync();
            return list;
        }

        public async Task SetJobTotalAsync(long jobId, int total)
        {
            var job = await _repository.QueryAsync<Job>(x => x.Id == jobId)
                      ?? throw new ResponseException(_textProvider.Get("Foundation.Job.NotFound", jobId));
            job.Total = total;
            await SaveAsync();
        }
    }
}
