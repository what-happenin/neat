using System.Reflection;
using Core.Infrastructure.EventBus.Abstractions;
using Core.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Infrastructure.EventBus
{
    /// <summary>
    /// 事件总线 DI 扩展方法
    /// <para>负责将事件总线及其相关服务注册到依赖注入容器中。</para>
    /// <para>Provider 由 <c>EventBusSettings:Provider</c> 配置决定（InMemory / RabbitMQ）。
    /// 业务代码只依赖 <see cref="IEventBus"/> 接口，切换 provider 不触碰业务。</para>
    /// </summary>
    public static class EventBusServiceCollectionExtensions
    {
        /// <summary>
        /// 添加事件总线（读配置选 provider）
        /// <para>- InMemory：单机单体内部解耦（默认）；- RabbitMQ：集群 / 多实例 / 负载均衡。</para>
        /// </summary>
        /// <param name="services">DI 服务集合</param>
        /// <param name="configuration">应用配置（读 EventBusSettings:Provider）</param>
        /// <param name="assemblies">需要扫描的业务程序集（如 Services 层）</param>
        /// <returns></returns>
        public static IServiceCollection AddEventBus(
            this IServiceCollection services,
            IConfiguration configuration,
            params Assembly[] assemblies)
        {
            var settings = configuration.GetSection(EventBusSettingsOptions.SectionName)
                .Get<EventBusSettingsOptions>() ?? new EventBusSettingsOptions();

            switch (settings.Provider?.Trim().ToLowerInvariant())
            {
                case "rabbitmq":
                    return services.AddRabbitMqEventBus(assemblies);

                case "inmemory":
                default:
                    return services.AddInMemoryEventBus(assemblies);
            }
        }

        /// <summary>
        /// 添加内存事件总线（In-Process，单机默认）
        /// </summary>
        private static IServiceCollection AddInMemoryEventBus(this IServiceCollection services, Assembly[] assemblies)
        {
            // 注册 EventBus 单例；IEventBus 接口映射到同一实例
            services.AddSingleton<InMemoryEventBus>();
            services.AddSingleton<IEventBus>(static sp => sp.GetRequiredService<InMemoryEventBus>());

            // 统一扫描并注册订阅器
            services.RegisterHandlerSubscriptions(assemblies);

            return services;
        }

        /// <summary>
        /// 添加 RabbitMQ 分布式事件总线（集群 / 多实例 / 负载均衡）
        /// </summary>
        private static IServiceCollection AddRabbitMqEventBus(this IServiceCollection services, Assembly[] assemblies)
        {
            // 注册 EventBus 单例；IEventBus 接口映射到同一实例
            // RabbitMqEventBus 从 IOptions<EventBusSettingsOptions> 读取连接参数（Host/Port/账号/Exchange）
            services.AddSingleton<RabbitMqEventBus>();
            services.AddSingleton<IEventBus>(static sp => sp.GetRequiredService<RabbitMqEventBus>());

            // 统一扫描并注册订阅器（与 InMemory 共用，保证两种 provider 订阅机制一致）
            services.RegisterHandlerSubscriptions(assemblies);

            return services;
        }

        /// <summary>
        /// 扫描业务程序集，收集所有 <see cref="IIntegrationEventHandler{T}"/> 并注册到 DI，
        /// 由 <see cref="EventBusAutoSubscriber"/> 在启动时完成订阅绑定。
        /// </summary>
        private static IServiceCollection RegisterHandlerSubscriptions(this IServiceCollection services, Assembly[] assemblies)
        {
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

            // 注册“订阅注册表”单例，供 AutoSubscriber 使用
            services.AddSingleton(new SubscriptionRegistry(subscriptionInfos));

            // 注册后台托管服务：应用启动时把订阅关系真正绑定到 EventBus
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
