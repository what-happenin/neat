using Core.Infrastructure.BackgroundJobs;
using Hangfire;
// Module: Article
using Services.Shared.BackgroundJobs.Jobs.Content;
// Module: Member
using Services.Shared.BackgroundJobs.Jobs.Member;
using Services.Shared.BackgroundJobs.Jobs.System;

namespace Services.Shared.BackgroundJobs.Scheduling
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
            #region (Article)
            // 每日 00:10 执行：统计聚合
            manager.AddOrUpdate<DailyStatsAggregationJob>(
                JobIds.DailyStatsAggregation,
                static job => job.ExecuteAsync(),
                CronHelper.DailyAt(0, 10));
            #endregion

            #region (Member)
            // 每 5 分钟执行：清理过期验证码/令牌
            manager.AddOrUpdate<ClearExpiredVerificationsJob>(
                JobIds.ClearExpiredVerifications,
                static job => job.ExecuteAsync(),
                CronHelper.Every5Minutes);
            #endregion

            // 每日 02:00 执行：日志清理
            manager.AddOrUpdate<CleanupLogsJob>(
                JobIds.CleanupLogs,
                static job => job.ExecuteAsync(),
                CronHelper.DailyAt(2));
        }
    }
}
