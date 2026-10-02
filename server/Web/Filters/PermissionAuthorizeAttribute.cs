using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Core.Enums;
using Core.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Core.Models;

namespace Web.Filters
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

            // 4. 解析动态权限模板中的占位符（通用支持 {channelId}、{id} 等任意参数名）
            //    取值顺序：路由参数 → 查询参数；任一占位符无法解析即拒绝，
            //    避免"模板未被替换"导致的越权放行（例如把模板串当成权限码去比对）。
            string effectivePermission = Permission;
            foreach (var placeholder in ExtractPlaceholders(Permission))
            {
                if (!TryResolvePlaceholder(context, placeholder, out var placeholderValue))
                {
                    HandlerAuthenticationFailed(context, $"无法确定当前操作的上下文参数({placeholder})", ErrorCode.NoPermission);
                    return;
                }

                effectivePermission = effectivePermission.Replace($"{{{placeholder}}}", placeholderValue);
            }

            // 5. 检查权限
            // 这里复用 IAuthorizationService，它会调用 PermissionAuthorizationHandler
            // 之前的 Handler 逻辑是根据 Requirement.Name 进行判断。
            // 我们需要确认 PermissionAuthorizationHandler 的逻辑。
            // 假设 Handler 会检查 Claims 中是否有匹配的权限。
            AuthorizationResult authorizationResult = await authorizationService.AuthorizeAsync(claimsPrincipal, null, new Microsoft.AspNetCore.Authorization.Infrastructure.OperationAuthorizationRequirement() { Name = effectivePermission });

            if (!authorizationResult.Succeeded)
            {
                HandlerAuthenticationFailed(context, "您没有权限执行此操作", ErrorCode.NoPermission);
            }
        }

        /// <summary>
        /// 提取权限模板中的占位符名（形如 <c>{channelId}</c> 中的 <c>channelId</c>）。
        /// </summary>
        private static IEnumerable<string> ExtractPlaceholders(string permission)
        {
            foreach (Match match in Regex.Matches(permission, @"\{([a-zA-Z0-9_]+)\}"))
            {
                yield return match.Groups[1].Value;
            }
        }

        /// <summary>
        /// 按「路由参数 → 查询参数」的顺序解析占位符取值。
        /// </summary>
        private static bool TryResolvePlaceholder(AuthorizationFilterContext context, string name, out string value)
        {
            if (context.RouteData.Values.TryGetValue(name, out var routeValue)
                && !string.IsNullOrWhiteSpace(routeValue?.ToString()))
            {
                value = routeValue!.ToString()!;
                return true;
            }

            if (context.HttpContext.Request.Query.TryGetValue(name, out var queryValue)
                && !string.IsNullOrWhiteSpace(queryValue.ToString()))
            {
                value = queryValue.ToString();
                return true;
            }

            value = string.Empty;
            return false;
        }

        private void HandlerAuthenticationFailed(AuthorizationFilterContext context, string errorMsg, ErrorCode errorCode)
        {
            // 修正：根据 ErrorCode 动态设置 HTTP 状态码
            // 已经在 ErrorCode.cs 中修正了 TokenExpired=401, NoPermission=403
            // 所以这里可以直接转换，但为了保险起见，显式处理映射关系
            
            if (errorCode == ErrorCode.AuthFailed || errorCode == ErrorCode.TokenExpired)
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            }
            else if (errorCode == ErrorCode.NoPermission)
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            }
            else
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden; // 默认禁止访问
            }
            
            // 返回标准 ProblemDetails 或统一 ResponseMessage
            context.Result = new JsonResult(new ResponseMessage(errorCode, errorMsg, context.HttpContext));
        }
    }
}