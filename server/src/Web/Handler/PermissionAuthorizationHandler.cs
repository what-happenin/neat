using Contracts.Modules.Auth;
using Core.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Web.Handler
{
    /// <summary>
    /// 权限授权处理程序
    /// </summary>
    /// <remarks>
    /// 权限来源改为"缓存优先"：JWT 只承载身份与角色（令牌瘦身），
    /// 权限码由 <see cref="IPermissionService"/> 按用户读取（未命中回源角色 Claims）。
    /// 角色/权限变更后清缓存即可即时生效，无需等旧令牌过期。
    /// </remarks>
    public class PermissionAuthorizationHandler(
        ILogger<PermissionAuthorizationHandler> logger,
        IHttpContextAccessor httpContextAccessor) : AuthorizationHandler<OperationAuthorizationRequirement>
    {
        private readonly ILogger<PermissionAuthorizationHandler> _logger = logger;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        /// <summary>
        /// 处理授权需求
        /// </summary>
        /// <param name="context">授权上下文</param>
        /// <param name="requirement">授权需求</param>
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, OperationAuthorizationRequirement requirement)
        {
            var user = context.User;
            var userName = user?.Identity?.Name ?? "Anonymous";
            var requiredPermission = requirement.Name;

            // 1. 检查用户是否已认证
            if (user?.Identity?.IsAuthenticated != true)
            {
                _logger.LogWarning("[Permission] User {User} is not authenticated. Required: {Permission}", userName, requiredPermission);
                return;
            }

            // 2. 超级管理员绕过检查
            if (user.IsInRole(RoleNames.SuperAdmin))
            {
                _logger.LogInformation("[Permission] User {User} is SuperAdmin. Granted: {Permission}", userName, requiredPermission);
                context.Succeed(requirement);
                return;
            }

            // 3. 解析用户标识并取权限缓存服务（从当前请求作用域解析，保证拿到 Scoped 的 DbContext）
            var permissionService = _httpContextAccessor.HttpContext?.RequestServices.GetService<IPermissionService>();
            var userIdRaw = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (permissionService == null || !int.TryParse(userIdRaw, out var userId) || userId <= 0)
            {
                _logger.LogWarning("[Permission] 无法解析权限来源，拒绝 {User} 访问 {Permission}", userName, requiredPermission);
                return;
            }

            // 4. 命中权限码即放行（权限码可能带 {channelId} 等占位符，比对时忽略大小写）
            var permissions = await permissionService.GetPermissionsAsync(userId);
            if (permissions.Any(x => string.Equals(x, requiredPermission, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.LogInformation("[Permission] User {User} has permission {Permission}. Access Granted.", userName, requiredPermission);
                context.Succeed(requirement);
            }
            else
            {
                _logger.LogWarning("[Permission] User {User} DENIED access to {Permission}. User has: {UserPermissions}",
                    userName, requiredPermission, string.Join(", ", permissions));
            }
        }
    }
}
