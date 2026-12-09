---
title: Hangfire 集成指南
order: 1
lastUpdated: true
tags: [任务调度, Hangfire, 后台作业, 定时任务, 基础设施]
summary: "Neat 后台作业与定时任务的 Hangfire 集成说明：配置驱动的周期任务注册（appsettings RecurringJobs）、按需作业、Dashboard 鉴权与全局过滤器。"
---

# Hangfire 集成指南

Neat 的后台作业与定时任务统一由 **Hangfire** 承载：周期任务（日志清理、令牌清理、站内信清理等）按 `appsettings.json` 的 `RecurringJobs` 配置节注册，一次性作业（如行政区划文件导入）由业务事件按需入队。Dashboard 仅对 SuperAdmin 开放。

## 1. 组件选择与总体架构

- 组件：Hangfire（成熟、可视化 Dashboard、持久化、失败重试、并发控制、队列机制完善）
- 存储：
    - 开发环境：使用本地 SQL Server（不使用内存存储）
    - 生产环境：SQL Server（推荐）
    - 使用与业务相同的 DefaultConnection 连接（不单独新建数据库），Hangfire 启动时自动建表
- 承载：Web 进程内 Running Server（`AddHangfireModule` 内 `AddHangfireServer`），注册代码位于 `server/src/Web/Hosting/Composition/Infrastructure/HangfireExtensions.cs`，由 `WebModule.cs` 调用
- 周期任务：由 `appsettings.json` 的 `RecurringJobs` 配置节驱动（Id / Cron / Enabled / Args），改配置即可调整周期与开关
- 安全：Dashboard（`/admin/hangfire`）走 JWT 校验且仅对 SuperAdmin 开放

---

## 2. 包依赖与安装位置

- 安装到 server/src/Web 项目（WebHost 承载 Dashboard 与 Server）：

```powershell
# 必选（当前 Web.csproj 已引用：Hangfire.AspNetCore / Hangfire.SqlServer）
cd server/src/Web
 dotnet add package Hangfire.AspNetCore
 dotnet add package Hangfire.SqlServer

# 可选（调试增强，当前未安装）
 dotnet add package Hangfire.Console
```

> 版本统一由 `server/Directory.Packages.props` 集中管理（`Hangfire.Core` 带动 `AspNetCore`/`SqlServer`）。

---

## 3. 目录与代码规划

为理清分层职责：

- 公共与基础设施能力（Cron/标识/配置模型/全局过滤器）统一放到 `server/src/Core/Infrastructure/BackgroundJobs`。
- 业务作业代码（Job 实现与注册器）统一放到 `Services/BackgroundJobs`。
- Dashboard 鉴权与后台数据权限过滤器放 Web 层 `server/src/Web/Filters`。

目录结构：

```text
server/src/Core/Infrastructure/BackgroundJobs/
  ├─ CronHelper.cs            # 常用 Cron 封装
  ├─ JobIds.cs                # 任务 ID 常量
  ├─ RecurringJobsOptions.cs  # RecurringJobs 配置模型
  └─ LogFailureFilter.cs      # 全局作业失败日志过滤器

server/src/Services/BackgroundJobs/
  ├─ Jobs/
  │   ├─ Recurring/
  │   │   ├─ System/
  │   │   │   ├─ CleanupLogsJob.cs               # 系统登录/审计日志清理
  │   │   │   └─ CleanupExpiredRefreshTokensJob.cs  # 过期刷新令牌清理
  │   │   └─ Notification/
  │   │       └─ CleanupUserMessagesJob.cs       # 历史站内信清理
  │   └─ OnDemand/
  │       └─ System/
  │           └─ AreaImportJob.cs                # 行政区划文件导入（按需）
  └─ Scheduling/
      └─ HangfireJobRegistrar.cs   # 统一注册入口（按配置注册的循环分发）

server/src/Web/Filters/
  ├─ HangfireDashboardAuthorizationFilter.cs  # Dashboard 鉴权（JWT + SuperAdmin）
  └─ BackgroundDataScopeFilter.cs             # 后台作业数据权限上下文注入
```

### 3.1 server/src/Core/Infrastructure/BackgroundJobs（通用工具）

```csharp
// server/src/Core/Infrastructure/BackgroundJobs/CronHelper.cs
using Hangfire;

namespace Core.Infrastructure.BackgroundJobs
{
    public static class CronHelper
    {
        public static string EveryMinute => Cron.Minutely();
        public static string Every5Minutes => "*/5 * * * *";
        public static string Hourly => Cron.Hourly();
        public static string DailyAt(int hour, int minute = 0) => Cron.Daily(hour, minute);
        public static string Weekly(DayOfWeek dow, int hour, int minute = 0) => Cron.Weekly(dow, hour, minute);
    }
}
```

