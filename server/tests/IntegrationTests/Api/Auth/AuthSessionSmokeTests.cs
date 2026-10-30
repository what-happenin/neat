using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using DataAccess.Database;
using Domain.Entities.Identity;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-会话与审计冒烟用例：在线设备列表、单设备踢出、管理员踢人下线、登录审计落库与后台分页。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AuthSessionSmokeTests : NeatApiTestBase
    {
        /// <summary>
        /// 仅要求"已认证"的探针端点（用于判定令牌有效/失效）。
        /// </summary>
        private const string AuthProbeEndpoint = "/api/admin/identity/account/profile";

        private const string SessionsPath = "/api/admin/identity/account/sessions";
        private const string RecentLoginLogsPath = "/api/admin/identity/account/login-logs";
        private const string AdminLoginLogsPath = "/api/admin/system/login-logs";

        public AuthSessionSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetSessions_ShouldMarkCurrentSession()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync(SessionsPath);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var sessions = await response.ReadAsJsonAsync();
            sessions.ValueKind.Should().Be(JsonValueKind.Array);
            sessions.EnumerateArray().Any(static x => x.GetBoolOrDefault("isCurrent"))
                .Should().BeTrue("应标记出当前请求所用的会话");
        }

        [Fact]
        public async Task RevokeSession_ShouldInvalidateThatTokenImmediately()
        {
            var token = await Auth.LoginAsSuperAdminAsync();
            var sessions = await (await Client.GetAsync(SessionsPath)).ReadAsJsonAsync();
            var current = sessions.EnumerateArray().First(static x => x.GetBoolOrDefault("isCurrent"));
            var sessionId = current.GetStringOrNull("sessionId");
            sessionId.Should().NotBeNullOrWhiteSpace();

            (await Client.DeleteAsync($"{SessionsPath}/{sessionId}"))
                .StatusCode.Should().Be(HttpStatusCode.NoContent);

            // 被踢设备的 access token 必须立即失效（会话级吊销），而不是等过期
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var probe = await Client.GetAsync(AuthProbeEndpoint);
            probe.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            probe.Headers.TryGetValues("token-revoked", out var values).Should().BeTrue();
            values!.First().Should().Be("true");
        }

        [Fact]
        public async Task Kickout_ByAdmin_ShouldInvalidateTargetUserToken()
        {
            var targetUserId = await QueryUserIdAsync(TestAuth.OperatorUser);
            var targetToken = await Auth.LoginAsAsync(TestAuth.OperatorUser);

            await Auth.LoginAsSuperAdminAsync();
            (await Client.PostAsync($"/api/admin/identity/IdentityUsers/{targetUserId}/kickout", null))
                .StatusCode.Should().Be(HttpStatusCode.NoContent);

            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", targetToken);
            (await Client.GetAsync(AuthProbeEndpoint)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetRecentLoginLogs_ShouldContainSuccessfulLoginRecord()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{RecentLoginLogsPath}?limit=5");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var logs = await response.ReadAsJsonAsync();
            logs.ValueKind.Should().Be(JsonValueKind.Array);
            logs.GetArrayLength().Should().BeGreaterThan(0, "登录成功应写入审计日志");
            logs.EnumerateArray().Any(static x => x.GetBoolOrDefault("isSuccess")).Should().BeTrue();
            // 登录标识应落库（TestServer 无来源 IP，故不在此断言 ip）
            logs.EnumerateArray().First().GetStringOrNull("userName").Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task AdminLoginLogs_ShouldReturnPaginatedResult()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{AdminLoginLogsPath}?pageSize=5&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPagination().Should().NotBeNullOrWhiteSpace("后台分页必须回写 x-pagination 头");
            response.GetPaginationTotalCount().Should().BeGreaterThan(0);
        }

        /// <summary>
        /// 按登录名查询用户 Id（走真实 DbContext，与 HTTP 链路共用同一测试事务）。
        /// </summary>
        private async Task<int> QueryUserIdAsync(string userName)
        {
            var userId = 0;
            await WithScope(async sp =>
            {
                userId = await sp.GetRequiredService<AppDbContext>()
                    .Set<ApplicationUser>()
                    .Where(x => x.UserName == userName)
                    .Select(x => x.Id)
                    .FirstAsync();
            });

            return userId;
        }
    }
}
