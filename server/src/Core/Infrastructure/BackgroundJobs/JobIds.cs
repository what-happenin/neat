namespace Core.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// 统一管理 Hangfire 周期任务的 JobId，方便查看、触发与避免重复
    /// </summary>
    public static class JobIds
    {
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

        public const string RefreshCaches = "system:refresh-caches";
    }
}