```csharp
// server/src/Core/Infrastructure/BackgroundJobs/LogFailureFilter.cs
using Hangfire.Server;
using Microsoft.Extensions.Logging;

namespace Core.Infrastructure.BackgroundJobs
{
    // 全局作业失败日志过滤器（已取代早期的 SafeJobRunner 包装）
    public class LogFailureFilter : IServerFilter
    {
        private readonly ILogger<LogFailureFilter> _logger;

        public LogFailureFilter(ILogger<LogFailureFilter> logger) => _logger = logger;

        public void OnPerformed(PerformedContext filterContext)
        {
            if (filterContext.Exception != null)
            {
                _logger.LogError(filterContext.Exception,
                    "Job {JobId} ({JobName}) failed: {Message}",
                    filterContext.BackgroundJob.Id,
                    filterContext.BackgroundJob.Job.ToString(),
                    filterContext.Exception.Message);
            }
        }

        public void OnPerforming(PerformingContext filterContext) { }
    }
}
```

```csharp
namespace Core.Infrastructure.BackgroundJobs
{
    public static class JobIds
    {
        // 预留未启用（appsettings RecurringJobs 与 Registrar 均未消费）
        public const string DailyStatsAggregation = "stats:daily-aggregation";
        public const string RefreshCaches = "system:refresh-caches";

        // 已启用（周期与开关由 appsettings RecurringJobs 配置驱动）
        public const string CleanupLogs = "system:cleanup-logs";
        public const string CleanupExpiredRefreshTokens = "auth:cleanup-expired-refresh-tokens";
        public const string CleanupUserMessages = "notification:cleanup-user-messages";
    }
}
```

### 3.2 server/src/Services/BackgroundJobs/Jobs（作业实现）

作业类只做「调度入口」，真正的业务逻辑委托给服务层，并提供 `ExecuteAsync()` 作为执行入口（配合 `[JobDisplayName]` 在 Dashboard 显示中文名）。

```csharp
// Jobs/Recurring/System/CleanupLogsJob.cs —— 登录日志 + 审计日志清理
public class CleanupLogsJob(ILoginLogService loginLogService, IAuditLogService auditLogService,
    IOptions<RecurringJobsOptions> options, ILogger<CleanupLogsJob> logger)
{
    [JobDisplayName("清理系统日志")]
    public async Task ExecuteAsync()
    {
        // 保留天数从 RecurringJobs 配置的 Args["RetentionDays"] 读取，缺省 90 天
        var retentionDays = /* 读取配置，缺省 90 */ 90;
        var loginLogDeleted = await loginLogService.CleanupLogsAsync(retentionDays);
        var auditLogDeleted = await auditLogService.CleanupLogsAsync(retentionDays);
        logger.LogInformation("系统日志清理完成：删除登录日志 {LoginLogDeleted} 条、审计日志 {AuditLogDeleted} 条",
            loginLogDeleted, auditLogDeleted);
    }
}
```

```csharp
// Jobs/Recurring/System/CleanupExpiredRefreshTokensJob.cs —— 过期刷新令牌清理
public class CleanupExpiredRefreshTokensJob(IIdentityUserService identityUserService)
{
    [JobDisplayName("清理过期刷新令牌")]
    public Task ExecuteAsync() => identityUserService.CleanupExpiredRefreshTokensAsync();
}
```

```csharp
// Jobs/Recurring/Notification/CleanupUserMessagesJob.cs —— 历史站内信清理
public class CleanupUserMessagesJob(IUserMessageService userMessageService)
{
    [JobDisplayName("清理历史站内信")]
    public Task ExecuteAsync()
        => userMessageService.CleanupExpiredAsync(DateTime.Now.AddMonths(-6));
}
```

> 除周期任务外，`Jobs/OnDemand/` 下还有按需触发的一次性作业，例如 `AreaImportJob`（行政区划文件导入）：由文件上传接口先创建任务记录、再入队，执行时按 `jobId` 通过实时事件推送进度，不做轮询。

### 3.3 server/src/Services/BackgroundJobs/Scheduling（统一注册）

注册器不再硬编码任务，而是**遍历 `appsettings.json` 的 `RecurringJobs.Jobs`**，按 `Id` 分发到对应作业类型；配置 `Enabled=false` 时从调度器移除同名任务。新增任务只需「加一个 `JobIds` 常量 + 一个 `case` + 一段配置」。

