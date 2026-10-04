using System.Net;
using System.Security.Claims;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Web.Filters;

namespace IntegrationTests.Api
{
    /// <summary>
    /// 权限双轨收口验收用例：
    /// 1) 动态权限模板的占位符替换必须真的生效，且按频道严格隔离；
    /// 2) 占位符解析对任意参数名（不限于 <c>channelId</c>）通用，解析不到时必须拒绝。
    /// </summary>
    public class PermissionAuthorizeApiTests : NeatApiTestBase
    {
        public PermissionAuthorizeApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task DynamicChannelPermission_ShouldResolvePlaceholder_AndIsolateChannels()
        {
            // Article 域已删除，无法再经真实 HTTP 端点验证频道隔离；
            // 改为直接驱动授权过滤器，保留原用例核心断言：占位符按请求路由值解析，且不同频道相互隔离。
            const string template = "article:channel_{channelId}:view";
            const string grantedClaim = "article:channel_1:view";

            // 1) 已授予「1 号频道」权限：请求 1 号频道放行
            var channel1 = await AuthorizeAsync(template, grantedClaim, "1", "channelId");
            channel1.Result.Should().BeNull("占位符解析为 1 且 Claim 匹配时应放行");
            channel1.StatusCode.Should().Be(StatusCodes.Status200OK);

            // 2) 同一 Claim 请求 2 号频道被拒绝 → 证明按频道严格隔离
            var channel2 = await AuthorizeAsync(template, grantedClaim, "2", "channelId");
            channel2.Result.Should().BeOfType<JsonResult>();
            channel2.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        }

        [Theory]
        [InlineData("system:user:{resourceId}:view", "7", HttpStatusCode.OK)]
        [InlineData("system:user:{resourceId}:view", null, HttpStatusCode.Forbidden)]
        public async Task Placeholder_ShouldBeGeneric_AndRejectWhenUnresolvable(
            string template, string? routeValue, HttpStatusCode expected)
        {
            var outcome = await AuthorizeAsync(template, "system:user:7:view", routeValue);

            if (expected == HttpStatusCode.OK)
            {
                outcome.Result.Should().BeNull("占位符解析成功且 Claim 匹配时应放行");
                outcome.StatusCode.Should().Be(StatusCodes.Status200OK);
            }
            else
            {
                // 解析不到占位符时拒绝，且严格返回 403
                outcome.Result.Should().BeOfType<JsonResult>();
                outcome.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
            }
        }

        /// <summary>
        /// 直接驱动授权过滤器：构造带路由参数的 AuthorizationFilterContext，
        /// 用于验证占位符解析逻辑本身（不依赖具体业务接口）。
        /// </summary>
        private async Task<AuthorizeOutcome> AuthorizeAsync(
            string permissionTemplate, string claimValue, string? routeValue, string routeKey = "resourceId")
        {
            // 过滤器通过 HttpContext.RequestServices 解析 IAuthorizationService / 权限处理器
            var httpContext = new DefaultHttpContext { RequestServices = Factory.Services };
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim("permission", claimValue) }, "TestScheme"));

            var routeData = new RouteData();
            if (routeValue != null)
            {
                routeData.Values[routeKey] = routeValue;
            }

            var actionContext = new ActionContext(httpContext, routeData, new ActionDescriptor());
            var filterContext = new AuthorizationFilterContext(actionContext, new List<IFilterMetadata>());

            var attribute = new PermissionAuthorizeAttribute(permissionTemplate);
            await attribute.OnAuthorizationAsync(filterContext);

            // 过滤器拒绝时通过 Response.StatusCode + Result 双写返回
            return new AuthorizeOutcome(filterContext.Result, httpContext.Response.StatusCode);
        }

        private sealed record AuthorizeOutcome(IActionResult? Result, int StatusCode);
    }
}



