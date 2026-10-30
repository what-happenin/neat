using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-账号注销冒烟：注销校验（未确认/密码错误）、注销成功后令牌即时失效、原账号不可再登录。
    /// 覆盖 <c>IdentityUserController.CancelAccount</c>（TC-1 账号注销）。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AuthAccountCancelSmokeTests : NeatApiTestBase
    {
        /// <summary>
        /// 仅要求"已认证"的探针端点。
        /// </summary>
        private const string AuthProbeEndpoint = "/api/admin/identity/account/profile";

        private const string CancelPath = "/api/admin/identity/account/cancel";

        /// <summary>
        /// 满足后端强密码正则的测试密码。
        /// </summary>
        private const string TestPassword = "P0Smoke!2345";

        public AuthAccountCancelSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Cancel_WithoutConfirm_ShouldReturn400()
        {
            var token = await Auth.LoginAsSuperAdminAsync();
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await Client.PostAsJsonAsync(CancelPath, new
            {
                password = TestAuth.DefaultPassword,
                confirm = false,
                reason = "误触"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("确认注销");
        }

        [Fact]
        public async Task Cancel_WithWrongPassword_ShouldReturn400()
        {
            var token = await Auth.LoginAsSuperAdminAsync();
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await Client.PostAsJsonAsync(CancelPath, new
            {
                password = "WrongP0!2345",
                confirm = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("密码");
        }

        [Fact]
        public async Task Cancel_Successful_ShouldInvalidateTokenAndBlockReLogin()
        {
            // 用测试造的用户注销（不破坏基线账号 superadmin）。
            // 注意：SeedManagerAsync 会自动给传入的 userName 追加唯一后缀，须以返回实体的 UserName 登录。
            string userName = string.Empty;
            await WithScope(async sp =>
            {
                var user = await TestDataFactory.SeedManagerAsync(sp, userName: "p0cancel", password: TestPassword, roleName: "Operator");
                userName = user.UserName!;
            });

            // 被测账号登录拿到令牌
            var token = await Auth.LoginAsAsync(userName, TestPassword);

            // 注销（正确密码 + 确认）
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var cancel = await Client.PostAsJsonAsync(CancelPath, new
            {
                password = TestPassword,
                confirm = true,
                reason = "P0 注销用例"
            });
            cancel.StatusCode.Should().Be(HttpStatusCode.NoContent, await cancel.Content.ReadAsStringAsync());

            // 注销后：旧 access token 立即失效
            var probe = await Client.GetAsync(AuthProbeEndpoint);
            probe.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            probe.Headers.TryGetValues("token-revoked", out var values).Should().BeTrue();
            values!.First().Should().Be("true");

            // 注销后：原账号无法再登录（已逻辑删除，全局查询过滤器屏蔽）
            var login = await Auth.PostLoginAsync(userName, TestPassword);
            login.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await login.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("不存在或已删除");
        }
    }
}
