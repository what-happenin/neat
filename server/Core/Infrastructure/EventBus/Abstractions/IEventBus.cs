namespace Core.Infrastructure.EventBus.Abstractions;

/// <summary>
/// 事件总线接口
/// </summary>
public interface IEventBus
{
    /// <summary>
    /// 发布集成事件
    /// </summary>
    /// <typeparam name="T">事件类型</typeparam>
    /// <param name="event">事件实例</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns></returns>
    Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) 
        where T : IntegrationEvent;

    /// <summary>
    /// 订阅事件 (通常用于显式绑定，内存模式下可通过DI自动扫描忽略此方法)
    /// </summary>
    /// <typeparam name="T">事件类型</typeparam>
    /// <typeparam name="TH">处理器类型</typeparam>
    void Subscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>;

    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <typeparam name="T">事件类型</typeparam>
    /// <typeparam name="TH">处理器类型</typeparam>
    void Unsubscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>;
}
