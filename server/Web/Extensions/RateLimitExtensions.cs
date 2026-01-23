using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace Web.Extensions
{
    public static class RateLimitExtensions
    {
        public static IServiceCollection AddCustomRateLimiter(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                // 1. 严格策略：针对敏感接口（登录、短信等）
                // 限制：每 IP 每分钟 10 次
                options.AddPolicy("StrictPolicy", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ip,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 2. 通用策略：针对普通业务接口
                // 限制：每用户（或IP）每分钟 600 次
                options.AddPolicy("GeneralPolicy", context =>
                {
                    // 优先使用用户ID，未登录则使用 IP
                    var userKey = context.User.Identity?.IsAuthenticated == true
                        ? context.User.FindFirst("sub")?.Value
                        : context.Connection.RemoteIpAddress?.ToString();

                    var partitionKey = userKey ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: partitionKey,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 600,
                            Window = TimeSpan.FromMinutes(1),
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                            QueueLimit = 0
                        });
                });

                // 3. OpenApi 策略 (兼容原有逻辑)
                options.AddPolicy("OpenApiPerClient", httpContext =>
                {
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
                
                // 设置拒绝时的状态码
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            return services;
        }
    }
}
