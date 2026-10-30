using System.Threading.RateLimiting;
using Core.Enums;
using Core.Infrastructure.Security.OpenApi;
using Core.Models;
using Core.Options;
using Microsoft.Extensions.Options;

namespace Web.Hosting.RateLimit
{
    /// <summary>
    /// 限流策略挂载：全局兜底 + 端点专策两层模型
    /// </summary>
    /// <remarks>
    /// 两层模型：
    /// 1. 全局兜底 <c>GlobalLimiter</c>——所有请求加一道宽额度防线（已认证按 sub，否则按 IP），避免"除个别端点外全部无限流"（G2）。
    /// 2. 端点专策——通过 <c>[EnableRateLimiting("策略名")]</c> 挂到敏感端点（登录/验证码/开放平台/外部回调等）。
    /// 策略额度从 <c>RateLimitSettings:Policies</c> 读取，配合 <c>IOptionsMonitor</c> 支持配置热更新。
    /// 统一 429 响应体：<see cref="ResponseMessage"/> + <c>ErrorCode.ManyRequests</c>（G3）。
    /// </remarks>
    public static class RateLimitExtensions
    {
        public static IServiceCollection AddCustomRateLimiter(
            this IServiceCollection services, IConfiguration configuration)
        {
            // 绑定配置节（供策略 factory 经 IOptionsMonitor 读取，支持热更新）
            services.Configure<RateLimitSettingsOptions>(configuration.GetSection(RateLimitSettingsOptions.SectionName));

            services.AddRateLimiter(options =>
            {
                // 此处需要解析一次 IOptionsMonitor，供下面策略 factory 逐请求读取当前配置
                var sp = services.BuildServiceProvider();
                var monitor = sp.GetRequiredService<IOptionsMonitor<RateLimitSettingsOptions>>();

                // 取当前生效配置：Enabled=false 强制内存实现；Provider=Disabled 则限流整体关闭
                // （限流关闭时后续不注册任何策略/全局，UseRateLimiter 无操作，所有请求通过）
                var current = () =>
                {
                    var c = monitor.CurrentValue;
                    if (c != null && c.Provider != null && c.Provider.Trim().Equals("Disabled", StringComparison.OrdinalIgnoreCase))
                    {
                        return null;
                    }
                    // Enabled=false：即便配了 Redis 也强制 InMemory（语义与 CacheSettings 一致，非关停）
                    c ??= new RateLimitSettingsOptions();
                    return c;
                };

                // 工具：从策略配置取额度窗口，兜底默认
                static (int Limit, int Window) Resolve(RateLimitSettingsOptions? c, string name, int defaultLimit, int defaultWindow)
                {
                    if (c != null
                        && c.Policies != null
                        && c.Policies.TryGetValue(name, out var p)
                        && p != null)
                    {
                        return (p.PermitLimit > 0 ? p.PermitLimit : defaultLimit,
                                p.WindowSeconds > 0 ? p.WindowSeconds : defaultWindow);
                    }
                    return (defaultLimit, defaultWindow);
                }

                // 1. 全局兜底（G2）：已认证按 sub，否则按 IP；额度宽于任何端点专策，避免误遮蔽专策
                //    GlobalLimiter 为 null 时报错，故需显式返回一个通用 limiter；Provider=Disabled 用兜底 limiter 但额度极大不实际拦截
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    var c = current();
                    if (c == null)
                    {
                        // 限流整体关闭：给一个几乎不会触发的超大额度，等于不过滤
                        return RateLimitPartition.GetFixedWindowLimiter(
                            "all",
                            _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = int.MaxValue,
                                Window = TimeSpan.FromDays(1),
                                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                                QueueLimit = 0
                            });
                    }

                    var userKey = context.User.Identity?.IsAuthenticated == true
                        ? context.User.FindFirst("sub")?.Value
                        : context.Connection.RemoteIpAddress?.ToString();
                    var key = string.IsNullOrWhiteSpace(userKey) ? "unknown" : userKey;
                    var (limit, window) = Resolve(c, "GlobalPolicy", c.GlobalPermitLimit, c.GlobalWindowSeconds);

                    return RateLimitPartition.GetFixedWindowLimiter(
                        key,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limit,
                            Window = TimeSpan.FromSeconds(window),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 统一 429 响应体（G3）
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.OnRejected = async (context, _ct) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.HttpContext.Response.WriteAsJsonAsync(
                        new ResponseMessage(ErrorCode.ManyRequests, "请求过于频繁，请稍后重试", context.HttpContext));
                };

                // Provider = Disabled：关闭限流，不再注册任何策略
                if (current() == null)
                {
                    return;
                }

                // 2. 严格策略：敏感接口（登录、注册、重置等）：每 IP 每窗口 specified（默认 10/分）
                options.AddPolicy("StrictPolicy", context =>
                {
                    var c = current();
                    var (limit, window) = Resolve(c, "StrictPolicy", 10, 60);
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        ip,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limit,
                            Window = TimeSpan.FromSeconds(window),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 3. 短信/邮件策略：双重分段键 = IP + 手机号/邮箱（修正"仅按 IP"导致换 IP 绕过）
                options.AddPolicy("SmsPolicy", context =>
                {
                    var c = current();
                    var (limit, window) = Resolve(c, "SmsPolicy", 5, 60);
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    // 优先取路由/查询里的手机号或邮箱
                    var id = context.Request.RouteValues["mobile"] as string
                        ?? context.Request.RouteValues["email"] as string
                        ?? context.Request.Query["mobile"].ToString()
                        ?? context.Request.Query["email"].ToString();
                    var partitionKey = string.IsNullOrWhiteSpace(id) ? $"{ip}" : $"{ip}:{id}";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limit,
                            Window = TimeSpan.FromSeconds(window),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 4. 通用策略：普通业务接口（已认证按用户，否则按 IP）
                options.AddPolicy("GeneralPolicy", context =>
                {
                    var c = current();
                    var (limit, window) = Resolve(c, "GeneralPolicy", 600, 60);
                    var userKey = context.User.Identity?.IsAuthenticated == true
                        ? context.User.FindFirst("sub")?.Value
                        : context.Connection.RemoteIpAddress?.ToString();
                    var partitionKey = userKey ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limit,
                            Window = TimeSpan.FromSeconds(window),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 5. 上传策略：图片抓取与上传类端点（30 次/分/用户，按用户分段，配合文件体积限制防批量投毒）
                options.AddPolicy("UploadPolicy", context =>
                {
                    var c = current();
                    var (limit, window) = Resolve(c, "UploadPolicy", 30, 60);
                    var userKey = context.User.Identity?.IsAuthenticated == true
                        ? context.User.FindFirst("sub")?.Value
                        : context.Connection.RemoteIpAddress?.ToString();
                    var partitionKey = userKey ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limit,
                            Window = TimeSpan.FromSeconds(window),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 6. 外部回调策略：外部回调类端点（含未来的 Payment 回调；Payment 域当前被模板剪裁，恢复时复用本策略）
                options.AddPolicy("ExternalCallbackPolicy", context =>
                {
                    var c = current();
                    var (limit, window) = Resolve(c, "ExternalCallbackPolicy", 120, 60);
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    var path = context.Request.Path;
                    var partitionKey = $"{ip}:{path}";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limit,
                            Window = TimeSpan.FromSeconds(window),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 6. OpenApi 策略：按 client_id 分段，额度优取客户端动态 RateLimitPerMinute（走内存缓存），缺省回落全局默认。
                //    缓存由 OpenApiClientService 在新增/编辑/验签时写入（避免限流回调同步委托里 await 查库）。
                //    注意：限流中间件必须排在认证之后（见 WebModule），此处才能读到 V3 签名/令牌中的 client_id 声明。
                options.AddPolicy("OpenApiPerClient", context =>
                {
                    var c = current();
                    var (defaultLimit, window) = Resolve(c, "OpenApiPerClient", 1000, 60);
                    var clientId = context.User.FindFirst("client_id")?.Value;
                    var partitionKey = string.IsNullOrWhiteSpace(clientId)
                        ? $"anon:{context.Connection.RemoteIpAddress}"
                        : $"client:{clientId}";

                    // 动态额度：命中的客户端额度优先；未命中（未录入缓存/额度为 null）回落全局默认
                    var limit = !string.IsNullOrWhiteSpace(clientId)
                        && OpenApiRateLimitCache.TryGet(clientId, out var cachedLimit)
                        && cachedLimit is > 0
                        ? cachedLimit.Value
                        : defaultLimit;

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limit,
                            Window = TimeSpan.FromSeconds(window),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });
            });

            return services;
        }
    }
}
