using Hangfire;

namespace Services.BackgroundJobs.Jobs.OnDemand.System
{
    /// <summary>
    /// 行政区划 JSON 文件导入作业（按需触发，非定时调度）：纯调度入口，业务编排集中在 <see cref="IAreaImportService"/>。
    /// 由文件上传接口先创建 Job 任务记录再由服务入队（jobId 作为任务标识，前端按 jobId 订阅 job.* 实时事件，无轮询）。
    /// 与周期任务区分：本类作业由业务事件触发，一次性执行。
    /// </summary>
    public class AreaImportJob(IAreaImportService areaImportService)
    {
        /// <summary>
        /// 导入任务执行入口（转发给服务层执行业务）
        /// </summary>
        /// <param name="jobId">统一任务记录 ID（Job 表主键）</param>
        /// <param name="tempFilePath">上传 JSON 的临时文件绝对路径</param>
        /// <param name="userId">任务归属用户 ID（用于实时事件定向推送）</param>
        [JobDisplayName("行政区划文件导入")]
        public Task ExecuteAsync(long jobId, string tempFilePath, int userId)
            => areaImportService.ExecuteImportAsync(jobId, tempFilePath, userId);
    }
}
