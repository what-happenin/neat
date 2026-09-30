using DataAccess.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Web.HealthChecks
{
    /// <summary>
    /// 数据库就绪探针：以只读方式确认主库可连通。
    /// </summary>
    /// <remarks>
    /// 健康检查经 <c>AddCheck&lt;T&gt;</c> 注册为单例，而 <see cref="AppDbContext"/> 是 Scoped，
    /// 二者生命周期不匹配，因此不能构造函数直接注入，需经 <see cref="IServiceScopeFactory"/> 建作用域解析。
    /// <para>
    /// 探测仅做连通性判断，不读写任何业务数据，也不经过仓储与工作单元，
    /// 以免影响 <c>AuditInterceptor</c> 的审计字段与数据权限注入（参见《禁改红线》数据访问基座一节）。
    /// </para>
    /// </remarks>
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public DatabaseHealthCheck(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                return await dbContext.Database.CanConnectAsync(cancellationToken)
                    ? HealthCheckResult.Healthy("主库连接正常")
                    : HealthCheckResult.Unhealthy("主库无法连接");
            }
            catch (Exception ex)
            {
                // 只回传异常类型名：连接串、主机名、账号等细节不得经 /health 对外泄露
                return HealthCheckResult.Unhealthy($"主库探测失败：{ex.GetType().Name}");
            }
        }
    }
}
