using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Domain.Dtos.Login;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-密码与凭证失效冒烟用例：自助改密、旧密码校验、改密后旧 access token 立即失效。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AuthPasswordSmokeTests : NeatApiTestBase
    {
        /// <summary>
        /// 仅要求"已认证"的探针端点（用于判定令牌有效/失效）。
        /// </summary>
        private const string AuthProbeEndpoint = "/api/admin/identity/account/profile";

        private const string PasswordPath = "/api/admin/identity/account/password";

        /// <summary>
        /// 满足后端强密码正则的新密码。
        /// </summary>
        private const string NewPassword = "NewP0Smoke!2345";

        public AuthPasswordSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task UpdatePassword_ShouldInvalidateOldAccessToken()
        {
            var oldToken = await Auth.LoginAsAsync(TestAuth.OperatorUser);

            var change = await Client.PutAsJsonAsync(PasswordPath, new PasswordDto
            {
                Password = TestAuth.DefaultPassword,
                NewPassword = NewPassword,
                ConfirmPassword = NewPassword
            });
            change.StatusCode.Should().Be(HttpStatusCode.NoContent, await change.Content.ReadAsStringAsync());

            // 改密属敏感动作：旧 access token 必须立即失效（踢出时间戳），而不是等自然过期
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", oldToken);
            var probe = await Client.GetAsync(AuthProbeEndpoint);
            probe.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            probe.Headers.TryGetValues("token-revoked", out var values).Should().BeTrue();
            values!.First().Should().Be("true");
        }

        [Fact]
        public async Task UpdatePassword_WithWrongOldPassword_ShouldReturn400()
        {
            await Auth.LoginAsAsync(TestAuth.OperatorUser);

            var change = await Client.PutAsJsonAsync(PasswordPath, new PasswordDto
            {
                Password = "WrongP0!2345",
                NewPassword = NewPassword,
                ConfirmPassword = NewPassword
            });

            change.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await change.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("旧密码");
        }

        [Fact]
        public async Task UpdatePassword_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            var change = await Client.PutAsJsonAsync(PasswordPath, new PasswordDto
            {
                Password = TestAuth.DefaultPassword,
                NewPassword = NewPassword,
                ConfirmPassword = NewPassword
            });

            change.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
