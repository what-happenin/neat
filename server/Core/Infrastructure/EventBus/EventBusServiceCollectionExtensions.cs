using System.Reflection;
using Core.Infrastructure.EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.Infrastructure.EventBus;

public static class EventBusServiceCollectionExtensions
{
    /// <summary>
    /// 添加简易版事件总线 (In-Process)
    /// </summary>
    /// <param name="services"></param>
    /// <param name="assemblies">需要扫描的程序集</param>
    /// <returns></returns>
    public static IServiceCollection AddEventBus(this IServiceCollection services, params Assembly[] assemblies)
    {
        // 1. 注册 EventBus 单例
        services.AddSingleton<InMemoryEventBus>();
        services.AddSingleton<IEventBus>(sp => sp.GetRequiredService<InMemoryEventBus>());

        // 2. 扫描并注册所有 IIntegrationEventHandler
        var subscriptionInfos = new List<SubscriptionInfo>();

        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericType)
                .SelectMany(t => t.GetInterfaces(), (t, i) => new { Implementation = t, Interface = i })
                .Where(x => x.Interface.IsGenericType && x.Interface.GetGenericTypeDefinition() == typeof(IIntegrationEventHandler<>));

            foreach (var type in types)
            {
                // 注册 Handler 到 DI (Transient)
                services.AddTransient(type.Implementation); // Self
                services.AddTransient(type.Interface, type.Implementation); // Interface

                // 记录订阅信息
                var eventType = type.Interface.GetGenericArguments()[0];
                subscriptionInfos.Add(new SubscriptionInfo(eventType, type.Implementation));
            }
        }

        // 3. 注册订阅信息供 EventBus 使用
        services.AddSingleton(new SubscriptionRegistry(subscriptionInfos));

        // 4. 注册后台初始化服务，用于启动时自动订阅
        services.AddHostedService<EventBusAutoSubscriber>();

        return services;
    }
}

/// <summary>
/// 订阅注册表
/// </summary>
public record SubscriptionRegistry(List<SubscriptionInfo> Subscriptions);

public record SubscriptionInfo(Type EventType, Type HandlerType);

/// <summary>
/// 自动订阅服务
/// </summary>
public class EventBusAutoSubscriber(IEventBus eventBus, SubscriptionRegistry registry) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        foreach (var sub in registry.Subscriptions)
        {
            // 反射调用 Subscribe
            // void Subscribe<T, TH>()
            var method = eventBus.GetType().GetMethod(nameof(IEventBus.Subscribe))!
                .MakeGenericMethod(sub.EventType, sub.HandlerType);
            
            method.Invoke(eventBus, null);
        }
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
