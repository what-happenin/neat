using DBFactory.Database;
using IServices;
using Microsoft.EntityFrameworkCore;

namespace API.Middlewares
{
    /// <summary>
    /// 数据权限中间件
    /// </summary>
    /// <remarks>
    /// 在每个请求开始时为 DbContext 注入当前用户的上下文信息（用户ID、是否超管等）
    /// 使全局查询过滤器能够基于当前用户进行数据范围过滤
    /// </remarks>
    public class DataScopeMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="next"></param>
        public DataScopeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// 中间件执行方法
        /// </summary>
        /// <param name="context">HTTP 上下文</param>
        /// <param name="userService">用户服务（从 DI 容器注入）</param>
        /// <param name="dbContextFactory">数据库上下文工厂（从 DI 容器注入）</param>
        public async Task InvokeAsync(HttpContext context, IUserService userService, IDbContextFactory dbContextFactory)
        {
            // 获取当前用户信息
            var userId = userService.GetUserId();
            var isSuperAdmin = await userService.IsSuperAdminAsync();

            // 为当前请求作用域内的所有 DbContext 实例注入用户上下文
            // 注意：由于 DbContextFactory 每次调用 CreateContext 都会创建新实例
            // 我们需要在创建后立即设置这些属性
            // 这里我们通过在 HttpContext.Items 中存储用户上下文，供后续使用
            context.Items["CurrentUserId"] = userId;
            context.Items["IsSuperAdmin"] = isSuperAdmin;

            // 预留：未来可扩展组织信息
            // context.Items["CurrentOrgId"] = currentOrgId;
            // context.Items["ScopeMode"] = DataScopeMode.OnlySelf;

            await _next(context);
        }
    }

    /// <summary>
    /// 数据权限中间件扩展方法
    /// </summary>
    public static class DataScopeMiddlewareExtensions
    {
        /// <summary>
        /// 注册数据权限中间件
        /// </summary>
        /// <param name="builder">应用程序构建器</param>
        /// <returns>应用程序构建器</returns>
        public static IApplicationBuilder UseDataScopeMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<DataScopeMiddleware>();
        }
    }
}

