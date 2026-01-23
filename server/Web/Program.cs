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

    //上传文件配置
    builder.WebHost.ConfigureKestrel(options =>
    {
        //HTTP 请求行的最大允许大小。 默认为 8kb
        options.Limits.MaxRequestLineSize = int.MaxValue;
        //请求缓冲区的最大大小。 默认为 1M
        options.Limits.MaxRequestBufferSize = int.MaxValue;
        //任何请求正文的最大允许大小（以字节为单位）,默认 30,000,000 字节，大约为 28.6MB
        options.Limits.MaxRequestBodySize = int.MaxValue;//限制请求长度

    });
    //设置接收文件长度的最大值。
    builder.Services.Configure<FormOptions>(opt =>
    {
        opt.ValueLengthLimit = int.MaxValue;
        opt.MultipartBodyLengthLimit = int.MaxValue;
        opt.MultipartHeadersLengthLimit = int.MaxValue;
    });
    builder.Services.Configure<IISServerOptions>(opt =>
    {
        opt.MaxRequestBodySize = int.MaxValue;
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
    builder.Services.AddCustomLocalization(builder.Environment);

    // 注册项目业务服务
    builder.Services.AddProjectServices();

    // 注册 DevTools 服务 (仅开发环境)
    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddTransient<ICodeGenService, CodeGenService>();
    }

    builder.Services.AddRateLimiter(options =>
    {
        options.AddPolicy("OpenApiPerClient", httpContext =>
        {
            // 启用 RateLimiter，中间件 + 策略 + 每个 AppKey 固定额度
            var clientId = httpContext.User.FindFirst("client_id")?.Value;
            var partitionKey = string.IsNullOrWhiteSpace(clientId)
                ? $"anon:{httpContext.Connection.RemoteIpAddress}"
                : $"client:{clientId}";

            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 1000,
                    Window = TimeSpan.FromMinutes(1),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
        });
    });

    var app = builder.Build();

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
catch (Exception ex)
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
