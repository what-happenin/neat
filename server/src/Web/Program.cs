using Web.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Serilog;
using Serilog.Events;
using DataAccess.Seeders;

// 1. 初始化 Serilog (Bootstrap Logger) - 确保在 host 构建前就能记录日志
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/bootstrap-log-.txt", rollingInterval: RollingInterval.Day)
    .WriteTo.Seq("http://localhost:5341") // 默认 Seq 地址，生产环境应通过环境变量覆盖
    .CreateLogger();

try
{
    Log.Information("正在启动应用程序...");

    var builder = WebApplication.CreateBuilder(args);

    // Web 宿主统一装配：日志 / 本地配置 / 各能力注册（对齐 starter-web 心智）
    builder.AddWebModule();

    // 请求体大小限制：防止无上限请求耗尽内存(DoS/OOM)。
    // 上限通过配置 RequestLimits:MaxRequestBodySizeBytes 调整，默认 100MB（与 Nginx client_max_body_size 对齐）。
    // 大文件走 OSS 客户端直传，不经过本服务；单个上传端点如需更大可用 [RequestSizeLimit] 精细放宽。
    var maxRequestBodySize = builder.Configuration.GetValue("RequestLimits:MaxRequestBodySizeBytes", 100L * 1024 * 1024);

    builder.WebHost.ConfigureKestrel(options =>
    {
        // HTTP 请求行最大大小，默认 8KB；适度放宽到 16KB，避免超长 URL 被拒，无需 int.MaxValue
        options.Limits.MaxRequestLineSize = 16 * 1024;
        // 请求缓冲区大小（缓冲阈值，非硬上限），使用默认 1MB 即可
        options.Limits.MaxRequestBufferSize = 1 * 1024 * 1024;
        // 请求正文最大字节数（硬上限）
        options.Limits.MaxRequestBodySize = maxRequestBodySize;
    });
    // 表单(multipart)上传限制：正文上限与请求体对齐；单字段值与 multipart 头恢复合理默认值
    builder.Services.Configure<FormOptions>(opt =>
    {
        opt.MultipartBodyLengthLimit = maxRequestBodySize; // multipart 请求体上限
        opt.ValueLengthLimit = 4 * 1024 * 1024;            // 单个表单字段值上限 4MB（默认值）
        opt.MultipartHeadersLengthLimit = 16 * 1024;       // multipart 头上限 16KB（默认值）
    });
    builder.Services.Configure<IISServerOptions>(opt =>
    {
        opt.MaxRequestBodySize = maxRequestBodySize;
    });

    var app = builder.Build();

    // Web 中间件管线统一装配（顺序即语义，见 Hosting/WebModule.cs）
    app.UseWebModule();

    // 数据种子初始化
    using (var scope = app.Services.CreateScope())
    {
        try
        {
            var seeders = scope.ServiceProvider.GetServices<IDataSeeder>()
                .OrderBy(s => s.Order);

            foreach (var seeder in seeders)
            {
                // 检查环境匹配
                if (seeder.Environment == "All" || seeder.Environment.Equals(app.Environment.EnvironmentName, StringComparison.OrdinalIgnoreCase))
                {
                    await seeder.SeedAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "数据种子初始化失败");
        }
    }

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
