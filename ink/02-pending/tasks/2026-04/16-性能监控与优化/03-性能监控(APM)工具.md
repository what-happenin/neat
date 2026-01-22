# 性能监控 (APM) 工具方案

## 1. 监控分层架构
针对 .NET 8 + Vue 3 架构，推荐采用轻量级与云原生结合的监控方案。

| 层面 | 监控对象 | 推荐工具 | 备注 |
| :--- | :--- | :--- | :--- |
| **日志 (Logging)** | 结构化日志、异常堆栈 | **Serilog + Seq** | 项目已集成，适合排查具体错误 |
| **指标 (Metrics)** | CPU、内存、GC、RPS | **Prometheus + Grafana** | 运维监控标准 |
| **链路 (Tracing)** | 请求全链路耗时 | **OpenTelemetry** | .NET 8 原生支持 |
| **前端 (RUM)** | 页面加载、JS报错 | **Sentry** 或 **Umami** | 监控用户真实体验 |

## 2. 后端监控实施 (OpenTelemetry)

### 2.1 引入依赖
在 `Web.csproj` 中添加 OpenTelemetry 相关包：
```xml
<PackageReference Include="OpenTelemetry.Extensions.Hosting" Version="1.7.0" />
<PackageReference Include="OpenTelemetry.Instrumentation.AspNetCore" Version="1.7.0" />
<PackageReference Include="OpenTelemetry.Instrumentation.EntityFrameworkCore" Version="1.0.0-beta.9" />
<PackageReference Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" Version="1.7.0" />
```

### 2.2 配置 Program.cs
```csharp
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;

// ...

var serviceName = "Neat.API";
var serviceVersion = "1.0.0";

builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder =>
    {
        tracerProviderBuilder
            .AddSource(serviceName)
            .SetResourceBuilder(
                ResourceBuilder.CreateDefault()
                    .AddService(serviceName: serviceName, serviceVersion: serviceVersion))
            .AddAspNetCoreInstrumentation() // 监控 API 请求
            .AddHttpClientInstrumentation() // 监控外部 HTTP 调用
            .AddEntityFrameworkCoreInstrumentation(options => options.SetDbStatementForText = true) // 监控 EF Core SQL
            .AddOtlpExporter(); // 导出到 Jaeger/Aspire/Seq
    })
    .WithMetrics(metricsProviderBuilder =>
    {
        metricsProviderBuilder
            .AddMeter(serviceName)
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation() // GC, CPU, Mem
            .AddOtlpExporter();
    });
```

### 2.3 可视化平台
- **Seq (增强版)**: 较新版本的 Seq (2023.4+) 支持接收 OTLP Traces。如果项目已经部署了 Seq，这是成本最低的方案。
- **Aspire Dashboard**: 如果在开发环境使用 .NET Aspire，自带极其强大的仪表盘。
- **Jaeger/Zipkin**: 传统的分布式链路追踪 UI。

## 3. 前端监控 (RUM)
前端需要关注**首屏加载时间 (FCP)**、**交互延迟 (FID)** 和 **JS 运行时错误**。

### 3.1 简单方案 (Sentry)
Sentry 提供了最完善的前端监控 SDK。
1.  注册 Sentry 账号创建项目。
2.  `admin` 项目安装: `npm install @sentry/vue --save`
3.  `main.ts` 初始化:
    ```javascript
    import * as Sentry from "@sentry/vue";

    Sentry.init({
      app,
      dsn: "YOUR_DSN_HERE",
      integrations: [
        new Sentry.BrowserTracing({
          // Set 'tracePropagationTargets' to control for which URLs distributed tracing should be enabled
          tracePropagationTargets: ["localhost", /^https:\/\/yourserver\.io\/api/],
          routingInstrumentation: Sentry.vueRouterInstrumentation(router),
        }),
      ],
      tracesSampleRate: 1.0, // 生产环境建议调低，如 0.1
    });
    ```

## 4. 实时诊断工具 (dotnet tools)
当服务器出现 CPU 飙高或内存泄漏，无法通过日志定位时，使用 .NET CLI 工具。

1.  **安装工具**:
    ```bash
    dotnet tool install --global dotnet-counters
    dotnet tool install --global dotnet-dump
    ```
2.  **实时查看指标**:
    ```bash
    # 查看 API 进程的 GC、CPU、内存情况
    dotnet-counters monitor -p <ProcessID> --refresh-interval 1 System.Runtime
    ```
3.  **内存泄漏分析**:
    ```bash
    dotnet-dump collect -p <ProcessID>
    dotnet-dump analyze dump_file
    > dumpheap -stat  # 查看占用内存最多的对象
    ```

## 5. 总结推荐
- **初期 (当前)**: 继续深入使用 **Seq**。不仅用于记日志，开启 Seq 的 Tracing 支持，配合 OpenTelemetry 即可满足大部分需求。
- **中期 (容器化)**: 部署 Prometheus + Grafana 收集 Docker 容器指标。
