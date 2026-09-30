using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Web.HealthChecks;

namespace Web.Extensions
{
    /// <summary>
    /// 健康检查的服务注册与端点映射。
    /// </summary>
    /// <remarks>
    /// 对外暴露两个语义不同的探针，用途不可混用：
    /// <list type="bullet">
    /// <item>
    /// <description><c>/health/live</c>（存活）：不执行任何依赖检查，仅证明进程能响应请求。
    /// 容器 restart 策略应使用它——否则数据库瞬断会导致容器被反复重启，把局部故障放大成服务雪崩。</description>
    /// </item>
    /// <item>
    /// <description><c>/health</c>（就绪）：包含数据库检查。编排层（如网关的 <c>depends_on</c>）应使用它，
    /// 确保依赖就绪后再接流量。</description>
    /// </item>
    /// </list>
    /// 两个端点均显式 <c>AllowAnonymous</c> 与 <c>DisableRateLimiting</c>，
    /// 保证编排层的探活请求不会被鉴权或全局限流拦掉（探活失败会触发容器重启，误拦代价很高）。
    /// </remarks>
    public static class HealthCheckExtensions
    {
        /// <summary>
        /// 注册健康检查服务及其依赖项检查。
        /// </summary>
        /// <param name="services">服务集合。</param>
        /// <returns>便于链式调用的服务集合。</returns>
        public static IServiceCollection AddHealthCheckModule(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddCheck<DatabaseHealthCheck>("database", tags: new[] { "ready" });

            return services;
        }

        /// <summary>
        /// 映射存活探针与就绪探针端点。
        /// </summary>
        /// <param name="endpoints">端点路由构建器。</param>
        /// <returns>便于链式调用的端点路由构建器。</returns>
        public static IEndpointRouteBuilder MapHealthModule(this IEndpointRouteBuilder endpoints)
        {
            // 就绪探针：执行全部已注册检查
            endpoints.MapHealthChecks("/health", new HealthCheckOptions
            {
                ResponseWriter = WriteReportAsync
            })
            .AllowAnonymous()
            .DisableRateLimiting();

            // 存活探针：Predicate 恒为 false 表示跳过所有检查，只验证进程本身存活
            endpoints.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false,
                ResponseWriter = WriteReportAsync
            })
            .AllowAnonymous()
            .DisableRateLimiting();

            return endpoints;
        }

        /// <summary>
        /// 以 JSON 输出健康报告。
        /// </summary>
        /// <remarks>
        /// 刻意不序列化 <see cref="HealthReportEntry.Exception"/>：异常消息常含连接串、主机名与账号，
        /// 而 <c>/health</c> 是匿名可访问端点，输出异常详情等同于对外泄露基础设施拓扑。
        /// 排障请查 Seq 日志，不要依赖本端点。
        /// </remarks>
        private static Task WriteReportAsync(HttpContext context, HealthReport report)
        {
            context.Response.ContentType = "application/json; charset=utf-8";

            var payload = new
            {
                status = report.Status.ToString(),
                totalDurationMs = Math.Round(report.TotalDuration.TotalMilliseconds, 1),
                entries = report.Entries.Select(entry => new
                {
                    name = entry.Key,
                    status = entry.Value.Status.ToString(),
                    description = entry.Value.Description,
                    durationMs = Math.Round(entry.Value.Duration.TotalMilliseconds, 1)
                })
            };

            return context.Response.WriteAsync(
                JsonSerializer.Serialize(payload),
                context.RequestAborted);
        }
    }
}
