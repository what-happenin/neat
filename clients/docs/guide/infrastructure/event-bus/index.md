---
title: 事件总线总览
order: 25
lastUpdated: true
category: guide/infrastructure
tags: [事件总线, EventBus, 总览, 解耦]
summary: "事件总线（EventBus）模块总览：用于跨模块/跨进程解耦，Provider 可切换（InMemory 单机 / RabbitMQ 集群），业务只依赖 IEventBus 接口。"
---

# 事件总线总览

事件总线是 Neat 基础设施里的**解耦通信能力**：一个业务动作发生后，通过事件把"后续动作"交给独立的处理器异步执行，调用方不关心谁在处理、处理得多重。

> **核心方案**：业务只依赖 `IEventBus` 接口，按 `EventBusSettings:Provider` 切换实现——单机单体用 **InMemory**（内存队列，默认、零依赖）；集群 / 多实例 / 负载均衡用 **RabbitMQ**（分布式，代码已实现，需部署一个 RabbitMQ 容器）。

## 1. 使用入口

- [事件总线架构设计](./事件总线架构设计.md)：Provider 切换机制、两种实现（InMemory / RabbitMQ）的原理。
- [事件总线开发指南](./事件总线开发指南.md)：实操手册——定义事件、写处理器、发布事件，三步落地。

## 2. 核心概念（速查）

| 概念 | 说明 |
| :-- | :-- |
| `IntegrationEvent` | 事件基类，携带 `Id` / `CreationDate`，所有事件继承它。 |
| `IIntegrationEventHandler<T>` | 事件处理器接口，实现 `Handle(T event)` 定义处理逻辑。 |
| `IEventBus` | 业务唯一依赖的接口：`PublishAsync` 发布、订阅由自动扫描完成。 |

## 3. 最佳实践

1. 用**业务事实**命名事件（`UserRegistered`），不用祈使句；
2. 处理器只做**一件事**，一个事件可拆多个独立处理器；
3. 涉及写入副作用时，用 `IntegrationEvent.Id` 做**幂等**；
4. **强相关同步调用仍优先**，事件总线只在真要解耦 / 异步 / 跨进程时才用。

## 4. 快速判断用哪种 Provider

| 场景 | Provider |
| :-- | :-- |
| 单机单体、开发/测试、低频事件 | `InMemory`（默认） |
| 多实例部署、需跨进程可靠传递、负载均衡消费 | `RabbitMQ` |

---

## 延伸阅读

- [模块化与架构规范](../../../architecture/standards/模块化与架构规范.md)：事件总线在模块解耦中的定位。
- [基础设施模块组织规范](../../../architecture/layering/基础设施模块组织规范.md)：横切能力如何组织。
