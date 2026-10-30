using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using Core.Constants;
using Core.Enums;
using Core.Infrastructure.Cache;
using DataAccess.Database;
using Domain.Dtos.Identity;
using Domain.Entities.Identity;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Web.Filters;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-授权冒烟用例：动态权限模板占位符替换与频道隔离、缓存未命中拒绝，
    /// 以及「角色授权变更对同一令牌即时生效」（权限走缓存、不随令牌过期）。
    /// <para>
    /// 权限来源为「权限缓存」（令牌瘦身，权限不再随 JWT 下发），因此断言前必须先把权限写入缓存
    /// 或经角色授权回源，不能再靠给 Principal 塞 Claim 模拟。
    /// </para>
    /// </summary>
    [Trait("Category", "Smoke")]
    public class PermissionAuthorizeSmokeTests : NeatApiTestBase
    {
        /// <summary>
        /// 非超管角色：避免命中 <c>IsInRole("SuperAdmin")</c> 直通分支。
        /// </summary>
        private const string NonPrivilegedRole = "Auditor";

        /// <summary>
        /// 用户列表查询路由（要求 system:user:view 权限）。
        /// </summary>
        private const string IdentityUsersPath = "/api/admin/identity/IdentityUsers?pageSize=2&pageIndex=1";

        public PermissionAuthorizeSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task DynamicChannelPermission_ShouldResolvePlaceholder_AndIsolateChannels()
        {
            // Article 域已删除，无法再经真实 HTTP 端点验证频道隔离；
            // 直接驱动授权过滤器，保留核心断言：占位符按请求路由值解析，且不同频道相互隔离。
            const string template = "article:channel_{channelId}:view";
            const string granted = "article:channel_1:view";

            var channel1 = await AuthorizeAsync(template, granted, "1", "channelId");
            channel1.Result.Should().BeNull("占位符解析为 1 且权限缓存命中时应放行");
            channel1.StatusCode.Should().Be(StatusCodes.Status200OK);

            var channel2 = await AuthorizeAsync(template, granted, "2", "channelId");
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
                outcome.Result.Should().BeNull("占位符解析成功且权限缓存命中时应放行");
                outcome.StatusCode.Should().Be(StatusCodes.Status200OK);
            }
            else
            {
                outcome.Result.Should().BeOfType<JsonResult>();
                outcome.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
            }
        }

        [Fact]
        public async Task Permission_NotInCache_ShouldBeForbidden()
        {
            var outcome = await AuthorizeAsync("system:user:view", "system:role:view", null);

            outcome.Result.Should().BeOfType<JsonResult>("用户未持有该权限码时应拒绝");
            outcome.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        }

        [Fact]
        public async Task RolePermissionChange_ShouldTakeEffectOnSameToken()
        {
            var roleId = await QueryRoleIdAsync(TestAuth.AuditorUser);

            await Auth.LoginAsSuperAdminAsync();
            var original = await GetRoleAuthorizeAsync(roleId);

            try
            {
                await SaveRoleAuthorizeAsync(roleId, original.DataScope, new List<string> { Permissions.Identity.User.View });

                var token = await Auth.LoginAsAsync(TestAuth.AuditorUser);
                Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                (await Client.GetAsync(IdentityUsersPath)).StatusCode.Should().Be(HttpStatusCode.OK, "授权后应放行");

                // 撤权：权限走缓存，同一令牌立即失效，无需等令牌过期或重新登录
                await Auth.LoginAsSuperAdminAsync();
                await SaveRoleAuthorizeAsync(roleId, original.DataScope, new List<string>());

                Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                (await Client.GetAsync(IdentityUsersPath)).StatusCode.Should().Be(HttpStatusCode.Forbidden, "撤权后同一令牌应立即拒绝");
            }
            finally
            {
                // 角色授权同样带服务端缓存，DB 回滚不会回滚缓存，必须显式恢复原授权
                await Auth.LoginAsSuperAdminAsync();
                await SaveRoleAuthorizeAsync(roleId, original.DataScope, original.MenuIds);
            }
        }

        /// <summary>
        /// 直接驱动授权过滤器：构造带路由参数的 <see cref="AuthorizationFilterContext"/>，
        /// 用于验证占位符解析逻辑本身（不依赖具体业务接口）。
        /// </summary>
        private async Task<AuthorizeOutcome> AuthorizeAsync(
            string permissionTemplate, string grantedPermission, string? routeValue, string routeKey = "resourceId")
        {
            using var scope = Factory.Services.CreateScope();
            var sp = scope.ServiceProvider;

            // 造一个非超管用户，并把权限码预置进权限缓存（等价于"该用户所属角色已获授权"）。
            // 前缀保持 2 字符：数据工厂会把登录名同时写进 RealName，而该列上限 30。
            var user = await TestDataFactory.SeedManagerAsync(
                sp, userName: "pp", superAdmin: false, roleName: NonPrivilegedRole, dataScope: DataScopeMode.All);

            var cache = sp.GetRequiredService<ICacheService>();
            await cache.SetAsync(
                AuthCacheKeys.Permissions(user.Id), new List<string> { grantedPermission }, TimeSpan.FromMinutes(5));

            var httpContext = new DefaultHttpContext { RequestServices = sp };
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, NonPrivilegedRole)
            }, "TestScheme"));

            // 授权处理器经 IHttpContextAccessor 取当前请求作用域；直接驱动过滤器时必须显式挂上环境上下文
            var accessor = sp.GetRequiredService<IHttpContextAccessor>();
            accessor.HttpContext = httpContext;

            try
            {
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
            finally
            {
                accessor.HttpContext = null;
            }
        }

        private async Task<RoleAuthorizeDto> GetRoleAuthorizeAsync(int roleId)
        {
            var response = await Client.GetAsync($"/api/admin/identity/roles/{roleId}/authorize");
            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.Content.ReadFromJsonAsync<RoleAuthorizeDto>() ?? new RoleAuthorizeDto { RoleId = roleId };
        }

        private Task<HttpResponseMessage> SaveRoleAuthorizeAsync(int roleId, DataScopeMode dataScope, List<string> menuIds)
            => Client.PutAsJsonAsync($"/api/admin/identity/roles/{roleId}/authorize", new RoleAuthorizeDto
            {
                RoleId = roleId,
                DataScope = dataScope,
                MenuIds = menuIds
            });

        /// <summary>
        /// 查询基线账号所绑定的角色 Id。
        /// </summary>
        private async Task<int> QueryRoleIdAsync(string userName)
        {
            var roleId = 0;
            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                var userId = await db.Set<ApplicationUser>()
                    .Where(x => x.UserName == userName)
                    .Select(x => x.Id)
                    .FirstAsync();

                roleId = await db.Set<ApplicationUserRole>()
                    .Where(x => x.UserId == userId)
                    .Select(x => x.RoleId)
                    .FirstAsync();
            });

            return roleId;
        }

        private sealed record AuthorizeOutcome(IActionResult? Result, int StatusCode);
    }
}
