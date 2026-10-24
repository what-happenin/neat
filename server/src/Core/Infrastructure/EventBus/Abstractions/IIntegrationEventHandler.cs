namespace Core.Infrastructure.EventBus.Abstractions
{
    /// <summary>
    /// 集成事件处理器接口 (泛型)
    /// <para>定义如何处理特定类型的事件。开发者需实现此接口来编写业务逻辑。</para>
    /// </summary>
    /// <typeparam name="TIntegrationEvent">具体的集成事件类型</typeparam>
    public interface IIntegrationEventHandler<in TIntegrationEvent>
        where TIntegrationEvent : IntegrationEvent
    {
        /// <summary>
        /// 处理事件的具体逻辑
        /// </summary>
        /// <param name="event">接收到的事件数据</param>
        /// <returns>异步任务</returns>
        Task Handle(TIntegrationEvent @event);
    }

    /// <summary>
    /// 集成事件处理器接口 (非泛型标记接口)
    /// <para>主要用于依赖注入(DI)扫描和反射查找，业务开发通常不直接使用此接口。</para>
    /// </summary>
    public interface IIntegrationEventHandler
    {
    }
}
