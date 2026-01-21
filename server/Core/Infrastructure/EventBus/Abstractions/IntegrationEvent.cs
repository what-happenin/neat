using System.Text.Json.Serialization;

namespace Core.Infrastructure.EventBus.Abstractions;

/// <summary>
/// 集成事件基类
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
    /// 事件唯一标识
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// 事件创建时间
    /// </summary>
    public DateTime CreationDate { get; init; }
}
