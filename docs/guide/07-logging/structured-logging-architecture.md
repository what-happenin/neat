---
title: 结构化日志架构
order: 10
lastUpdated: true
---

# 结构化日志架构 (Serilog + Seq)

> **适用范围**: 架构师、运维人员、后端开发 Lead

## 1. 核心设计理念

本项目 (Neat) 采用 **Serilog + Seq** 作为下一代日志架构，旨在替代传统的文本文件日志 (NLog)，解决“检索困难”、“上下文缺失”和“无法聚合分析”的三大痛点。

### 1.1 为什么选择 Serilog + Seq？

*   **结构化能力**: 日志不再是死板的文本行，而是可查询的 JSON 对象。例如，你可以直接筛选 `UserId == 10086 && Elapsed > 500`。
*   **轻量级聚合**: 相比于 ELK (Elasticsearch) 的沉重（4GB+ 内存），Seq 专为 .NET 生态打造，单容器部署仅需几百 MB 内存，对中小型团队极度友好。
*   **配置驱动**: 所有日志行为（级别、输出目标、脱敏策略）完全由 `appsettings.json` 控制，支持热更新和环境隔离。

### 1.2 架构图

```mermaid
graph TD
    A[应用代码] -->|ILogger 结构化打点| B[Serilog 核心]
    
    subgraph Serilog Pipeline
    B --> C{环境路由}
    C -->|Dev| D[Console Sink]
    C -->|Prod| E[File Sink (JSON)]
    C -->|All| F[Seq Sink (HTTP)]
    end
    
    subgraph 基础设施
    F --> G[Seq Server (Docker)]
    E --> H[Filebeat/Logstash]
    end
    
    I[ManagerLogs] -.->|业务审计| J[SQL Database]
```

---

## 2. 环境配置策略

我们采用 **Configuration-First** 策略，针对开发和生产环境制定了截然不同的日志行为。

### 2.1 开发环境 (Development)

**目标**: 调试友好，信息详尽，但要抑制框架噪音。

*   **配置文件**: `appsettings.Development.json`
*   **输出目标**:
    *   `Console`: 美化控制台，方便实时查看。
    *   `Seq`: `http://localhost:5341`，提供强大的检索能力。
    *   `File`: `logs/log-.txt` (常规) + `logs/error-.txt` (异常)。
*   **降噪策略**:
    *   `Microsoft`: `Warning` (屏蔽常规请求日志)。
    *   `Microsoft.EntityFrameworkCore`: `Warning` (屏蔽海量 SQL 语句，除非报错)。
    *   `System`: `Warning`。

### 2.2 生产环境 (Production)

**目标**: 性能优先，机器可读，关注异常与关键流。

*   **配置文件**: `appsettings.Production.json`
*   **输出目标**:
    *   `Seq`: 远程服务器，需配置 `apiKey`。
    *   `File`: `logs/log.json` (Compact JSON 格式)，方便被 Filebeat 等工具采集。
    *   **禁用 Console**: 避免高并发下的同步锁性能瓶颈。
*   **级别策略**:
    *   `MinimumLevel`: `Information`。
    *   `Microsoft.AspNetCore.Hosting.Diagnostics`: `Error` (由 Serilog RequestLogging 接管请求日志)。

### 2.3 配置参考

#### 配置项速查表

| 配置节点 | 说明 | 推荐值 (Dev/Prod) |
| :--- | :--- | :--- |
| **MinimumLevel** | 最低日志级别控制 | Dev: `Debug`; Prod: `Information` |
| **Override** | 覆盖特定命名空间的日志级别 | `Microsoft`: `Warning` (减少框架噪音) |
| **WriteTo** | 日志输出目标 (Sink) | Console (仅Dev), File, Seq |
| **Enrich** | 附加上下文信息 | FromLogContext, WithMachineName, WithThreadId |
| **Properties** | 固定附加属性 | Environment, Application |

---

## 3. 关键技术实现

### 3.1 扩展方法封装

为保持 `Program.cs` 整洁，我们将 Serilog 初始化逻辑封装在 `SerilogExtensions.cs` 中：

```csharp
// server/Web/Extensions/SerilogExtensions.cs
public static void AddSerilogLogging(this WebApplicationBuilder builder)
{
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());
}
```

### 3.2 高性能请求日志

我们禁用了 ASP.NET Core 默认的冗长请求日志，改用 `Serilog.AspNetCore.RequestLogging` 中间件。

```csharp
// Program.cs
app.UseSerilogRequestLogging(options =>
{
    // 将整个请求合并为一条摘要日志
    options.MessageTemplate = "Handled {RequestPath}";
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        // 注入额外上下文
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"]);
    };
});
```

这将产生如下高质量日志：
> `Handled /api/user/profile` (200 OK, 15ms)

### 3.3 链路追踪 (Trace Context)

系统通过中间件自动注入 `RequestId`，并在 Serilog 中通过 `LogContext` 推送，确保所有日志都能关联到同一次 HTTP 请求。

---

## 4. 常见问题 (FAQ)

*   **Q: 日志文件会无限增长吗？**
    *   A: 不会。配置了 `rollingInterval: Day` 和 `retainedFileCountLimit: 7`，系统会自动按天滚动并清理 7 天前的旧日志。
*   **Q: 异常日志需要单独存吗？**
    *   A: 强烈推荐。我们配置了单独的 `error-.txt` Sink (`restrictedToMinimumLevel: Error`)，让你在生产环境出问题时能瞬间定位错误堆栈，而不用在海量 Info 日志中大海捞针。
*   **Q: ManagerLogs 表还需要吗？**
    *   A: 需要。`ManagerLogs` 用于**业务审计**（如“张三修改了密码”），这是给管理员看的业务功能。Serilog 用于**技术排查**（如“数据库连接超时”），这是给开发/运维看的。两者职责分离。
