namespace Core.Options
{
    /// <summary>
    /// 事件总线设置选项
    /// </summary>
    /// <remarks>
    /// - <c>Provider = InMemory</c>（默认）：进程内队列（<see cref="InMemoryEventBus"/>），单机单体内部解耦，无需额外中间件容器。
    /// - <c>Provider = RabbitMQ</c>：集群 / 多实例部署用（<see cref="RabbitMqEventBus"/>，已实现：Topic 交换机 + 每事件队列 + 竞争消费 + ACK）。
    /// - 事件不可降级：连接失败/中间件缺失时快速失败，绝不静默回退内存——否则多实例下事件跨进程不可达会无声丢失（与缓存"回退内存"相反）。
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
