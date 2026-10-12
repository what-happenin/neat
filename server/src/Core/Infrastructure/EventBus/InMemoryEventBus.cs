using System.Collections.Concurrent;
using System.Threading.Channels;
using Core.Infrastructure.EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Core.Infrastructure.EventBus
{
    /// <summary>
    /// 基于内存 Channel 的事件总线实现 (In-Process)
    /// <para>原理：使用 System.Threading.Channels 实现生产者-消费者模式。</para>
    /// <para>适用场景：单体应用内部解耦。注意：重启后未处理的事件会丢失，不支持跨进程/跨服务器通信。</para>
    /// </summary>
    public class InMemoryEventBus : IEventBus, IDisposable
    {
        // 消息通道：充当内存队列，PublishAsync 写入(生产)，StartProcessing 读取(消费)
        private readonly Channel<IntegrationEvent> _channel;

        // 订阅关系字典：Key=事件类型, Value=处理器类型列表
        private readonly ConcurrentDictionary<Type, List<Type>> _handlers;

        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<InMemoryEventBus> _logger;
        private readonly CancellationTokenSource _cts;
        private Task? _processingTask;

        public InMemoryEventBus(IServiceProvider serviceProvider, ILogger<InMemoryEventBus> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _handlers = new ConcurrentDictionary<Type, List<Type>>();

            // 创建有界通道，容量3000
            // FullMode = Wait: 如果队列满了，发布者会等待，从而实现"背压"(Backpressure)，防止内存溢出
            var options = new BoundedChannelOptions(3000)
            {
                FullMode = BoundedChannelFullMode.Wait
            };
            _channel = Channel.CreateBounded<IntegrationEvent>(options);

            _cts = new CancellationTokenSource();
            // 构造时立即启动后台消费者任务
            StartProcessing();
        }

        /// <summary>
        /// 发布事件到内存通道
        /// <para>这是一个“即发即忘”的操作，但如果队列已满，会异步等待直到有空间。</para>
        /// </summary>
        public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IntegrationEvent
        {
            ArgumentNullException.ThrowIfNull(@event);

            // 写入通道 (生产者)
            await _channel.Writer.WriteAsync(@event, cancellationToken);
        }

        /// <summary>
        /// 注册订阅关系
        /// <para>将事件类型与处理器类型关联起来，存储在内存字典中。</para>
        /// </summary>
        public void Subscribe<T, TH>() where T : IntegrationEvent where TH : IIntegrationEventHandler<T>
        {
            var eventType = typeof(T);
            var handlerType = typeof(TH);

            _handlers.AddOrUpdate(eventType,
                _ => new List<Type> { handlerType },
                (_, existing) =>
                {
                    if (!existing.Contains(handlerType))
                    {
                        existing.Add(handlerType);
                    }
                    return existing;
                });

            _logger.LogInformation("Subscribed {Handler} to {Event}", handlerType.Name, eventType.Name);
        }

        public void Unsubscribe<T, TH>() where T : IntegrationEvent where TH : IIntegrationEventHandler<T>
        {
            var eventType = typeof(T);
            var handlerType = typeof(TH);

            if (_handlers.TryGetValue(eventType, out var existing))
            {
                existing.Remove(handlerType);
                if (existing.Count == 0)
                {
                    _handlers.TryRemove(eventType, out _);
                }
            }
        }

        /// <summary>
        /// 启动后台消费者任务
        /// <para>从通道中持续读取事件并分发给对应的处理器。</para>
        /// </summary>
        private void StartProcessing()
        {
            _processingTask = Task.Factory.StartNew(async () =>
            {
                try
                {
                    // 持续读取通道中的事件 (消费者循环)
                    await foreach (var @event in _channel.Reader.ReadAllAsync(_cts.Token))
                    {
                        await ProcessEvent(@event);
                    }
                }
                catch (OperationCanceledException)
                {
                    // 正常关闭时触发，忽略
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing event bus channel");
                }
            }, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        /// <summary>
        /// 具体处理单个事件
        /// <para>1. 查找订阅者; 2. 创建 Scope; 3. 从 DI 解析处理器; 4. 反射调用 Handle 方法。</para>
        /// </summary>
        private async Task ProcessEvent(IntegrationEvent @event)
        {
            var eventType = @event.GetType();

            if (_handlers.TryGetValue(eventType, out var handlerTypes))
            {
                // 为每个事件的处理创建一个新的依赖注入作用域 (Scope)
                // 确保 Scoped 服务 (如 DbContext) 能正确创建和释放
                using var scope = _serviceProvider.CreateScope();
                foreach (var handlerType in handlerTypes)
                {
                    try
                    {
                        var handler = scope.ServiceProvider.GetService(handlerType);
                        if (handler == null)
                        {
                            _logger.LogWarning("Handler {HandlerType} not registered in DI container", handlerType.Name);
                            continue;
                        }

                        // 使用反射调用泛型的 Handle 方法
                        // 优化点：高频场景可缓存 MethodInfo 提升性能
                        var method = handlerType.GetMethod("Handle", new[] { eventType });
                        if (method != null)
                        {
                            await (Task)method.Invoke(handler, new object[] { @event })!;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error handling event {EventType} with {HandlerType}", eventType.Name, handlerType.Name);
                    }
                }
            }
            else
            {
                // _logger.LogDebug("No subscription for event: {EventType}", eventType.Name);
            }
        }

        public void Dispose()
        {
            // 幂等释放：启动失败等场景下 Dispose 可能被多次触发，避免对已释放的 CTS 重复 Cancel 抛异常
            if (_disposed)
                return;
            _disposed = true;

            _cts.Cancel();
            _channel.Writer.Complete(); // 标记通道不再写入
            _processingTask?.Wait(500); // 优雅等待任务结束
            _cts.Dispose();
            GC.SuppressFinalize(this);
        }

        private bool _disposed = false;
    }
}
