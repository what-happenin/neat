using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DataAccess.Database;
using Domain.Entities.Identity;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Api.Identity
{
    /// <summary>
    /// Identity 模块-个人中心接口冒烟（TC-3）：
    /// 1. <c>GET /account/profile</c> 返回脱敏邮箱/手机号，不泄露完整明文
    /// 2. <c>PUT /account/profile</c> 不接受 userId 入参（防 IDOR，只能改自己）
    /// 3. <c>GET /account/sessions</c> 在线会话列表（含当前会话标记）
    /// 4. <c>GET /account/login-logs</c> 最近登录记录
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AccountProfileApiTests : NeatApiTestBase
    {
        private const string ProfilePath = "/api/admin/identity/account/profile";
        private const string SessionsPath = "/api/admin/identity/account/sessions";
        private const string LoginLogsPath = "/api/admin/identity/account/login-logs";

        public AccountProfileApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetProfile_ShouldMaskEmailAndPhone()
        {
            await Auth.LoginAsAsync(TestAuth.OperatorUser);

            var response = await Client.GetAsync(ProfilePath);

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var profile = await response.ReadAsJsonAsync();
            profile.GetStringOrNull("userName").Should().Be(TestAuth.OperatorUser);

            // 邮箱脱敏：中间用 *** 占位，绝不回传完整邮箱
            var email = profile.GetStringOrNull("email");
            email.Should().NotBeNullOrWhiteSpace();
            email.Should().NotContain("operator@demo.com", "完整邮箱不应回传");
            email.Should().Contain("***");

            // 手机号脱敏（基线账号有手机号时）或为 null
            var phone = profile.GetStringOrNull("phone");
            if (phone != null)
            {
                phone.Should().Contain("****", "手机号必须脱敏");
            }
        }

        [Fact]
        public async Task UpdateProfile_WithUserIdInjected_ShouldOnlyUpdateSelf()
        {
            // 登录 operator，尝试在 PUT 里注入 userId 指到超管（防 IDOR：后端必须忽略 userId 入参）
            await Auth.LoginAsAsync(TestAuth.OperatorUser);

            var attackerUserId = await QueryUserIdAsync(TestAuth.SuperAdminUser);
            var response = await Client.PutAsJsonAsync(ProfilePath, new
            {
                userId = attackerUserId, // 恶意注入：不应生效
                realName = "IDOR 防护验证",
                avatar = "https://example.com/avatar.png"
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());

            // 返回资料仍是当前登录用户（operator），而不是被注入的 superadmin
            var profile = await response.ReadAsJsonAsync();
            profile.GetStringOrNull("userName").Should().Be(TestAuth.OperatorUser);

            // 落库检查：operator 的 RealName 被更新，superadmin 的未被篡改
            string? operatorRealName = null;
            string? superAdminRealName = null;
            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                operatorRealName = (await db.Users.SingleAsync(u => u.UserName == TestAuth.OperatorUser)).RealName;
                superAdminRealName = (await db.Users.SingleAsync(u => u.UserName == TestAuth.SuperAdminUser)).RealName;
            });

            operatorRealName.Should().Be("IDOR 防护验证");
            superAdminRealName.Should().NotBe("IDOR 防护验证", "注入的 userId 不应影响到他人资料");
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
                .Should().BeTrue("应标记出当前请求所用会话");
        }

        [Fact]
        public async Task GetLoginLogs_ShouldReturnPaginatedRecords()
        {
            // 触发一次登录日志后查询（登录动作本身会写审计日志；PostLoginAsync 不设置 Bearer，
            // 查询前须重新登录以恢复鉴权上下文）
            await Auth.PostLoginAsync(TestAuth.SuperAdminUser, TestAuth.DefaultPassword);
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{LoginLogsPath}?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPagination().Should().NotBeNullOrWhiteSpace();
            var logs = await response.ReadAsJsonAsync();
            logs.ValueKind.Should().Be(JsonValueKind.Array);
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
