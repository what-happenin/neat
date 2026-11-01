namespace Core.Options
{
    /// <summary>
    /// 限流设置选项
    /// </summary>
    /// <remarks>
    /// - <c>Enabled = false</c>：**整体关闭限流**（WebModule 不挂任何限流中间件、此处不注册策略），不是降级。
    /// - 后端（内存 / Redis）**不再由本配置决定**：统一跟随 <c>CacheSettings:Provider</c>（全站唯一后端开关，
    ///   限流计数 Redis 化时复用缓存同一连接，见 RedisRateLimitMiddleware）。
    /// - 各策略额度/窗口支持热更新（IOptionsMonitor 监听配置变化）。
    /// </remarks>
    public class RateLimitSettingsOptions
    {
        public const string SectionName = "RateLimitSettings";

        /// <summary>
        /// 限流总开关（true=启用；false=整体关闭）
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 全局兜底额度（次/窗口）
        /// </summary>
        public int GlobalPermitLimit { get; set; } = 5000;

        /// <summary>
        /// 全局兜底窗口（秒）
        /// </summary>
        public int GlobalWindowSeconds { get; set; } = 60;

        /// <summary>
        /// 各具名策略的额度配置（键 = 策略名，见 <see cref="Web.Hosting.RateLimit.RateLimitExtensions"/>）
        /// </summary>
        public Dictionary<string, PolicyRateLimitOptions> Policies { get; set; } = new();
    }

    /// <summary>
    /// 单个命名策略的额度配置
    /// </summary>
    public class PolicyRateLimitOptions
    {
        /// <summary>
        /// 窗口内允许的请求数
        /// </summary>
        public int PermitLimit { get; set; } = 10;

        /// <summary>
        /// 窗口长度（秒）
        /// </summary>
        public int WindowSeconds { get; set; } = 60;
    }
}
