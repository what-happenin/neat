using System.Text.Json.Serialization;

namespace Core.Infrastructure.EventBus.Abstractions
{
    /// <summary>
    /// 集成事件基类
    /// <para>所有跨模块或跨系统通信的事件都应继承此类。</para>
    /// <para>原理：作为数据载体，在事件发布者和订阅者之间传递信息。</para>
    /// </summary>
    public record IntegrationEvent
    {
        public IntegrationEvent()
        {
            Id = Guid.NewGuid();
            CreationDate = DateTime.UtcNow;
        }

        [JsonConstructor]
        public IntegrationEvent(Guid id, DateTime creationDate)
        {
            Id = id;
            CreationDate = creationDate;
        }

        /// <summary>
        /// 事件唯一标识 (GUID)
        /// <para>用于追踪事件或幂等性处理（防止重复消费）。</para>
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// 事件创建时间 (UTC)
        /// </summary>
        public DateTime CreationDate { get; init; }
    }
}
