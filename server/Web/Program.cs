using Web.Extensions;
using Web.Middlewares;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http.Features;
using Domain.Dtos;
using Serilog;
using Serilog.Events;
using Serilog.Context;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using DataAccess.Seeders;
using Services.Dev;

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

    // 使用扩展方法注册 Serilog
    builder.AddSerilogLogging();

    // 添加本地配置
    builder.AddLocalConfiguration();

    // 请求体大小限制：防止无上限请求耗尽内存(DoS/OOM)。
    // 上限通过配置 RequestLimits:MaxRequestBodySizeBytes 调整，默认 100MB（与 Nginx client_max_body_size 对齐）。
    // 大文件走 OSS 客户端直传，不经过本服务；单个上传端点如需更大可用 [RequestSizeLimit] 精细放宽。
    var maxRequestBodySize = builder.Configuration.GetValue<long>("RequestLimits:MaxRequestBodySizeBytes", 100L * 1024 * 1024);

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

    // DI 模块注册
    builder.Services.AddConfigurationOptions(builder.Configuration);
    builder.Services.AddDatabaseModule(builder.Configuration);
    builder.Services.AddIdentityModule(builder.Configuration);
    builder.Services.AddControllersModule();
    builder.Services.AddCorsModule(builder.Configuration);
    builder.Services.AddHttpModule();
    builder.Services.AddStorageModule(builder.Configuration, builder.Environment);
    builder.Services.AddAiModule(builder.Configuration);
    builder.Services.AddRealtimeServices();
    builder.Services.AddSmsServices();
    builder.Services.AddEmailService();
    builder.Services.AddSecurityServices();
    builder.Services.AddCacheModule(builder.Configuration);
    builder.Services.AddHangfireModule(builder.Configuration);
    builder.Services.AddIOModule();
    builder.Services.AddParsingModule();
    builder.Services.AddDataOrgModule();
    builder.Services.AddSwaggerModule();
    builder.Services.AddHealthCheckModule();
    builder.Services.AddCustomLocalization(builder.Environment);

    // 注册项目业务服务
    builder.Services.AddProjectServices();

    // 注册 DevTools 服务 (仅开发环境)
    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddTransient<ICodeGenService, CodeGenService>();
    }

    // 配置反向代理头
    builder.Services.AddForwardedHeadersConfiguration();

    // 配置限流策略
    builder.Services.AddCustomRateLimiter();

    var app = builder.Build();

    // 启用 ForwardedHeaders 中间件 - 必须在最前面，确保后续中间件获取到真实 IP
    app.UseForwardedHeaders();

    // RequestId 链路追踪中间件 - 必须尽早添加
    app.Use(async (context, next) =>
    {
        var requestId = context.TraceIdentifier;
        // 将 RequestId 注入到 Serilog 上下文中
        using (LogContext.PushProperty("RequestId", requestId))
        {
            await next();
        }
    });

    if (app.Environment.IsDevelopment())
    {
        //使用Swagger中间件
        app.UseSwaggerModule();
    }

    //使用静态文件
    app.UseStaticFiles();

    // 启用 Serilog 请求日志 (高效聚合日志)
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "Handled {RequestPath}";
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"]);
        };
    });

    // 全局异常处理中间件
    app.UseMiddleware<GlobalExceptionMiddleware>();

    //使用路由
    app.UseRouting();
    //使用跨域
    app.UseCors("cors");

    // IP 黑名单拦截
    app.UseMiddleware<IpBlockMiddleware>();

    //接口限流
    app.UseRateLimiter();
    //启用认证
    app.UseAuthentication();

    // 注入数据权限上下文（需在认证之后、授权之前）
    app.UseDataScopeMiddleware();

    // 启用实时通知中间件（处理SSE连接）
    app.UseRealtime();

    //授权服务
    app.UseAuthorization();

    // 挂载 Hangfire Dashboard 和 注册作业
    app.UseHangfireModule(app.Configuration, app.Environment);

    //映射路由
    app.MapControllers();

    // 健康检查端点：/health（就绪，含数据库探测）与 /health/live（存活，供容器 restart 策略使用）
    app.MapHealthModule();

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
catch (Exception ex) when (ex.GetType().Name is not "StopTheHostException" && ex.GetType().Name is not "HostAbortedException")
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
