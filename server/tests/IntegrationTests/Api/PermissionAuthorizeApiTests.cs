using System.Net;
using System.Net.Http.Json;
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
        /// <summary>SysUserSeeder 播种的「教师」角色 Id（IsSystem=0，可自由授权）。</summary>
        private const int TeacherRoleId = 4;

        public PermissionAuthorizeApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task DynamicChannelPermission_ShouldResolvePlaceholder_AndIsolateChannels()
        {
            // 0) 清空教师权限，保证起点确定
            await Auth.LoginAsSuperAdminAsync();
            await SaveRoleAuthorizeAsync(TeacherRoleId, []);

            // 1) 无权限：模板 article:channel_{channelId}:view 解析后仍无匹配 Claim → 403
            await Auth.LoginAsAsync(TestAuth.TeacherUser);
            (await Client.GetAsync(ArticleListEndpoint(1))).StatusCode.Should().Be(HttpStatusCode.Forbidden);

            // 2) 只授予「1 号频道」的读取权限
            await Auth.LoginAsSuperAdminAsync();
            await SaveRoleAuthorizeAsync(TeacherRoleId, new[] { "article:channel_1:view" });

            // 权限点以新的「小写+冒号」格式落库（旧格式会被授权逻辑的正则过滤丢弃）
            var authorize = await (await Client.GetAsync($"/admin/manager/role/{TeacherRoleId}/authorize")).ReadAsJsonAsync();
            authorize.GetProperty("menuIds").EnumerateArray().Select(static x => x.GetString())
                .Should().Contain("article:channel_1:view");

            // 3) 重新登录后：1 号频道可访问，2 号频道仍被拒绝
            //    → 证明 {channelId} 占位符被按请求上下文正确替换，而非按模板原样比对
            await Auth.LoginAsAsync(TestAuth.TeacherUser);
            (await Client.GetAsync(ArticleListEndpoint(1))).StatusCode.Should().Be(HttpStatusCode.OK);
            (await Client.GetAsync(ArticleListEndpoint(2))).StatusCode.Should().Be(HttpStatusCode.Forbidden);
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

        private static string ArticleListEndpoint(int channelId)
        {
            return $"/admin/article/{channelId}?pageIndex=1&pageSize=5";
        }

        /// <summary>把角色授权信息写成指定的权限点集合。</summary>
        private async Task SaveRoleAuthorizeAsync(int roleId, IReadOnlyCollection<string> menuIds)
        {
            var response = await Client.PutAsJsonAsync($"/admin/manager/role/{roleId}/authorize", new
            {
                roleId,
                dataScope = 4, // DataScopeMode.Self
                menuIds
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync());
        }

        /// <summary>
        /// 直接驱动授权过滤器：构造带路由参数的 AuthorizationFilterContext，
        /// 用于验证占位符解析逻辑本身（不依赖具体业务接口）。
        /// </summary>
        private async Task<AuthorizeOutcome> AuthorizeAsync(string permissionTemplate, string claimValue, string? routeValue)
        {
            // 过滤器通过 HttpContext.RequestServices 解析 IAuthorizationService / 权限处理器
            var httpContext = new DefaultHttpContext { RequestServices = Factory.Services };
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim("permission", claimValue) }, "TestScheme"));

            var routeData = new RouteData();
            if (routeValue != null)
            {
                routeData.Values["resourceId"] = routeValue;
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
