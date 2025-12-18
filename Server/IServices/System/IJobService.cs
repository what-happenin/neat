using Model.Models.System;
using Model.Models.System.Enums;
using Model.ViewModels.System;

namespace IServices
{
    /// <summary>
    /// 通用任务服务（统一任务域）
    /// </summary>
    public interface IJobService : IBaseService
    {
        /// <summary>
        /// 创建任务（最小化：仅创建记录，不做调度）
        /// </summary>
        Task<Job> CreateJobAsync(string jobCategory, int userId, int total, string? metaJson = null);

        /// <summary>
        /// 获取任务
        /// </summary>
        Task<Job?> GetAsync(long id);

        /// <summary>
        /// 获取任务的明细列表
        /// </summary>
        Task<List<JobItem>> GetItemsAsync(long jobId);

        /// <summary>
        /// 任务进度查询（轮询）
        /// </summary>
        Task<QoProgressDto> GetProgressAsync(long id);

        /// <summary>
        /// 分页查询任务列表（系统管理）
        /// </summary>
        Task<(IList<Job> Items, int Total)> QueryJobsAsync(string? category, string? keyword, JobStatus? status,
            int pageIndex, int pageSize, string? orderBy);

        /// <summary>
        /// 分页查询任务明细列表
        /// </summary>
        Task<(IList<JobItem> Items, int Total)> QueryJobItemsAsync(long jobId, JobItemStatus? status, int pageIndex, int pageSize, string? orderBy);

        /// <summary>
        /// 更新任务状态
        /// </summary>
        Task UpdateJobStatusAsync(long jobId, JobStatus status, DateTime? startedAt = null, DateTime? finishedAt = null);

        /// <summary>
        /// 更新任务进度
        /// </summary>
        Task UpdateJobProgressAsync(long jobId, int succeeded, int failed, int progress);

        /// <summary>
        /// 创建任务明细项
        /// </summary>
        Task<JobItem> CreateJobItemAsync(long jobId, string? payloadJson = null);

        /// <summary>
        /// 更新任务明细项
        /// </summary>
        Task UpdateJobItemAsync(long itemId, JobItemStatus status, string? resultJson = null, string? issuesJson = null, DateTime? finishedTime = null);

        /// <summary>
        /// 部分更新任务明细（人工修正 ResultJson/IssuesJson）
        /// </summary>
        Task UpdateJobItemPartialAsync(long itemId, string? resultJson, string? issuesJson);

        /// <summary>
        /// 批量创建任务明细项
        /// </summary>
        Task<List<JobItem>> CreateJobItemsAsync(long jobId, IEnumerable<string> payloads);

        /// <summary>
        /// 设置任务总数（在解析为段落后回填）
        /// </summary>
        Task SetJobTotalAsync(long jobId, int total);
    }
}

