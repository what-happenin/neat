using Web.Hosting;
using Web.Hosting.Composition;
using Web.Hosting.Composition.Infrastructure;
using Web.Hosting.Trace;
using Serilog;

// 1. 初始化 Serilog (Bootstrap Logger) - 确保在 host 构建前就能记录日志
Log.Logger = SerilogExtensions.CreateBootstrapLogger();

try
{
    Log.Information("正在启动应用程序...");

    var builder = WebApplication.CreateBuilder(args);

    // Web 宿主统一装配：日志 / 本地配置 / 宿主限制 / 各能力注册（对齐 starter-web 心智）
    builder.AddWebModule();

    var app = builder.Build();

    // Web 中间件管线统一装配（顺序即语义，见 Hosting/WebModule.cs）
    app.UseWebModule();

    // 数据种子初始化
    await app.SeedDataAsync();

    // 周期任务初始化：一次性种子导入（appsettings → DB，仅首次）+ 按 DB 注册调度器（DB 优先的唯一事实源）
    await app.InitializeHangfireRecurringJobsAsync();

    // 记录程序启动完成日志
    Log.Information("========== 应用程序启动完成，开始监听请求 ==========");

    app.Run();
}
catch (Exception ex) when (ex.GetType().Name is not "StopTheHostException" and not "HostAbortedException")
{
    Log.Fatal(ex, "应用程序异常终止");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

// 为了在测试中能够访问 Program 类
public partial class Program { }
