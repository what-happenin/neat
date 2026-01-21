namespace Core.Infrastructure.EventBus.Abstractions;

/// <summary>
/// 集成事件处理器接口
/// </summary>
/// <typeparam name="TIntegrationEvent">集成事件类型</typeparam>
public interface IIntegrationEventHandler<in TIntegrationEvent>
    where TIntegrationEvent : IntegrationEvent
{
    /// <summary>
    /// 处理事件
    /// </summary>
    /// <param name="event">事件实例</param>
    /// <returns></returns>
    Task Handle(TIntegrationEvent @event);
}

/// <summary>
/// 集成事件处理器接口 (非泛型标记接口)
/// </summary>
public interface IIntegrationEventHandler
{
}
