using Core.Infrastructure.BackgroundJobs;
using Hangfire;
using Services.Platform.BackgroundJobs.Jobs.System;

namespace Services.Platform.BackgroundJobs.Scheduling
{
    /// <summary>
    /// Hangfire 周期任务注册器：统一在应用启动时注册/更新所有 Recurring Jobs
    /// </summary>
    public static class HangfireJobRegistrar
    {
        /// <summary>
        /// 注册或更新所有周期任务
        /// </summary>
        public static void RegisterRecurringJobs(IRecurringJobManager manager)
        {

            // 每日 02:00 执行：日志清理
            manager.AddOrUpdate<CleanupLogsJob>(
                JobIds.CleanupLogs,
                static job => job.ExecuteAsync(),
                CronHelper.DailyAt(2));
        }
    }
}
