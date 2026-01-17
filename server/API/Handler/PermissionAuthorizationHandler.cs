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
    public class PermissionAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement>
    {
        /// <summary>
        /// 处理授权需求
        /// </summary>
        /// <param name="context">授权上下文</param>
        /// <param name="requirement">授权需求</param>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, OperationAuthorizationRequirement requirement)
        {
            // 1. 检查用户是否已认证
            if (context.User?.Identity?.IsAuthenticated != true)
            {
                return Task.CompletedTask;
            }

            // 2. 超级管理员绕过检查
            // 检查用户是否拥有 "SuperAdmin" 角色声明
            // 注意：确保 JwtTokenService 为 "SuperAdmin" 添加了 ClaimTypes.Role
            if (context.User.IsInRole("SuperAdmin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // 3. 检查 Claims 中的权限
            // JwtTokenService 现在会将权限 Claims 添加到 Token 中。
            // 我们检查是否有任何 Claim 的值与需求名称匹配。
            // 注意：这里假设权限 Claims 的 Value 存储的是权限字符串。
            if (context.User.Claims.Any(x => x.Value.Equals(requirement.Name, StringComparison.OrdinalIgnoreCase)))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
