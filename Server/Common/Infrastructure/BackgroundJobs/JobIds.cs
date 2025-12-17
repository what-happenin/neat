namespace Common.Infrastructure.BackgroundJobs
{
    /// <summary>
    /// 统一管理 Hangfire 周期任务的 JobId，方便查看、触发与避免重复
    /// </summary>
    public static class JobIds
    {
        public const string DailyStatsAggregation = "stats:daily-aggregation";
        public const string ClearExpiredVerifications = "auth:clear-expired-verifications";
        public const string CleanupLogs = "system:cleanup-logs";
        public const string RefreshCaches = "system:refresh-caches";
    }
}

