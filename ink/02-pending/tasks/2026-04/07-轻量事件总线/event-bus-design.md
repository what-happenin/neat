# 轻量级事件总线 (EventBus) 设计方案

## 1. 背景与目标
在单体应用或微服务初期，为了实现模块间的**解耦**和**异步处理**，我们需要引入事件总线机制。
当前阶段目标是引入一个**无外部依赖（In-Process）**、**轻量级**、**高性能**的事件总线，同时保留未来平滑迁移到 RabbitMQ/Kafka 等消息中间件的能力。

### 核心原则
- **解耦 (Decoupling)**: 生产者不需要知道消费者的存在。
- **异步 (Async)**: 事件发布不阻塞主线程。
- **简单 (Simplicity)**: 利用 .NET Core 原生能力 (`System.Threading.Channels`) 实现，无需部署额外组件。
- **可扩展 (Extensibility)**: 定义标准接口，未来替换实现层即可升级为分布式消息队列。

## 2. 架构设计

### 2.1 核心抽象层 (Abstractions)
位于 `Core.Infrastructure.EventBus.Abstractions`。

- **IEventBus**: 核心接口，提供发布 (`Publish`) 和订阅 (`Subscribe`) 方法。
- **IntegrationEvent**: 集成事件基类，包含事件ID、创建时间等元数据。
- **IIntegrationEventHandler<T>**: 事件处理器接口，定义如何处理特定类型的事件。

### 2.2 实现层 (Implementation)
位于 `Core.Infrastructure.EventBus.InMemory` (默认实现)。

#### 方案选型：System.Threading.Channels
我们选择 .NET Core 内置的 `System.Threading.Channels` 作为内存消息队列。
- **优势**:
  - **高性能**: 专为生产者/消费者模型设计，优于 `BlockingCollection` 或 `ConcurrentQueue`。
  - **背压 (Backpressure)**: 支持有界通道 (BoundedChannel)，防止生产过快导致内存溢出。
  - **异步原生**: 完全基于 `Task` 和 `ValueTask`，资源利用率高。

#### 工作流程
1. **发布**: 业务服务调用 `Publish(event)` -> 写入 Channel。
2. **存储**: 消息暂存在内存 Channel 中。
3. **消费**: 后台托管服务 (`BackgroundService`) 持续读取 Channel。
4. **分发**: 根据事件类型，从 DI 容器中解析对应的 `IIntegrationEventHandler<T>` 并执行。

## 3. 接口定义

```csharp
// 1. 事件基类
public record IntegrationEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime CreationDate { get; } = DateTime.UtcNow;
}

// 2. 处理器接口
public interface IIntegrationEventHandler<in TIntegrationEvent> where TIntegrationEvent : IntegrationEvent
{
    Task Handle(TIntegrationEvent @event);
}

// 3. 总线接口
public interface IEventBus
{
    void Publish<T>(T @event) where T : IntegrationEvent;
    
    // 内存版总线通常通过DI自动扫描注册，此Subscribe方法主要用于显式控制或MQ场景
    void Subscribe<T, TH>() 
        where T : IntegrationEvent 
        where TH : IIntegrationEventHandler<T>;
        
    void Unsubscribe<T, TH>() 
        where T : IntegrationEvent 
        where TH : IIntegrationEventHandler<T>;
}
```

## 4. 未来演进 (To RabbitMQ)
当业务量增长，需要独立部署 Consumer 或保证消息持久化不丢失时，只需：
1. 实现 `RabbitMQEventBus : IEventBus`。
2. `Publish` 改为发送到 Exchange。
3. `Subscribe` 改为绑定 Queue 并监听。
4. 业务代码（发布者和处理器）**零修改**。

## 5. 目录结构
```
server/Core/Infrastructure/EventBus/
├── Abstractions/
│   ├── IEventBus.cs
│   ├── IIntegrationEventHandler.cs
│   └── IntegrationEvent.cs
├── Implementations/
│   └── InMemory/
│       ├── InMemoryEventBus.cs       (实现 IEventBus, 负责写入 Channel)
│       └── InMemoryEventBusSubscriptionsManager.cs (可选，管理订阅关系)
├── Extensions/
│   └── EventBusServiceCollectionExtensions.cs
```

## 6. 使用示例

### 定义事件
```csharp
public record UserRegisteredEvent(string UserId, string Email) : IntegrationEvent;
```

### 定义处理器
```csharp
public class UserRegisteredEventHandler : IIntegrationEventHandler<UserRegisteredEvent>
{
    public async Task Handle(UserRegisteredEvent @event)
    {
        // 发送欢迎邮件...
    }
}
```

### 发布事件
```csharp
public class UserService(IEventBus eventBus)
{
    public void Register() 
    {
        // ... 业务逻辑
        _eventBus.Publish(new UserRegisteredEvent("u1", "a@b.com"));
    }
}
```