```csharp
// server/src/Services/BackgroundJobs/Scheduling/HangfireJobRegistrar.cs
public static class HangfireJobRegistrar
{
    public static void RegisterRecurringJobs(IRecurringJobManager manager, RecurringJobsOptions options, ILogger logger)
    {
        foreach (var item in options.Jobs)
        {
            if (string.IsNullOrWhiteSpace(item.Id)) continue;
            if (string.IsNullOrWhiteSpace(item.Cron))
            {
                logger.LogWarning("周期任务 {JobId} 未配置 Cron，跳过注册", item.Id);
                continue;
            }

            // 新增任务：在此增补一个 case 即可，不需要改其它逻辑
            switch (item.Id)
            {
                case JobIds.CleanupLogs:
                    Register<CleanupLogsJob>(manager, item, static job => job.ExecuteAsync());
                    break;
                case JobIds.CleanupExpiredRefreshTokens:
                    Register<CleanupExpiredRefreshTokensJob>(manager, item, static job => job.ExecuteAsync());
                    break;
                case JobIds.CleanupUserMessages:
                    Register<CleanupUserMessagesJob>(manager, item, static job => job.ExecuteAsync());
                    break;
                default:
                    logger.LogWarning("周期任务配置包含未知 JobId：{JobId}，已忽略", item.Id);
                    break;
            }
        }
    }

    // Enabled=true 注册/更新；否则移除，支持配置化关闭
    private static void Register<TJob>(IRecurringJobManager manager, RecurringJobOptionsItem item,
        Expression<Func<TJob, Task>> methodCall) where TJob : class
    {
        if (item.Enabled)
            manager.AddOrUpdate(item.Id!, methodCall, item.Cron!);
        else
            manager.RemoveIfExists(item.Id!);
    }
}
```

对应的 `appsettings.json` 配置节：

```json
"RecurringJobs": {
  "Jobs": [
    { "Id": "system:cleanup-logs", "Enabled": true, "Cron": "0 2 * * *", "Args": { "RetentionDays": "90" } },
    { "Id": "auth:cleanup-expired-refresh-tokens", "Enabled": true, "Cron": "0 3 * * *" },
    { "Id": "notification:cleanup-user-messages", "Enabled": true, "Cron": "0 0 1 * *" }
  ]
}
```

### 3.4 Web 层（注册、Dashboard 与权限）

Hangfire 的注册入口收敛在 `server/src/Web/Hosting/Composition/Infrastructure/HangfireExtensions.cs`，通过 `AddHangfireModule`（服务注册）与 `UseHangfireModule`（管道挂载 + 周期任务注册）两个扩展方法接入，由 `WebModule.cs` 统一调用（不在 `Program.cs` 里直接写）。

```csharp
// server/src/Web/Hosting/Composition/Infrastructure/HangfireExtensions.cs（服务注册）
public static IServiceCollection AddHangfireModule(this IServiceCollection services, IConfiguration configuration)
{
    // 使用与业务相同的 DefaultConnection，无需单独数据库
    services.AddHangfire(cfg =>
    {
        cfg.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
           .UseSimpleAssemblyNameTypeSerializer()
           .UseRecommendedSerializerSettings()
           .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
           {
               QueuePollInterval = TimeSpan.FromSeconds(15),
               SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
               CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
               UseRecommendedIsolationLevel = true,
               DisableGlobalLocks = true
           });
    });

    services.AddHangfireServer(options =>
    {
        options.WorkerCount = Environment.ProcessorCount;
        options.Queues = new[] { "default" };
    });

    // 绑定 RecurringJobs 配置节 + 将周期任务类注册进 DI（供作业激活器解析构造函数依赖）
    services.Configure<RecurringJobsOptions>(configuration.GetSection(RecurringJobsOptions.SectionName));
    services.AddTransient<CleanupLogsJob>();
    services.AddTransient<CleanupExpiredRefreshTokensJob>();
    services.AddTransient<AreaImportJob>();  // 按需作业

    return services;
}
```

```csharp
// UseHangfireModule：挂载 Dashboard + 注册全局过滤器 + 按配置注册周期任务
public static IApplicationBuilder UseHangfireModule(this IApplicationBuilder app, IConfiguration configuration, IWebHostEnvironment environment)
{
    // Dashboard：JWT 鉴权 + 仅 SuperAdmin 放行，路径 /admin/hangfire
    app.UseHangfireDashboard("/admin/hangfire", new DashboardOptions
    {
        Authorization = new[] { new HangfireDashboardAuthorizationFilter(configuration, environment) }
    });

    // 全局过滤器：后台作业数据权限上下文（行级过滤）+ 失败日志
    GlobalJobFilters.Filters.Add(new BackgroundDataScopeFilter(app.ApplicationServices));
    GlobalJobFilters.Filters.Add(new LogFailureFilter(
        app.ApplicationServices.GetRequiredService<ILogger<LogFailureFilter>>()));

    // 应用启动时按 RecurringJobs 配置注册周期任务（调整周期/开关改配置即可）
    using var scope = app.ApplicationServices.CreateScope();
    var recurring = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    var options = scope.ServiceProvider.GetRequiredService<IOptions<RecurringJobsOptions>>().Value;
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("HangfireJobRegistrar");
    HangfireJobRegistrar.RegisterRecurringJobs(recurring, options, logger);

    return app;
}
```

