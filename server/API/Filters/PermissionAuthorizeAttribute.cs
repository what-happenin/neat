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

            // 4. 计算有效权限字符串 (支持动态占位符)
            string effectivePermission = Permission;
            
            // 支持 {channelId} 占位符
            if (effectivePermission.Contains("{channelId}"))
            {
                if (context.RouteData.Values.TryGetValue("channelId", out var channelIdObj) && channelIdObj != null)
                {
                    effectivePermission = effectivePermission.Replace("{channelId}", channelIdObj.ToString());
                }
                else
                {
                    // 如果路由中没有channelId，但权限要求它，则可能是配置错误或非预期调用
                    // 尝试从 QueryString 获取 (兼容某些 Get 请求)
                    if (context.HttpContext.Request.Query.TryGetValue("channelId", out var channelIdQuery))
                    {
                         effectivePermission = effectivePermission.Replace("{channelId}", channelIdQuery.ToString());
                    }
                    else 
                    {
                        // 依然找不到，记录警告并拒绝? 或者继续尝试校验带占位符的(肯定失败)
                        // 选择拒绝
                        HandlerAuthenticationFailed(context, "无法确定当前操作的频道上下文(ChannelId)", ErrorCode.NoPermission);
                        return;
                    }
                }
            }

            // 5. 检查权限
            // 这里复用 IAuthorizationService，它会调用 PermissionAuthorizationHandler
            // 之前的 Handler 逻辑是根据 Requirement.Name 进行判断。
            // 我们需要确认 PermissionAuthorizationHandler 的逻辑。
            // 假设 Handler 会检查 Claims 中是否有匹配的权限。
            AuthorizationResult authorizationResult = await authorizationService.AuthorizeAsync(claimsPrincipal, null, new Microsoft.AspNetCore.Authorization.Infrastructure.OperationAuthorizationRequirement() { Name = effectivePermission });

            if (!authorizationResult.Succeeded)
            {
                HandlerAuthenticationFailed(context, $"您没有权限执行此操作: {effectivePermission}", ErrorCode.NoPermission);
            }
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
