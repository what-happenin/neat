using System.Collections.Concurrent;
using System.Text.Json;
using Core.Infrastructure.EventBus.Abstractions;
using Core.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Core.Infrastructure.EventBus
{
    /// <summary>
    /// 基于 RabbitMQ 的分布式事件总线实现（适用于集群 / 多实例 / 负载均衡部署）
    /// <para>与 <see cref="InMemoryEventBus"/> 实现相同的 <see cref="IEventBus"/> 接口，业务代码不感知差异。</para>
    /// <para>
    /// 设计：
    /// - 一个 Topic 交换机（ExchangeName），每个事件类型一个持久化队列；
    /// - 发布：按事件类型路由（routingKey=事件 FullName），消息标记持久化；
    /// - 订阅：每个事件类型声明独立队列并绑定交换机，多实例共享同一队列实现竞争消费（负载均衡）；
    /// - 消费：处理成功后 <see cref="IModel.BasicAck"/>，失败 <see cref="IModel.BasicNack"/>（不重新入队）并记日志——
    ///   真正的死信队列（DLX）+ 指数重试作为后续增强，不在本次最小闭环内。
    /// - 崩溃恢复：依赖 RabbitMQ.Client 的自动恢复（AutomaticRecoveryEnabled + TopologyRecoveryEnabled）。
    /// </para>
    /// </summary>
    public class RabbitMqEventBus : IEventBus, IDisposable
    {
        private readonly EventBusSettingsOptions _settings;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<RabbitMqEventBus> _logger;

        // 订阅关系：事件类型 -> 处理器类型列表
        private readonly ConcurrentDictionary<Type, List<Type>> _handlers = new();

        // 已启动消费的队列（事件类型 -> 已消费标记），避免 Subscribe 重复创建消费者
        private readonly ConcurrentDictionary<Type, bool> _consumersClaimed = new();

        private readonly object _connectionLock = new();

        private IConnection? _connection;
        private IModel? _channel;

        /// <summary>
        /// 队列名前缀（含交换机名，保证不同项目不串队列）
        /// </summary>
        private string QueuePrefix => $"neat.{_settings.ExchangeName}";

        public RabbitMqEventBus(
            IOptions<EventBusSettingsOptions> settings,
            IServiceProvider serviceProvider,
            ILogger<RabbitMqEventBus> logger)
        {
            _settings = settings.Value;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        /// <summary>
        /// 当前可用信道（懒加载连接 + 交换机声明）
        /// </summary>
        private IModel Channel => GetOrCreateChannel();

        /// <summary>
        /// 取得当前可用的 Model（连接/信道；断线时重建，依赖自动恢复兜底）
        /// </summary>
        private IModel GetOrCreateChannel()
        {
            if (_connection?.IsOpen == true && _channel?.IsOpen == true)
            {
                return _channel;
            }

            lock (_connectionLock)
            {
                if (_connection?.IsOpen == true && _channel?.IsOpen == true)
                {
                    return _channel;
                }

                // 释放旧的半开连接，避免遗留投递通道
                _channel?.Dispose();
                _connection?.Dispose();

                var factory = new ConnectionFactory
                {
                    HostName = _settings.Host,
                    Port = _settings.Port,
                    UserName = _settings.Username,
                    Password = _settings.Password,
                    // 自动恢复：网络抖动/服务器重启后自动重连并重建拓扑
                    AutomaticRecoveryEnabled = true,
                    TopologyRecoveryEnabled = true,
                    NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
                    // 启用异步消费者，避免同步 I/O 卡住连接线程
                    DispatchConsumersAsync = true,
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                // Topic 交换机：支持按事件类型路由；持久化，重启不丢
                _channel.ExchangeDeclare(_settings.ExchangeName, "topic", durable: true, autoDelete: false);

                _logger.LogInformation("[EventBus] RabbitMQ 已连接: {Host}:{Port}, Exchange={Exchange}",
                    _settings.Host, _settings.Port, _settings.ExchangeName);

                return _channel;
            }
        }

        /// <summary>
        /// 发布事件：序列化为 JSON，投递到 Topic 交换机（routingKey=事件 FullName，消息持久化）。
        /// </summary>
        public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
            where T : IntegrationEvent
        {
            ArgumentNullException.ThrowIfNull(@event);

            var eventType = @event.GetType();
            var body = JsonSerializer.SerializeToUtf8Bytes(@event, eventType);

            var properties = Channel.CreateBasicProperties();
            properties.Type = eventType.FullName;   // 消费端据此反序列化回具体事件类型
            properties.Persistent = true;           // 持久化，Broker 重启不丢

            Channel.BasicPublish(
                _settings.ExchangeName,
                RoutingKey(eventType),
                mandatory: true,
                basicProperties: properties,
                body: body);

            _logger.LogDebug("[EventBus] 已发布事件 {EventType}", eventType.Name);
            return Task.CompletedTask;
        }

        /// <summary>
        /// 订阅事件：注册处理器，并确保对应事件类型的队列与消费者已建立。
        /// </summary>
        public void Subscribe<T, TH>()
            where T : IntegrationEvent
            where TH : IIntegrationEventHandler<T>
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

            EnsureConsumer(eventType);
        }

        /// <summary>
        /// 取消订阅：从处理列表移除一个处理器（不删除队列，队列由全局持有）。
        /// </summary>
        public void Unsubscribe<T, TH>()
            where T : IntegrationEvent
            where TH : IIntegrationEventHandler<T>
        {
            var eventType = typeof(T);
            if (_handlers.TryGetValue(eventType, out var handlers))
            {
                handlers.Remove(typeof(TH));
                if (handlers.Count == 0)
                {
                    _handlers.TryRemove(eventType, out _);
                }
            }
        }

        /// <summary>
        /// 确保某事件类型已有对应队列、绑定与消费者（幂等：只建立一次）。
        /// </summary>
        private void EnsureConsumer(Type eventType)
        {
            if (_consumersClaimed.ContainsKey(eventType))
            {
                return;
            }

            var channel = Channel;
            var queue = QueueName(eventType);
            var routingKey = RoutingKey(eventType);

            // 持久化队列：events 不因消费者离线而丢失
            channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            channel.QueueBind(queue, _settings.ExchangeName, routingKey);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.Received += (_, args) => HandleMessageAsync(args, eventType);

            channel.BasicConsume(queue, autoAck: false, consumer: consumer);

            _consumersClaimed[eventType] = true;
            _logger.LogInformation("[EventBus] 已订阅并开始消费事件 {EventType} (queue={Queue})", eventType.Name, queue);
        }

        /// <summary>
        /// 消费单条消息：反序列化 → 分发给所有订阅该事件的处理器 → 成功 ack / 失败 reject。
        /// </summary>
        private async Task HandleMessageAsync(BasicDeliverEventArgs args, Type eventType)
        {
            if (!_handlers.TryGetValue(eventType, out var handlerTypes) || handlerTypes.Count == 0)
            {
                // 无处理器：拒绝并不重入队，避免死循环
                Channel.BasicNack(args.DeliveryTag, multiple: false, requeue: false);
                return;
            }

            // 按消息里声明的类型反序列化回具体事件实例
            IntegrationEvent? evt = null;
            try
            {
                var declaredType = Type.GetType(args.BasicProperties.Type ?? eventType.FullName ?? string.Empty)
                    ?? eventType;
                evt = JsonSerializer.Deserialize(args.Body.Span, declaredType) as IntegrationEvent;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "[EventBus] 反序列化事件 {EventType} 失败，消息已拒绝", eventType.Name);
                Channel.BasicNack(args.DeliveryTag, multiple: false, requeue: false);
                return;
            }

            if (evt is null)
            {
                Channel.BasicNack(args.DeliveryTag, multiple: false, requeue: false);
                return;
            }

            // 每个事件为每个处理器建独立 Scope，保障 Scoped 服务（如 DbContext）正确创建与释放
            using var scope = _serviceProvider.CreateScope();
            var handled = false;
            foreach (var handlerType in handlerTypes)
            {
                try
                {
                    var handler = scope.ServiceProvider.GetService(handlerType);
                    if (handler is null)
                    {
                        _logger.LogWarning("[EventBus] 处理器 {HandlerType} 未注册到 DI", handlerType.Name);
                        continue;
                    }

                    var method = handlerType.GetMethod("Handle", new[] { evt.GetType() });
                    if (method is not null)
                    {
                        await (Task)method.Invoke(handler, new object[] { evt })!;
                        handled = true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[EventBus] 处理事件 {EventType} 时 {Handler} 抛异常", eventType.Name, handlerType.Name);
                }
            }

            if (handled)
            {
                Channel.BasicAck(args.DeliveryTag, multiple: false);
            }
            else
            {
                // 无有效处理器成功执行：拒绝不重入队（留日志；真死信 DLX 后续增强）
                Channel.BasicNack(args.DeliveryTag, multiple: false, requeue: false);
            }
        }

        /// <summary>
        /// 事件类型对应的队列名（按交换机隔离）
        /// </summary>
        private string QueueName(Type eventType) => $"{QueuePrefix}.{eventType.FullName}";

        /// <summary>
        /// 事件类型对应的路由键（= FullName，交换机按此路由到各自队列）
        /// </summary>
        private static string RoutingKey(Type eventType) => eventType.FullName ?? eventType.Name;

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
