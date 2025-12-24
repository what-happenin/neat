using Common.Infrastructure.BackgroundJobs;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using Hangfire;
using Services.BackgroundJobs.Jobs.Content;
using Services.BackgroundJobs.Jobs.Member;
using Services.BackgroundJobs.Jobs.System;

namespace Services.BackgroundJobs.Scheduling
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
            // 每日 00:10 执行：统计聚合
            manager.AddOrUpdate<DailyStatsAggregationJob>(
                JobIds.DailyStatsAggregation,
                job => job.ExecuteAsync(),
                CronHelper.DailyAt(0, 10));

            // 每 5 分钟执行：清理过期验证码/令牌
            manager.AddOrUpdate<ClearExpiredVerificationsJob>(
                JobIds.ClearExpiredVerifications,
                job => job.ExecuteAsync(),
                CronHelper.Every5Minutes);

            // 每日 02:00 执行：日志清理
            manager.AddOrUpdate<CleanupLogsJob>(
                JobIds.CleanupLogs,
                job => job.ExecuteAsync(),
                CronHelper.DailyAt(2));
        }
    }
}

