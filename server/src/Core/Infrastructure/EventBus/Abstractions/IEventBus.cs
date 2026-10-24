namespace Core.Infrastructure.EventBus.Abstractions
{
    /// <summary>
    /// 事件总线抽象接口
    /// <para>提供发布和订阅事件的核心功能。应用层代码只应依赖此接口，而不应依赖具体实现。</para>
    /// </summary>
    public interface IEventBus
    {
        /// <summary>
        /// 发布集成事件
        /// <para>将事件发送到总线，总线会异步投递给所有订阅了该事件的处理器。</para>
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="event">事件对象实例</param>
        /// <param name="cancellationToken">取消令牌</param>
        /// <returns>异步任务</returns>
        Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
            where T : IntegrationEvent;

        /// <summary>
        /// 订阅事件
        /// <para>通常不需要手动调用。系统启动时会自动扫描 <see cref="IIntegrationEventHandler{T}"/> 并自动绑定。</para>
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <typeparam name="TH">处理器类型 (必须实现 IIntegrationEventHandler&lt;T&gt;)</typeparam>
        void Subscribe<T, TH>()
            where T : IntegrationEvent
            where TH : IIntegrationEventHandler<T>;

        /// <summary>
        /// 取消订阅事件
        /// <para>移除指定事件的指定处理器。</para>
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <typeparam name="TH">处理器类型</typeparam>
        void Unsubscribe<T, TH>()
            where T : IntegrationEvent
            where TH : IIntegrationEventHandler<T>;
    }
}
