namespace Core.Options
{
    /// <summary>
    /// 限流设置选项
    /// </summary>
    /// <remarks>
    /// 对齐 CacheSettings 的形态与语义：
    /// - <c>Enabled = false</c> 表示"限流仍生效、但强制使用内存实现"（与 CacheSettings 一致，不是关闭限流）。
    /// - 若要在开发环境显式关闭限流，用 <c>Provider = Disabled</c>，不要复用 Enabled。
    /// - <c>Provider = Redis</c> 是给多实例预留的配置骨架，当前单实例尚未实现 Redis 计数器（后续如需多实例再与缓存解析器同批接入）。
    /// - 各策略额度/窗口支持热更新（IOptionsMonitor 监听配置变化）。
    /// </remarks>
    public class RateLimitSettingsOptions
    {
        public const string SectionName = "RateLimitSettings";

        /// <summary>
        /// 总开关（false = 强制内存实现；不等于关闭限流）
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 限流提供者（InMemory / Disabled / Redis——Redis 为未来多实例预留，当前不实现）
        /// </summary>
        public string Provider { get; set; } = "InMemory";

        /// <summary>
        /// 全局兜底额度（次/窗口）
        /// </summary>
        public int GlobalPermitLimit { get; set; } = 600;

        /// <summary>
        /// 全局兜底窗口（秒）
        /// </summary>
        public int GlobalWindowSeconds { get; set; } = 60;

        /// <summary>
        /// Redis 服务器（多实例计数器预留；当前仅作骨架不接入）
        /// </summary>
        public string RedisServer { get; set; } = string.Empty;

        /// <summary>
        /// Redis Key 前缀（多实例计数器预留）
        /// </summary>
        public string InstanceName { get; set; } = "Neat:";

        /// <summary>
        /// Redis 不可达时是否回退内存（多实例时回退会导致限额放大 N 倍，应保持 false 以快速失败）
        /// </summary>
        public bool FallbackToInMemory { get; set; } = true;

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
