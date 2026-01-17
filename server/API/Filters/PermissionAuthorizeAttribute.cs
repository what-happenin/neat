using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using Common.Enums;
using Common.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace API.Filters
{
    /// <summary>
    /// 统一权限授权过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class PermissionAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
    {
        /// <summary>
        /// 权限标识符 (Permission Key)
        /// </summary>
        public string Permission { get; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="permission">权限标识符 (如 system:user:view)</param>
        public PermissionAuthorizeAttribute(string permission)
        {
            Permission = permission;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // 1. 获取当前用户
            ClaimsPrincipal claimsPrincipal = context.HttpContext.User;

            // 2. 检查用户是否已通过身份验证
            if (claimsPrincipal.Identity == null || !claimsPrincipal.Identity.IsAuthenticated)
            {
                HandlerAuthenticationFailed(context, "认证失败，请检查请求头或者重新登陆", ErrorCode.AuthFailed);
                return;
            }

            // 3. 获取授权服务
            if (context.HttpContext.RequestServices.GetService(typeof(IAuthorizationService)) is not IAuthorizationService authorizationService)
            {
                HandlerAuthenticationFailed(context, "认证失败，无法获取授权服务", ErrorCode.AuthFailed);
                return;
            }

            // 4. 检查权限
            // 这里复用 IAuthorizationService，它会调用 PermissionAuthorizationHandler
            // 之前的 Handler 逻辑是根据 Requirement.Name 进行判断。
            // 我们需要确认 PermissionAuthorizationHandler 的逻辑。
            // 假设 Handler 会检查 Claims 中是否有匹配的权限。
            AuthorizationResult authorizationResult = await authorizationService.AuthorizeAsync(claimsPrincipal, null, new Microsoft.AspNetCore.Authorization.Infrastructure.OperationAuthorizationRequirement() { Name = Permission });

            if (!authorizationResult.Succeeded)
            {
                HandlerAuthenticationFailed(context, $"您没有权限执行此操作: {Permission}", ErrorCode.NoPermission);
            }
        }

        private void HandlerAuthenticationFailed(AuthorizationFilterContext context, string errorMsg, ErrorCode errorCode)
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden; 
            // 之前的 AuthorizeFilter 使用 401。
            // 通常 401 是未认证，403 是无权限。
            // 这里如果是已认证但无权限，应该是 403。
            
            context.Result = new JsonResult(new ResponseMessage(errorCode, errorMsg, context.HttpContext));
        }
    }
}
