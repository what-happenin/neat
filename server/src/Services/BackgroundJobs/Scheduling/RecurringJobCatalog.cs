using Core.Infrastructure.BackgroundJobs;

namespace Services.BackgroundJobs.Scheduling
{
    /// <summary>
    /// 周期任务目录（JobId → 中文名/分组/描述），用于种子初始化与前端新增/复制选型展示。
    /// 是否可调度（Registered）由 <see cref="HangfireJobRegistrar"/> 的 switch 分发决定，此处与之一致维护。
    /// </summary>
    public static class RecurringJobCatalog
    {
        /// <summary>目录项</summary>
        public record CatalogItem(string JobId, string DisplayName, string Tag, string Description, bool Registered);

        private static readonly IReadOnlyDictionary<string, CatalogItem> Map =
            new Dictionary<string, CatalogItem>
            {
                [JobIds.CleanupLogs] = new(JobIds.CleanupLogs, "清理系统日志", "系统维护",
                    "清理登录日志与审计日志，保留天数可用 RetentionDays 参数调整", Registered: true),
                [JobIds.CleanupExpiredRefreshTokens] = new(JobIds.CleanupExpiredRefreshTokens, "清理过期刷新令牌", "认证清理",
                    "清理过期的 RefreshToken 记录，防止会话残留", Registered: true),
                [JobIds.CleanupUserMessages] = new(JobIds.CleanupUserMessages, "清理历史站内信", "通知清理",
                    "清理 6 个月前的历史站内信消息", Registered: true),
                [JobIds.DailyStatsAggregation] = new(JobIds.DailyStatsAggregation, "每日统计汇总", "统计报表",
                    "预留任务：日活/访问统计聚合（注册器未启用，仅展示）", Registered: false),
                [JobIds.RefreshCaches] = new(JobIds.RefreshCaches, "刷新缓存", "系统维护",
                    "预留任务：定期预热并刷新热点缓存（注册器未启用，仅展示）", Registered: false),
            };

        public static CatalogItem? Get(string jobId)
            => Map.TryGetValue(jobId, out var item) ? item : null;

        /// <summary>全部目录项（新增/复制选型）</summary>
        public static IReadOnlyList<CatalogItem> All => Map.Values.ToList();
    }
}