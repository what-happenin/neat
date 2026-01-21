using Web.Extensions;
using Web.Middlewares;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http.Features;
using Domain.Dtos;
using NLog;
using NLog.Web;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using DataAccess.Seeders;
using Services.Dev;

var builder = WebApplication.CreateBuilder(args);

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

//注入NLog记录日志
builder.Logging.AddNLog("nlog.config");

// 获取NLog Logger用于程序启动日志
var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();

//Autofac注入 (已移除，改用原生 DI)
//builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
//builder.Host.ConfigureContainer<ContainerBuilder>(builder => builder.ConfigureAutofacModule());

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

if (app.Environment.IsDevelopment())
{
    //使用Swagger中间件
    app.UseSwaggerModule();
}

//使用静态文件
app.UseStaticFiles();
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
            logger.Error(ex, "数据种子初始化失败");
        }
    }

// 记录程序启动完成日志
logger.Info("========== 应用程序启动完成，开始监听请求 ==========");

try
{
    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "应用程序异常终止");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
