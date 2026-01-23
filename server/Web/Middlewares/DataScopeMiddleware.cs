using DataAccess.Database;
using Contracts;
using Microsoft.EntityFrameworkCore;
using Core.Enums;
using Domain.Entities.System;

namespace Web.Middlewares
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
        /// <param name="dbContext">数据库上下文（从 DI 容器注入）</param>
        /// <param name="logger">日志服务</param>
        public async Task InvokeAsync(HttpContext context, IUserService userService, AppDbContext dbContext, ILogger<DataScopeMiddleware> logger)
        {
            // 获取当前用户信息
            var userId = userService.GetUserId();
            var isSuperAdmin = await userService.IsSuperAdminAsync();
            var userName = userService.GetUserName();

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
                                var org = await db.Set<SysOrg>().AsNoTracking().FirstOrDefaultAsync(o => o.Id == user.OrgId.Value);
                                if (org != null && !string.IsNullOrEmpty(org.Path))
                                {
                                    var childIds = await db.Set<SysOrg>().AsNoTracking()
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
                                // V3: 从 SysUserOrg 加载自定义权限
                                // var customIds = await db.Set<SysUserOrg>().AsNoTracking().Where(uo => uo.UserId == userId).Select(uo => uo.OrgId).ToListAsync();
                                // allowedOrgIds.AddRange(customIds);
                                
                                // 暂时包含主组织
                                allowedOrgIds.Add(user.OrgId.Value);
                            }
                            else // Self or None
                            {
                                // Self: 只能看自己的数据，组织ID列表为空 (或者不使用 AllowedOrgs 过滤)
                                // 这里可以根据具体实现决定是否要放 OrgId
                            }
                        }

                        context.Items["AllowedOrgIds"] = allowedOrgIds;

                        // 赋值给 AppDbContext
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

