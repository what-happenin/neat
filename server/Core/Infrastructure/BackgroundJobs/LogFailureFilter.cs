using Hangfire.Common;
using Hangfire.Server;
using Microsoft.Extensions.Logging;

namespace Core.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// 全局作业失败日志过滤器
    /// </summary>
    public class LogFailureFilter : IServerFilter
    {
        private readonly ILogger<LogFailureFilter> _logger;

        public LogFailureFilter(ILogger<LogFailureFilter> logger)
        {
            _logger = logger;
        }

        public void OnPerformed(PerformedContext filterContext)
        {
            if (filterContext.Exception != null)
            {
                // 记录作业ID、异常信息
                _logger.LogError(filterContext.Exception, 
                    "Job {JobId} ({JobName}) failed: {Message}", 
                    filterContext.BackgroundJob.Id,
                    filterContext.BackgroundJob.Job.ToString(),
                    filterContext.Exception.Message);
            }
        }

        public void OnPerforming(PerformingContext filterContext)
        {
            // 作业开始前执行（如需记录开始日志可在此处添加）
        }
    }
}
