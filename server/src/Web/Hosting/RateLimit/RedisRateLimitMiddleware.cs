using Core.Enums;
using Core.Models;
using Core.Options;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Web.Hosting.RateLimit;

/// <summary>
/// Redis 版限流中间件：Provider=Redis 时替代内置内存 RateLimiter，把固定窗口计数承载到 Redis。
/// 语义与内置一致：全局兜底（sub/IP 分区）+ 端点策略（[EnableRateLimiting("X")] 特性，按策略分区）。
/// InMemory 模式不受影响（仍走内置 AddRateLimiter + UseRateLimiter）。
/// </summary>
public sealed class RedisRateLimitMiddleware
{
    private const int DefaultWindowSeconds = 60;

    private readonly RequestDelegate _next;
    private readonly IOptionsMonitor<RateLimitSettingsOptions> _monitor;
    private readonly RedisFixedWindowCounter _counter;

    /// <summary>
    /// 构造函数：解析中间件依赖
    /// </summary>
    /// <param name="next">管线下一环</param>
    /// <param name="monitor">限流配置（支持热更新，策略额度窗口实时生效）</param>
    /// <param name="multiplexer">复用缓存的 Redis 连接</param>
    public RedisRateLimitMiddleware(
        RequestDelegate next,
        IOptionsMonitor<RateLimitSettingsOptions> monitor,
        IConnectionMultiplexer multiplexer)
    {
        _next = next;
        _monitor = monitor;
        _counter = new RedisFixedWindowCounter(multiplexer);
    }

    /// <summary>
    /// 执行限流判定：全局兜底 → 端点策略；任一超限即回 429
    /// </summary>
    /// <param name="context">当前请求上下文</param>
    public async Task InvokeAsync(HttpContext context)
    {
        var settings = _monitor.CurrentValue;

        // 1) 全局兜底（G2 语义）：所有请求一道防线，分区 sub / IP
        var (gLimit, gWindow) = ResolveBound(settings, "GlobalPolicy",
            settings?.GlobalPermitLimit ?? RateLimitDefaults.GlobalLimit,
            settings?.GlobalWindowSeconds ?? DefaultWindowSeconds);
        var gPartition = UserOrIpPartition(context);
        if (!_counter.TryConsume("Global", gPartition, gLimit, gWindow))
        {
            await RejectAsync(context);
            return;
        }

        // 2) 端点策略：命中 [EnableRateLimiting("X")] 的敏感端点再加一道策略级限制
        var policyName = context.GetEndpoint()?.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;
        if (!string.IsNullOrWhiteSpace(policyName))
        {
            var (pLimit, pWindow) = ResolveBound(settings, policyName, DefaultLimitFor(policyName), DefaultWindowSeconds);
            var pPartition = PartitionKeyFor(context, policyName);
            if (!_counter.TryConsume(policyName, pPartition, pLimit, pWindow))
            {
                await RejectAsync(context);
                return;
            }
        }

        await _next(context);
    }

    /// <summary>
    /// 统一超限响应（429 + 与内置一致的响应体）
    /// </summary>
    /// <param name="context">当前请求上下文</param>
    private static async Task RejectAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.Response.WriteAsJsonAsync(
            new ResponseMessage(ErrorCode.ManyRequests, "请求过于频繁，请稍后重试", context));
    }

    /// <summary>
    /// 从策略配置取额度与窗口，缺省时回落到默认值
    /// </summary>
    /// <param name="settings">当前限流配置（可为 null）</param>
    /// <param name="policyName">策略名</param>
    /// <param name="defaultLimit">缺省额度</param>
    /// <param name="defaultWindowSeconds">缺省窗口（秒）</param>
    /// <returns>（额度，窗口）</returns>
    private static (int Limit, TimeSpan Window) ResolveBound(
        RateLimitSettingsOptions? settings, string policyName, int defaultLimit, int defaultWindowSeconds)
    {
        if (settings?.Policies != null
            && settings.Policies.TryGetValue(policyName, out var p)
            && p != null)
        {
            return (p.PermitLimit > 0 ? p.PermitLimit : defaultLimit,
                TimeSpan.FromSeconds(p.WindowSeconds > 0 ? p.WindowSeconds : defaultWindowSeconds));
        }

        return (defaultLimit, TimeSpan.FromSeconds(defaultWindowSeconds));
    }

    /// <summary>
    /// 策略缺省额度表（与内置 RateLimitExtensions 的 Resolve 回退一致）
    /// </summary>
    /// <param name="policyName">策略名</param>
    /// <returns>缺省额度</returns>
    private static int DefaultLimitFor(string policyName) => policyName switch
    {
        "StrictPolicy" => RateLimitDefaults.StrictLimit,
        "SmsPolicy" => RateLimitDefaults.SmsLimit,
        "GeneralPolicy" => RateLimitDefaults.GeneralLimit,
        "UploadPolicy" => RateLimitDefaults.UploadLimit,
        "ExternalCallbackPolicy" => RateLimitDefaults.ExternalCallbackLimit,
        "OpenApiPerClient" => RateLimitDefaults.OpenApiPerClientLimit,
        _ => RateLimitDefaults.GeneralLimit,
    };

    /// <summary>
    /// 全局分区键：已认证按 sub，否则按 IP
    /// </summary>
    /// <param name="context">当前请求上下文</param>
    /// <returns>分区键</returns>
    private static string UserOrIpPartition(HttpContext context)
    {
        var userKey = context.User.Identity?.IsAuthenticated == true
            ? context.User.FindFirst("sub")?.Value
            : context.Connection.RemoteIpAddress?.ToString();
        return string.IsNullOrWhiteSpace(userKey) ? "unknown" : userKey;
    }

    /// <summary>
    /// 端点策略分区键（与内置各 policy factory 的分区规则保持一致）
    /// </summary>
    /// <param name="context">当前请求上下文</param>
    /// <param name="policyName">策略名</param>
    /// <returns>分区键</returns>
    private static string PartitionKeyFor(HttpContext context, string policyName)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        switch (policyName)
        {
            case "StrictPolicy":
                return ip;
            case "SmsPolicy":
            {
                // IP + 手机号/邮箱 双重分段（防换 IP 绕过）
                var mobile = context.Request.RouteValues["mobile"] as string
                    ?? context.Request.Query["mobile"].ToString();
                var email = string.IsNullOrWhiteSpace(mobile)
                    ? context.Request.RouteValues["email"] as string
                      ?? context.Request.Query["email"].ToString()
                    : null;
                var id = string.IsNullOrWhiteSpace(mobile) ? email : mobile;
                return string.IsNullOrWhiteSpace(id) ? ip : $"{ip}:{id}";
            }
            case "ExternalCallbackPolicy":
                return $"{ip}:{context.Request.Path}";
            case "OpenApiPerClient":
            {
                var clientId = context.User.FindFirst("client_id")?.Value;
                return string.IsNullOrWhiteSpace(clientId) ? $"anon:{ip}" : $"client:{clientId}";
            }
            case "GeneralPolicy":
            case "UploadPolicy":
                return UserOrIpPartition(context);
            default:
                return UserOrIpPartition(context);
        }
    }
}

/// <summary>
/// 限流缺省额度常量（与 RateLimitExtensions 各策略 Resolve 的回退默认保持一致）
/// </summary>
internal static class RateLimitDefaults
{
    internal const int GlobalLimit = 5000;
    internal const int StrictLimit = 10;
    internal const int SmsLimit = 5;
    internal const int GeneralLimit = 600;
    internal const int UploadLimit = 30;
    internal const int ExternalCallbackLimit = 120;
    internal const int OpenApiPerClientLimit = 1000;
}
