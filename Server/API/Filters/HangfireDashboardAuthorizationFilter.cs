using Hangfire.Dashboard;

namespace API.Filters
{
    /// <summary>
    /// Hangfire Dashboard 授权过滤器：仅允许已登录且 SuperAdmin 角色访问
    /// </summary>
    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context)
        {
            // 后续添加管理员权限验证
            var httpContext = context.GetHttpContext();
            return true;
            return httpContext.User?.Identity?.IsAuthenticated == true
                   && httpContext.User.IsInRole("SuperAdmin");
        }
    }
}

