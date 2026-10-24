using DataAccess.Database;
using Contracts;
using Microsoft.EntityFrameworkCore;
using Core.Enums;
using Domain.Entities.Identity;

namespace Web.Hosting.Middlewares
{
    /// <summary>
    /// 数据权限中间件
    /// </summary>
    /// <remarks>
    /// 在每个请求开始时为 DbContext 注入当前用户的上下文信息（用户ID、是否超管等）
    /// 使全局查询过滤器能够基于当前用户进行数据范围过滤。
    /// 行级过滤依据 <c>ApplicationUser.DataScope</c>（用户级数据权限）。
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
        /// <param name="currentUserService">当前用户服务（从 DI 容器注入）</param>
        /// <param name="dbContext">数据库上下文（从 DI 容器注入）</param>
        /// <param name="logger">日志服务</param>
        public async Task InvokeAsync(HttpContext context, ICurrentUserService currentUserService, AppDbContext dbContext, ILogger<DataScopeMiddleware> logger)
        {
            // 获取当前用户信息
            var userId = currentUserService.GetUserId();
            var isSuperAdmin = await currentUserService.IsSuperAdminAsync();
            var userName = currentUserService.GetUserName();

            // 角色名集合（从 Claims 直接提取）
            var roleClaims = context.User?.Claims?.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).ToList() ?? new List<System.Security.Claims.Claim>();
            var roles = roleClaims.Select(c => c.Value).Distinct().ToList();

            // 为当前请求作用域内的所有 DbContext 实例注入用户上下文
            // 这里我们通过在 HttpContext.Items 中存储用户上下文，供后续使用
            context.Items["CurrentUserId"] = userId;
            context.Items["IsSuperAdmin"] = isSuperAdmin;
            context.Items["CurrentUserName"] = userName;
            context.Items["CurrentRoles"] = roles;
            context.Items["CurrentRoleClaims"] = roleClaims.Select(c => $"{c.Type}:{c.Value}").ToList();

            // 扩展：加载组织信息和数据范围
            if (userId > 0)
            {
                // 使用 Scoped DbContext 查询用户信息
                var db = dbContext;
                var originalBypass = db.BypassQueryFilters;

                try
                {
                    // 必须绕过过滤器，确保能查到用户和组织信息
                    db.BypassQueryFilters = true;

                    var user = await db.Set<ApplicationUser>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
                    if (user != null)
                    {
                        context.Items["CurrentOrgId"] = user.OrgId;
                        context.Items["ScopeMode"] = user.DataScope;

                        var allowedOrgIds = new List<long>();

                        // 根据数据范围模式计算允许访问的组织ID
                        if (user.OrgId.HasValue)
                        {
                            if (user.DataScope == DataScopeMode.OrgOnly)
                            {
                                allowedOrgIds.Add(user.OrgId.Value);
                            }
                            else if (user.DataScope == DataScopeMode.OrgAndChild)
                            {
                                // 查询当前组织及其子组织
                                var org = await db.Set<OrgUnit>().AsNoTracking().FirstOrDefaultAsync(o => o.Id == user.OrgId.Value);
                                if (org != null && !string.IsNullOrEmpty(org.Path))
                                {
                                    var childIds = await db.Set<OrgUnit>().AsNoTracking()
                                        .Where(o => o.Path.StartsWith(org.Path))
                                        .Select(o => o.Id)
                                        .ToListAsync();
                                    allowedOrgIds.AddRange(childIds);
                                }
                                else
                                {
                                    allowedOrgIds.Add(user.OrgId.Value);
                                }
                            }
                            else if (user.DataScope == DataScopeMode.Custom)
                            {
                                // 第 2 批打通：从 UserOrg 加载自定义权限（覆盖自定义数据范围）
                                var customIds = await db.Set<UserOrg>().AsNoTracking()
                                    .Where(uo => uo.UserId == userId)
                                    .Select(uo => uo.OrgId)
                                    .ToListAsync();
                                allowedOrgIds.AddRange(customIds);

                                // 主组织一并包含（避免自定义模式下主归属被排除）
                                allowedOrgIds.Add(user.OrgId.Value);
                            }
                            else // Self or None
                            {
                                // Self: 只能看自己的数据，组织ID列表为空 (或者不使用 AllowedOrgs 过滤)
                                // 这里可以根据具体实现决定是否要放 OrgId
                            }
                        }

                        context.Items["AllowedOrgIds"] = allowedOrgIds;

                        // 赋值给 AppDbContext（全局查询过滤器依赖这些属性做行级过滤）
                        // 注意：CurrentUserId / IsSuperAdmin / CurrentUserName 必须同批注入——
                        // 漏掉 CurrentUserId 会让 Self 过滤（e.CreateId == CurrentUserId）
                        // 恒与默认值 0 比较，导致"仅本人"数据权限失效（历史缺陷，见集成测试 TC-2）。
                        dbContext.CurrentUserId = userId;
                        dbContext.IsSuperAdmin = isSuperAdmin;
                        dbContext.CurrentUserName = userName;
                        dbContext.CurrentOrgId = user.OrgId;
                        dbContext.ScopeMode = user.DataScope;
                        dbContext.AllowedOrgIds = allowedOrgIds;

                        // 调试日志：记录数据权限上下文
                        if (logger.IsEnabled(LogLevel.Debug))
                        {
                            logger.LogDebug("DataScope Context: User={UserId}, IsSuper={IsSuper}, Mode={Mode}, AllowedOrgs={Orgs}",
                                userId,
                                isSuperAdmin,
                                user.DataScope,
                                string.Join(",", allowedOrgIds));
                        }
                    }
                }
                finally
                {
                    // 恢复过滤器状态
                    db.BypassQueryFilters = originalBypass;
                }
            }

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



