---
title: Hangfire 架构重构与优化方案
order: 10
---

# Hangfire 架构重构与优化方案

本文针对当前项目中的任务调度（Hangfire）实现方式进行架构分析，并提供重构优化建议。

## 1. 现状分析

当前代码结构如下：

- **Core Infrastructure** (`server/src/Core/Infrastructure/BackgroundJobs`)
    - `SafeJobRunner.cs`: 包装器，用于异常捕获和日志记录。
    - `CronHelper.cs`: Cron 表达式助手。
    - `JobIds.cs`: 任务 ID 常量。
- **Services** (`server/src/Services/Shared/BackgroundJobs`)
    - `Jobs/`: 具体的 Job 实现类（如 `SmartRefineJob`）。
    - `Scheduling/HangfireJobRegistrar.cs`: 手动注册 Recurring Jobs 的入口。
- **Web**
    - 引用 Services 层，启动 Hangfire Server 并调用 `HangfireJobRegistrar`。

## 2. 核心架构决策：Job 应该放在哪里？

关于 **"是否应该将 Job 移动到 Web 层"** 的讨论：

| 方案 | 描述 | 优点 | 缺点 | 建议 |
| :--- | :--- | :--- | :--- | :--- |
| **Services 层** (当前) | Job 位于业务服务层，作为业务逻辑的入口之一。 | **解耦性强**：不依赖 HTTP 上下文；未来可轻松剥离为独立的 Worker 微服务；复用性高。 | 对初学者来说，可能觉得"入口"分散（Controller 在 Web, Job 在 Services）。 | ✅ **推荐保持** |
| **Web 层** | 将 Job 视为类似 Controller 的"接口层"，放在 `Web/Jobs`。 | **直观**：所有"运行入口"都在 Web 项目中；便于直接使用 Web 层特有的过滤器或中间件。 | **耦合度高**：Job 绑定了 Web 宿主，难以拆分为独立后台进程；污染 Web 项目结构。 | ❌ 不推荐 |

### 结论

**建议保持 Job 在 `Services` 层（或独立的 `Application` 层）。**
Background Job 本质上是"非 HTTP 触发的业务用例"，它属于应用逻辑的一部分，而不是 Web 表现层的一部分。将其放在 Services 层可以确保未来如果需要将后台任务拆分到独立的 Console/Docker 容器中运行，无需重构代码，只需引用 Services 程序集即可。

## 3. 过度设计 vs 必要封装

针对现有封装的评估与简化建议：

### 3.1 `SafeJobRunner` (可移除/简化)

**现状**：每个 Job 内部手动调用 `SafeJobRunner.RunAsync(...)` 来捕获异常并记录日志。
**评估**：**略显冗余**。

- Hangfire 自带完善的异常捕获、重试机制和状态记录。
- 如果需要自定义日志，建议使用 **Hangfire Filter** 统一处理，而不是在每个 Job 里写重复代码。

**重构建议**：
使用全局 Filter 替代 `SafeJobRunner`。

```csharp
// 1. 定义 Filter
public class LogFailureFilter : IServerFilter
{
    private readonly ILogger<LogFailureFilter> _logger;
    public LogFailureFilter(ILogger<LogFailureFilter> logger) => _logger = logger;

    public void OnPerformed(PerformedContext filterContext)
    {
        if (filterContext.Exception != null)
        {
            _logger.LogError(filterContext.Exception, "Job {JobId} failed", filterContext.BackgroundJob.Id);
        }
    }
    public void OnPerforming(PerformingContext filterContext) { }
}

// 2. 注册 (在 Program.cs)
GlobalJobFilters.Filters.Add(new LogFailureFilter(app.Services.GetRequiredService<ILogger<LogFailureFilter>>()));
```

**效果**：Job 代码可以简化为直接调用 Service。

### 3.2 `HangfireJobRegistrar` (保留但优化)

**现状**：手动 `AddOrUpdate` 注册所有任务。
**评估**：**必要且清晰**。
虽然可以使用 Attribute 自动扫描注册（如 `[RecurringJob("...")]`），但手动注册 (`Registrar`) 提供了一个**中心化的任务清单**，便于开发人员一眼看清系统中所有的定时任务及其频率，比分散在各个类文件中的 Attribute 更易于维护。

### 3.3 `JobIds` (保留)

**评估**：**必要**。避免魔法字符串，防止 ID 拼写错误导致任务重复注册或无法更新。

## 4. 推荐的重构代码结构 (v2.0)

### 4.1 目录结构

```
server/
  Core/
    Infrastructure/
      BackgroundJobs/
        JobIds.cs             # 仅保留常量
        (移除 SafeJobRunner, CronHelper 可选保留)
  Services/
    BackgroundJobs/
      Jobs/                   # 具体的 Job 类
        SmartRefineJob.cs
      HangfireJobRegistrar.cs # 统一注册表
```

### 4.2 简化的 Job 实现

移除 `SafeJobRunner` 后的代码更加清爽：

```csharp
public class SmartRefineJob(ISmartRefineService service)
{
    // Hangfire 支持直接依赖注入，无需手动 Resolve
    // Hangfire 默认会自动记录异常并重试

    [JobDisplayName("智能整理任务: {0}")] // 在 Dashboard 显示友好名称
    public async Task ExecuteAsync(long jobId)
    {
        await service.ExecuteRefineJobAsync(jobId);
    }
}
```

### 4.3 统一注册 (Program.cs)

在 Web 启动时：

```csharp
// Program.cs
// 注册 Hangfire 服务
builder.Services.AddHangfire(config => {
    config.UseSqlServerStorage(...)
          .UseFilter(new LogFailureFilter(...)); // 注册全局日志过滤器
});

// 注册具体 Job 类 (如果需要，通常由 DI 自动扫描 Services 程序集完成)
// builder.Services.AddScoped<SmartRefineJob>();

// 启动后注册周期任务
if (app.Environment.IsProduction()) // 建议仅生产环境自动注册，或加配置开关
{
    using (var scope = app.Services.CreateScope())
    {
        var manager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
        HangfireJobRegistrar.RegisterRecurringJobs(manager);
    }
}
```

## 5. 总结

1. **位置**：**不要移动到 Web 层**。保持在 `Services` 层以维持架构整洁和部署灵活性。
2. **清理**：移除 `SafeJobRunner`，改用全局 Filter 处理异常日志。
3. **规范**：保留 `JobIds` 和 `HangfireJobRegistrar` 以维护清晰的任务清单。
4. **特性**：利用 Hangfire 原生特性（如 `[JobDisplayName]`, `[AutomaticRetry]`）来替代手动封装。
