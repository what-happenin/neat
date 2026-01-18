using Common.Enums;
using Model.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace API.Handler
{
    /// <summary>
    /// 权限授权处理程序
    /// </summary>
    public class PermissionAuthorizationHandler(ILogger<PermissionAuthorizationHandler> logger) : AuthorizationHandler<OperationAuthorizationRequirement>
    {
        private readonly ILogger<PermissionAuthorizationHandler> _logger = logger;

        /// <summary>
        /// 处理授权需求
        /// </summary>
        /// <param name="context">授权上下文</param>
        /// <param name="requirement">授权需求</param>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, OperationAuthorizationRequirement requirement)
        {
            var user = context.User;
            var userName = user?.Identity?.Name ?? "Anonymous";
            var requiredPermission = requirement.Name;

            // 1. 检查用户是否已认证
            if (user?.Identity?.IsAuthenticated != true)
            {
                _logger.LogWarning("[Permission] User {User} is not authenticated. Required: {Permission}", userName, requiredPermission);
                return Task.CompletedTask;
            }

            // 2. 超级管理员绕过检查
            if (user.IsInRole("SuperAdmin"))
            {
                _logger.LogInformation("[Permission] User {User} is SuperAdmin. Granted: {Permission}", userName, requiredPermission);
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // 3. 检查 Claims 中的权限
            // 记录用户拥有的所有权限Claims以便调试
            var userPermissions = user.Claims
                .Where(c => c.Type == "permission" || c.Type == "Permission") // 假设ClaimType是permission，如果不确定可以打印所有
                .Select(c => c.Value)
                .ToList();

            // 为了更彻底的调试，如果上面没找到，尝试匹配所有Claims
            if (!userPermissions.Any()) 
            {
                 // 有可能 ClaimType 不是 "permission"，而是默认的 Role 或其他
                 // 这里简单记录所有非标准 Claims
                 userPermissions = user.Claims.Select(c => $"{c.Type}:{c.Value}").ToList();
            }

            if (user.Claims.Any(x => x.Value.Equals(requiredPermission, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.LogInformation("[Permission] User {User} has permission {Permission}. Access Granted.", userName, requiredPermission);
                context.Succeed(requirement);
            }
            else
            {
                _logger.LogWarning("[Permission] User {User} DENIED access to {Permission}. User has: {UserPermissions}", 
                    userName, requiredPermission, string.Join(", ", userPermissions));
            }

            return Task.CompletedTask;
        }
    }
}
