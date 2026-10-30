namespace Core.Options
{
    /// <summary>
    /// 事件总线设置选项
    /// </summary>
    /// <remarks>
    /// 对齐 RateLimitSettings / CacheSettings 的形态与语义：
    /// - <c>Provider = InMemory</c>（默认）：单机单体内部解耦，无需额外中间件容器。
    /// - <c>Provider = RabbitMQ</c>：为集群 / 多实例部署预留。当前尚未实现 RabbitMqEventBus 实现，
    ///   配置为 RabbitMQ 时会快速失败（抛 <see cref="global::System.NotSupportedException"/>），
    ///   绝不静默回退到内存——否则多实例下事件会因跨进程不可达而静默丢失（与"缓存回退内存"相反，事件不可降级）。
    /// </remarks>
    public class EventBusSettingsOptions
    {
        public const string SectionName = "EventBusSettings";

        /// <summary>
        /// 事件总线提供者（InMemory 默认 / RabbitMQ 预留未实现）
        /// </summary>
        public string Provider { get; set; } = "InMemory";

        /// <summary>
        /// RabbitMQ 连接主机（Provider=RabbitMQ 时使用；当前预留）
        /// </summary>
        public string Host { get; set; } = "localhost";

        /// <summary>
        /// RabbitMQ 端口（Provider=RabbitMQ 时使用；当前预留）
        /// </summary>
        public int Port { get; set; } = 5672;

        /// <summary>
        /// RabbitMQ 用户名（Provider=RabbitMQ 时使用；当前预留）
        /// </summary>
        public string Username { get; set; } = "guest";

        /// <summary>
        /// RabbitMQ 密码（Provider=RabbitMQ 时使用；当前预留）
        /// </summary>
        public string Password { get; set; } = "guest";

        /// <summary>
        /// RabbitMQ 交换机名（Provider=RabbitMQ 时使用；当前预留）
        /// </summary>
        public string ExchangeName { get; set; } = "neat.events";
    }
}
