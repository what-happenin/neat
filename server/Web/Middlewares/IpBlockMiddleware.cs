using Core.Infrastructure.Cache;
using Core.Helpers;
using Core.Enums;
using Core.Models;

namespace Web.Middlewares
{
    /// <summary>
    /// IP 黑名单拦截中间件
    /// </summary>
    public class IpBlockMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<IpBlockMiddleware> _logger;

        public IpBlockMiddleware(RequestDelegate next, ILogger<IpBlockMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ICacheService cacheService)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString();
            
            // 如果使用了反向代理，可能需要从 X-Forwarded-For 获取（但中间件顺序在 UseForwardedHeaders 之后，RemoteIpAddress 应该已被替换为真实 IP）
            // 注意：RateLimiter 配置中需要正确配置 ForwardedHeaders

            if (!string.IsNullOrEmpty(ip))
            {
                // 检查 IP 是否被封禁
                // 缓存 Key 格式: block_ip:{ip}
                var isBlocked = await cacheService.GetAsync<string>($"block_ip:{ip}");
                if (!string.IsNullOrEmpty(isBlocked))
                {
                    _logger.LogWarning("拦截被封禁 IP 的访问: {Ip}", ip);
                    
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new ResponseMessage(ErrorCode.NoPermission, "Access Denied: Your IP is blocked.", context));
                    return;
                }
            }

            await _next(context);
        }
    }
}