using Serilog;
using Serilog.Context;
using System.Reflection;
using Core.Infrastructure.EventBus;
using Web.Hosting.Composition;
using Web.Hosting.Composition.Infrastructure;
using Web.Hosting.Cors;
using Web.Hosting.Localization;
using Web.Hosting.RateLimit;
using Web.Hosting.Trace;
using Web.Hosting.Middlewares;

namespace Web.Hosting
{
    /// <summary>
    /// Web 宿主统一装配入口（对齐 Java starter-web 心智）：
    /// 聚合各关注点的服务注册与中间件管线，<c>Program.cs</c> 只调用它。
    /// </summary>
    /// <remarks>
    /// [装配层] 只做"接线"，不含契约：错误码/响应契约仍在 Core，不在此定义。
    /// </remarks>
    public static class WebModule
    {
        /// <summary>
        /// 注册 Web 相关服务（基础设施能力 + Web 关注点）。
        /// </summary>
        public static WebApplicationBuilder AddWebModule(this WebApplicationBuilder builder)
        {
            // 日志与本地配置需最先加载（后续绑定/读取依赖它们）
            builder.AddSerilogLogging();
            builder.AddLocalConfiguration();
            builder.ConfigureHostLimits();   // Kestrel / 表单 / IIS 请求体限制

            var services = builder.Services;
            var configuration = builder.Configuration;
            var environment = builder.Environment;

            // 基础设施能力
            services.AddConfigurationOptions(configuration);
            services.AddDatabaseModule(configuration);
            services.AddIdentityModule(configuration);
            services.AddHttpModule();
            services.AddStorageModule(configuration, environment);
            services.AddAiModule(configuration);
            services.AddEmailService();
            services.AddSecurityServices();
            services.AddCacheModule(configuration);
            // 滑块行为验证码（题面生成/轨迹判定走 LazySlideCaptcha，缓存复用 AddCacheModule 的 ICacheService）
            services.AddSlideCaptchaModule(configuration, environment);
            services.AddRealtimeServices();
            services.AddHangfireModule(configuration);
            services.AddIOModule();
            services.AddParsingModule();

            // 其他基础设施能力：事件总线（读 EventBusSettings:Provider，默认 InMemory；扫描 Services 层处理器）
            services.AddEventBus(configuration, Assembly.Load("Services"));

            // 安全响应头选项（Security:Headers 配置节，缺省用默认值）
            services.AddOptions<SecurityHeaderOptions>()
                .Bind(configuration.GetSection(SecurityHeaderOptions.SectionName));

            // Web 关注点
            services.AddControllersModule();
            services.AddCorsModule(configuration, environment);
            services.AddSwaggerModule();
            services.AddCustomLocalization(environment);
            services.AddCustomRateLimiter(configuration);
            services.AddHealthCheckModule();
            services.AddForwardedHeadersConfiguration();
            services.AddResponseCompression(static options =>
            {
                // 显式 MIME 白名单（与 nginx gzip_types 对齐）：
                // 仅压缩文本类/JSON/JS/CSS/SVG；SSE(text/event-stream) 等流式类型天然不在白名单内，不会被压缩破坏。
                options.EnableForHttps = true; // 生产经 nginx 前置由 nginx 压；直连 https 场景后端兜底
                options.MimeTypes = ["text/plain", "text/css", "application/json", "application/javascript", "application/xml", "text/xml", "image/svg+xml"];
            });

            // 业务服务（反射批量注册）
            services.AddProjectServices();

            return builder;
        }

        /// <summary>
        /// 装配中间件管线（顺序即语义，勿随意调整）。
        /// </summary>
        public static WebApplication UseWebModule(this WebApplication app)
        {
            // 1) 反向代理头必须最前，确保后续拿到真实 IP
            app.UseForwardedHeaders();

            // 1.5) 安全响应头（在代理头之后、任何业务端点之前，保证 200/401/404/健康检查全链路都有头）
            app.UseMiddleware<SecurityHeadersMiddleware>();

            // 1.6) 响应压缩（gzip，性能 P1 官方立项）：置于静态文件/路由之前对响应生效；
            //     MIME 白名单不含 text/event-stream，SSE 实时通道不被压缩破坏。
            app.UseResponseCompression();

            // 2) RequestId 链路追踪
            app.Use(static async (context, next) =>
            {
                using (LogContext.PushProperty("RequestId", context.TraceIdentifier))
                {
                    await next();
                }
            });

            // 3) 开发环境启用 Swagger
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerModule();
            }

            app.UseStaticFiles();

            // 4) 请求日志
            app.UseSerilogRequestLogging(options =>
            {
                options.MessageTemplate = "Handled {RequestPath}";
                options.EnrichDiagnosticContext = static (diagnosticContext, httpContext) =>
                {
                    diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
                    diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"]);
                };
            });

            // 5) 全局异常
            app.UseMiddleware<GlobalExceptionMiddleware>();

            // 6) 路由 / 跨域 / IP 黑名单
            app.UseRouting();
            app.UseCors("cors");
            app.UseMiddleware<IpBlockMiddleware>();

            // 7) 认证 → 限流 → 数据权限 → 实时 → 授权（顺序不可换）
            //    限流必须排在认证之后：OpenApiPerClient / GeneralPolicy 等策略要读 context.User 中的
            //    client_id / sub 声明，认证在前才能拿到；登录防爆破类（StrictPolicy 按 IP）不受影响。
            app.UseAuthentication();
            UseRateLimit(app);
            app.UseDataScopeMiddleware();
            app.UseRealtime();
            app.UseAuthorization();

            // 8) Hangfire Dashboard + 作业注册
            app.UseHangfireModule(app.Configuration, app.Environment);

            // 9) 端点映射
            app.MapControllers();
            app.MapHealthModule();

            return app;
        }

        /// <summary>
        /// 挂载限流中间件：RateLimitSettings:Enabled=false 整体关闭；后端跟随 CacheSettings:Provider
        /// （Redis → RedisRateLimitMiddleware；其余 → 内置内存 UseRateLimiter）
        /// </summary>
        /// <param name="app">应用宿主</param>
        private static void UseRateLimit(WebApplication app)
        {
            // 限流总开关：false = 整体关闭（不挂任何限流中间件）
            if (!(bool.TryParse(app.Configuration["RateLimitSettings:Enabled"], out var rateEnabled) ? rateEnabled : true))
            {
                return;
            }

            // 后端一律跟随缓存统一开关 CacheSettings:Provider（限流不再有独立 Provider/Disabled）
            var cacheEnabled = bool.TryParse(app.Configuration["CacheSettings:Enabled"], out var enabled) && enabled;
            var cacheProvider = app.Configuration["CacheSettings:Provider"]?.Trim() ?? string.Empty;

            if (cacheProvider.Equals("Redis", StringComparison.OrdinalIgnoreCase) && cacheEnabled)
            {
                // Redis 承载限流计数（依赖缓存注册的共享 IConnectionMultiplexer）
                app.UseMiddleware<RedisRateLimitMiddleware>();
                return;
            }

            // 内存后端：内置 FixedWindowRateLimiter（本机/测试默认路径）
            app.UseRateLimiter();
        }
    }
}
