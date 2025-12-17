using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Common.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// 作业执行安全包装器：统一捕获异常并记录日志，配合 Hangfire 的失败重试机制
    /// </summary>
    public static class SafeJobRunner
    {
        /// <summary>
        /// 执行包装：失败会抛出给 Hangfire 记录并重试
        /// </summary>
        public static async Task RunAsync(Func<Task> action, ILogger logger, string jobName)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Job {JobName} failed: {Message}", jobName, ex.Message);
                throw;
            }
        }
    }
}

