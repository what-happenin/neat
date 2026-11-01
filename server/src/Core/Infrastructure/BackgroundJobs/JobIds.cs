namespace Core.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// 统一管理 Hangfire 周期任务的 JobId，方便查看、触发与避免重复
    /// </summary>
    public static class JobIds
    {
        /// <summary>
        /// 周期任务：每日统计数据聚合
        /// 注意：预留未启用（备而未用）——appsettings 的 RecurringJobs 与 HangfireJobRegistrar 均未消费该 Id，启用时需同步补齐
        /// </summary>
        public const string DailyStatsAggregation = "stats:daily-aggregation";

        /// <summary>
        /// 系统日志清理（周期与开关由 appsettings RecurringJobs 配置驱动）
        /// </summary>
        public const string CleanupLogs = "system:cleanup-logs";

        /// <summary>
        /// 过期刷新令牌清理（周期与开关由 appsettings RecurringJobs 配置驱动）
        /// </summary>
        public const string CleanupExpiredRefreshTokens = "auth:cleanup-expired-refresh-tokens";

        /// <summary>
        /// 历史站内信清理（周期与开关由 appsettings RecurringJobs 配置驱动）
        /// </summary>
        public const string CleanupUserMessages = "notification:cleanup-user-messages";

        /// <summary>
        /// 周期任务：刷新本地缓存
        /// 注意：预留未启用（备而未用）——appsettings 的 RecurringJobs 与 HangfireJobRegistrar 均未消费该 Id，启用时需同步补齐
        /// </summary>
        public const string RefreshCaches = "system:refresh-caches";
    }
}