- Dashboard 授权过滤器（`server/src/Web/Filters/HangfireDashboardAuthorizationFilter.cs`）：从 `Authorization: Bearer {token}` / `?access_token=` / Cookie`access_token` 读取并校验 JWT（签名/颁发者/受众/有效期），仅当包含 `SuperAdmin` 角色时放行；首次带 query token 访问会把 token 写入 Cookie，便于后续同域静态资源请求复用。

```csharp
public class HangfireDashboardAuthorizationFilter(IConfiguration config, IHostEnvironment env) : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var http = context.GetHttpContext();
        // 1) 读取 Token：Header > Query > Cookie（query token 会写入 Cookie 供静态资源复用）
        // 2) 用 AuthenticationSecretKey/Issuer/Audience 校验 JWT 签名与有效期
        // 3) 角色校验：ClaimTypes.Role 或 "role" 含 SuperAdmin 时放行
        return /* 校验通过且含 SuperAdmin */ false;
    }
}
```

---

## 4. 公共代码清单（回顾）

- `server/src/Core/Infrastructure/BackgroundJobs`
    - `CronHelper`：常用 Cron 封装
    - `JobIds`：统一管理任务 ID（已启用项 + 预留项）
    - `RecurringJobsOptions`：`RecurringJobs` 配置节模型（`Jobs[].Id/Cron/Enabled/Args`）
    - `LogFailureFilter`：全局作业失败日志过滤器（取代早期 `SafeJobRunner` 包装）
- `server/src/Web/Filters`
    - `HangfireDashboardAuthorizationFilter`：Dashboard JWT 鉴权（仅 SuperAdmin）
    - `BackgroundDataScopeFilter`：后台作业数据权限上下文注入（行级过滤）

---

## 5. 已接入的定时任务与可选扩展

**当前已接入（appsettings `RecurringJobs`）**：

- `system:cleanup-logs`（每日 02:00）：清理登录日志 + 审计日志，保留天数默认 90（`Args.RetentionDays`）
- `auth:cleanup-expired-refresh-tokens`（每日 03:00）：清理过期刷新令牌
- `notification:cleanup-user-messages`（每日 01:00）：清理 6 个月前的历史站内信

**可选扩展（新增任务只需加 `JobIds` 常量 + `case` + 配置，无需改注册框架）**：

- 认证类：清理过期验证码/找回密码 Token
- 系统类：清理过期操作记录、（如需）缓存刷新
- 内容与会员：课程/内容/访问统计汇总、会员活跃度与到期提醒

---

## 6. 目录与注册约定

- 类名以 Job 结尾，提供 `ExecuteAsync()`，并用 `[JobDisplayName("中文名")]` 标注
- 注册统一由 `HangfireJobRegistrar` 进行，使用 `JobIds` 统一命名，周期/开关走 `RecurringJobs` 配置
- 需防重入的作业可在 `ExecuteAsync` 上增加并发保护特性（当前未使用，按需启用）：

```csharp
[Hangfire.DisableConcurrentExecution(timeoutInSeconds: 1800)]
```

---

## 7. Web 层接入要点

- `WebModule.cs` 调用 `AddHangfireModule`（AddHangfire + AddHangfireServer + 绑定 RecurringJobs + 注册作业类）与 `UseHangfireModule`（UseHangfireDashboard + 全局过滤器 + 启动时按配置注册周期任务），全程使用 DefaultConnection
- Dashboard 授权过滤器仅放行 SuperAdmin
- 可选提供 `/admin/jobs` 管理接口（重新注册、手动触发）

---

## 8. 运维与安全建议

- Worker：默认按 CPU 核心数分配，可视流量与作业耗时调优
- 队列：将耗时/非关键任务放入 slow 队列，关键任务留在 default
- 重试：使用 Hangfire 默认重试机制，必要时在作业内做幂等
- 监控：启用 Dashboard；如需外部告警，可在全局 `LogFailureFilter` 捕获时发送邮件/IM 通知
- 数据清理：定期清理 Hangfire 历史数据（可用内置清理器或自定义 Job）
- 安全：Dashboard 路由前加额外网关限制或 IP 白名单；接口层严格鉴权

---

## 9. 最小上线步骤（Checklist）

1) 在 server/src/Web 安装包（第2节）
2) 确认 `Core/Infrastructure/BackgroundJobs` 与 `Services/BackgroundJobs` 目录及代码就位（第3节）
3) `WebModule.cs` 接入 `AddHangfireModule` / `UseHangfireModule`（使用 DefaultConnection）；如需新任务，在 `appsettings.json` 的 `RecurringJobs` 补一条
4) 放通 `/admin/hangfire`（仅 SuperAdmin），验证 Dashboard 与执行情况
5) （可选）新增 `/admin/jobs` 管理接口

---


