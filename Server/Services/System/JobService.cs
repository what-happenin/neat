using DBFactory.Database;
using IServices;
using Microsoft.EntityFrameworkCore;
using Model.Models.System;
using Model.ViewModels.System;
using Common.Helpers;
using Common.Emums;
using Model.Models.System.Enums;
using System.Linq.Expressions;

namespace Services
{
    /// <summary>
    /// 通用任务服务实现（统一任务域）
    /// </summary>
    public class JobService(IDbContextFactory contextFactory, ICacheService cacheService)
        : BaseService(contextFactory, cacheService), IJobService
    {

         public async Task<(IList<Job> Items, int Total)> QueryJobsAsync(string? category, string? keyword, JobStatus? status,
            int pageIndex, int pageSize, string? orderBy)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var q = _context.Set<Job>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
                q = q.Where(x => x.JobCategory == category);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                q = q.Where(x =>
                    (x.JobCategory != null && x.JobCategory.Contains(kw)) ||
                    (x.MetaJson != null && x.MetaJson.Contains(kw)));
            }

            if (status.HasValue)
                q = q.Where(x => x.Status == status.Value);

            // 排序
            q = ApplyOrderBy(q, orderBy, fallback: "-CreatedTime");

            var total = await q.CountAsync();
            var items = await q.Skip((pageIndex - 1) * pageSize)
                               .Take(pageSize)
                               .ToListAsync();
            return (items, total);
        }

        public async Task<(IList<JobItem> Items, int Total)> QueryJobItemsAsync(long jobId, JobItemStatus? status, int pageIndex, int pageSize, string? orderBy)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            var q = _context.Set<JobItem>().Where(x => x.JobId == jobId);

            if (status.HasValue)
                q = q.Where(x => x.Status == status.Value);

            // 排序
            q = ApplyOrderBy(q, orderBy, fallback: "Id");

            var total = await q.CountAsync();
            var items = await q.Skip((pageIndex - 1) * pageSize)
                               .Take(pageSize)
                               .ToListAsync();
            return (items, total);
        }

        public async Task UpdateJobItemPartialAsync(long itemId, string? resultJson, string? issuesJson)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var item = await _context.Set<JobItem>()
                                      .IgnoreQueryFilters()
                                      .FirstOrDefaultAsync(x => x.Id == itemId)
                       ?? throw new ResponseException($"任务明细[{itemId}]不存在");
            if (resultJson != null) item.ResultJson = resultJson;
            if (issuesJson != null) item.IssuesJson = issuesJson;
            await SaveAsync();
        }

        private static IQueryable<T> ApplyOrderBy<T>(IQueryable<T> q, string? orderBy, string fallback)
        {
            var exprs = (orderBy ?? fallback).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            IOrderedQueryable<T>? ordered = null;

            foreach (var x in exprs)
            {
                var desc = x.StartsWith("-");
                var name = desc ? x.Substring(1) : x;

                // 支持的字段映射（Job/JobItem 常用）
                var param = Expression.Parameter(typeof(T), "e");
                var prop = Expression.PropertyOrField(param, name);
                var lambda = Expression.Lambda(prop, param);

                string method;
                if (ordered == null)
                    method = desc ? "OrderByDescending" : "OrderBy";
                else
                    method = desc ? "ThenByDescending" : "ThenBy";

                var call = Expression.Call(typeof(Queryable), method,
                    new Type[] { typeof(T), prop.Type },
                    ordered == null ? q.Expression : ordered.Expression, Expression.Quote(lambda));

                ordered = (IOrderedQueryable<T>)q.Provider.CreateQuery<T>(call);
            }
            return ordered ?? q;
        }
        /// <summary>
        /// 创建任务（最小化：仅创建记录，不做调度）
        /// </summary>
        public async Task<Job> CreateJobAsync(string jobCategory, int userId, int total, string? metaJson = null)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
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
            await _context.Set<Job>().AddAsync(job);
            await SaveAsync();
            return job;
        }

        /// <summary>
        /// 获取任务
        /// </summary>
        public async Task<Job?> GetAsync(long id)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            return await _context.Set<Job>().FirstOrDefaultAsync(x => x.Id == id);
        }

        /// <summary>
        /// 获取任务明细列表
        /// </summary>
        public async Task<List<JobItem>> GetItemsAsync(long jobId)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Read);
            return await _context.Set<JobItem>()
                                 .Where(x => x.JobId == jobId)
                                 .OrderBy(x => x.Id)
                                 .ToListAsync();
        }

        /// <summary>
        /// 任务进度查询（轮询）
        /// </summary>
        public async Task<QoProgressDto> GetProgressAsync(long id)
        {
            var job = await GetAsync(id) ?? throw new ResponseException($"任务[{id}]不存在或无权限");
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

        public async Task UpdateJobStatusAsync(long jobId, JobStatus status, DateTime? startedAt = null, DateTime? finishedAt = null)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            // 后台作业环境无 HttpContext/数据权限上下文，需绕过全局查询过滤器（租户/数据权限）
            var job = await _context.Set<Job>()
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.Id == jobId)
                      ?? throw new ResponseException($"任务[{jobId}]不存在");
            job.Status = status;
            if (startedAt.HasValue) job.StartedAt = startedAt;
            if (finishedAt.HasValue) job.FinishedAt = finishedAt;
            await SaveAsync();
        }

        public async Task UpdateJobProgressAsync(long jobId, int succeeded, int failed, int progress)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var job = await _context.Set<Job>()
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.Id == jobId) 
                      ?? throw new ResponseException($"任务[{jobId}]不存在");
            job.Succeeded = succeeded;
            job.Failed = failed;
            job.Progress = Math.Min(Math.Max(progress, 0), 100);
            await SaveAsync();
        }

        public async Task<JobItem> CreateJobItemAsync(long jobId, string? payloadJson = null)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var item = new JobItem
            {
                JobId = jobId,
                Status = JobItemStatus.Pending,
                PayloadJson = payloadJson,
                CreatedTime = DateTime.Now
            };
            await _context.Set<JobItem>().AddAsync(item);
            await SaveAsync();
            return item;
        }

        public async Task UpdateJobItemAsync(long itemId, JobItemStatus status, string? resultJson = null, string? issuesJson = null, DateTime? finishedTime = null)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var item = await _context.Set<JobItem>()
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.Id == itemId) 
                      ?? throw new ResponseException($"任务明细[{itemId}]不存在");
            item.Status = status;
            if (resultJson != null) item.ResultJson = resultJson;
            if (issuesJson != null) item.IssuesJson = issuesJson;
            if (finishedTime.HasValue) item.FinishedTime = finishedTime;
            await SaveAsync();
        }

        public async Task<List<JobItem>> CreateJobItemsAsync(long jobId, IEnumerable<string> payloads)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var now = DateTime.Now;
            var list = payloads.Select(p => new JobItem
            {
                JobId = jobId,
                Status = JobItemStatus.Pending,
                PayloadJson = p,
                CreatedTime = now
            }).ToList();
            await _context.Set<JobItem>().AddRangeAsync(list);
            await SaveAsync();
            return list;
        }

        public async Task SetJobTotalAsync(long jobId, int total)
        {
            _context = _contextFactory.CreateContext(WriteRoRead.Write);
            var job = await _context.Set<Job>()
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.Id == jobId) 
                      ?? throw new ResponseException($"任务[{jobId}]不存在");
            job.Total = total;
            await SaveAsync();
        }
    }
}

