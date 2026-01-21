using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Channels;
using Core.Infrastructure.EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Core.Infrastructure.EventBus;

/// <summary>
/// 基于内存 Channel 的事件总线实现
/// </summary>
public class InMemoryEventBus : IEventBus, IDisposable
{
    private readonly Channel<IntegrationEvent> _channel;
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
        
        // 创建有界通道，防止内存溢出
        var options = new BoundedChannelOptions(3000)
        {
            FullMode = BoundedChannelFullMode.Wait // 队列满时等待，实现背压
        };
        _channel = Channel.CreateBounded<IntegrationEvent>(options);
        
        _cts = new CancellationTokenSource();
        // 启动后台处理任务
        StartProcessing();
    }

    public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : IntegrationEvent
    {
        if (@event == null) throw new ArgumentNullException(nameof(@event));
        
        // 写入通道
        await _channel.Writer.WriteAsync(@event, cancellationToken);
    }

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

    private void StartProcessing()
    {
        _processingTask = Task.Factory.StartNew(async () =>
        {
            try
            {
                await foreach (var @event in _channel.Reader.ReadAllAsync(_cts.Token))
                {
                    await ProcessEvent(@event);
                }
            }
            catch (OperationCanceledException)
            {
                // Ignore
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing event bus channel");
            }
        }, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }

    private async Task ProcessEvent(IntegrationEvent @event)
    {
        var eventType = @event.GetType();
        
        if (_handlers.TryGetValue(eventType, out var handlerTypes))
        {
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

                    // 使用反射调用 Handle 方法
                    // 优化：也可以缓存 MethodInfo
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
            _logger.LogDebug("No subscription for event: {EventType}", eventType.Name);
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _channel.Writer.Complete();
        _processingTask?.Wait(500); // Wait a bit for graceful shutdown
        _cts.Dispose();
    }
}
