---
title: 日志系统总览
order: 70
lastUpdated: true
category: guide/infrastructure
---

# 日志系统总览 (Logging System)

> **核心方案**: 基于 **Serilog** + **Seq** 的结构化日志体系。
> 我们不仅记录“发生了什么”，还记录“发生在谁身上、在什么环境下、带着什么参数”。

## 1. 日志等级使用规范

为了保证生产环境日志的高信噪比，必须严格遵守等级约定：

| 等级 | 适用场景 | 建议频率 |
| :--- | :--- | :--- |
| **Debug** | 开发调试阶段，记录详细的业务流转、中间变量。 | 极高（仅限本地/测试环境） |
| **Info** | 关键业务路径点（如：登录成功、订单支付完成）。 | 中等 |
| **Warning** | 预期内的异常，虽然不报错但需关注（如：用户密码输入错误、缓存穿透）。 | 低 |
| **Error** | 程序运行时错误、外部依赖调用失败、数据不一致。 | 极低 |

---

## 2. 核心文档

- **[结构化日志架构](./structured-logging-architecture.md)**: Serilog + Seq 架构设计、环境配置策略。
- **[结构化日志开发指南](./structured-logging-guide.md)**: 实操手册、Seq 查询语法与最佳实践。

---

## 3. 日志最佳实践

1. **禁止拼接字符串**: 始终使用结构化占位符，例如：`Log.Information("User {UserId} created order {OrderId}", userId, orderId);`。
2. **携带上下文**: 在中间件层通过 `LogContext.PushProperty` 自动关联 `TraceId` 和 `TenantId`。
3. **脱敏处理**: 严禁在日志中记录用户密码、身份证号等敏感信息。

---

## 🗑️ 已废弃文档 (归档)

以下旧版方案 (NLog) 仅作历史演进参考：

- [[已废弃] 日志规范开发文档 (NLog)](./nlog-guidelines.md)
- [[已废弃] 日志架构升级方案 (V2.0)](./logging-architecture-legacy.md)

---
*最后更新：2026-10-03*
