using System.Reflection;
using Core.Infrastructure.EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Infrastructure.EventBus
{
    /// <summary>
    /// 事件总线 DI 扩展方法
    /// <para>负责将事件总线及其相关服务注册到依赖注入容器中。</para>
    /// </summary>
    public static class EventBusServiceCollectionExtensions
    {
        /// <summary>
        /// 添加简易版事件总线 (In-Process)
        /// <para>自动扫描程序集中实现了 <see cref="IIntegrationEventHandler{T}"/> 的类，并将其注册到 DI 和事件总线中。</para>
        /// </summary>
        /// <param name="services">DI 服务集合</param>
        /// <param name="assemblies">需要扫描的业务程序集 (如 Application 层)</param>
        /// <returns></returns>
        public static IServiceCollection AddEventBus(this IServiceCollection services, params Assembly[] assemblies)
        {
            // 1. 注册 EventBus 单例
            // InMemoryEventBus 作为具体实现
            services.AddSingleton<InMemoryEventBus>();
            // IEventBus 接口映射到同一个单例实例
            services.AddSingleton<IEventBus>(static sp => sp.GetRequiredService<InMemoryEventBus>());

            // 2. 扫描并收集所有事件处理器 (IIntegrationEventHandler)
            var subscriptionInfos = new List<SubscriptionInfo>();

            foreach (var assembly in assemblies)
            {
                // 查找所有非抽象的、实现了 IIntegrationEventHandler<T> 的类
                var types = assembly.GetTypes()
                    .Where(static t => t.IsClass && !t.IsAbstract && !t.IsGenericType)
                    .SelectMany(static t => t.GetInterfaces(), static (t, i) => new { Implementation = t, Interface = i })
                    .Where(static x => x.Interface.IsGenericType && x.Interface.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>));

                foreach (var type in types)
                {
                    // 注册 Handler 到 DI (Transient: 每次处理事件时创建新实例)
                    services.AddTransient(type.Implementation); // 以自身类型注册
                    services.AddTransient(type.Interface, type.Implementation); // 以接口类型注册

                    // 记录订阅信息 (事件类型 -> 处理器类型)
                    var eventType = type.Interface.GetGenericArguments()[0];
                    subscriptionInfos.Add(new SubscriptionInfo(eventType, type.Implementation));
                }
            }

            // 3. 注册“订阅注册表”单例，供 AutoSubscriber 使用
            services.AddSingleton(new SubscriptionRegistry(subscriptionInfos));

            // 4. 注册后台托管服务
            // 该服务在应用启动时运行，负责将上面收集到的订阅信息真正注册到 EventBus 中
            services.AddHostedService<EventBusAutoSubscriber>();

            return services;
        }
    }

    /// <summary>
    /// 订阅注册表 (DTO)
    /// <para>临时存储扫描到的订阅关系，传递给 AutoSubscriber。</para>
    /// </summary>
    public record SubscriptionRegistry(List<SubscriptionInfo> Subscriptions);

    public record SubscriptionInfo(Type EventType, Type HandlerType);

    /// <summary>
    /// 自动订阅服务 (HostedService)
    /// <para>在应用程序启动时运行一次，利用反射调用 EventBus.Subscribe 将所有 Handler 绑定到对应的 Event。</para>
    /// </summary>
    public class EventBusAutoSubscriber(IEventBus eventBus, SubscriptionRegistry registry) : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken)
        {
            foreach (var sub in registry.Subscriptions)
            {
                // 利用反射调用泛型方法 Subscribe<T, TH>()
                var method = eventBus.GetType().GetMethod(nameof(IEventBus.Subscribe))
                    .MakeGenericMethod(sub.EventType, sub.HandlerType);

                method.Invoke(eventBus, null);
            }
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
