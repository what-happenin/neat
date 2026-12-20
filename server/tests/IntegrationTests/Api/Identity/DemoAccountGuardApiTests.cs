using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Api.Identity
{
    /// <summary>
    /// 演示账号保护（DemoAccountGuard）集成测试：
    /// 1. demo（Demo 角色）的改密/改资料/注销三个自助接口必须被拦截为 400「演示账号不支持…」；
    /// 2. 普通账号（operator）同接口不受影响，证明守卫只拦 Demo 角色。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class DemoAccountGuardApiTests : NeatApiTestBase
    {
        private const string PasswordPath = "/api/admin/identity/account/password";
        private const string ProfilePath = "/api/admin/identity/account/profile";
        private const string CancelPath = "/api/admin/identity/account/cancel";

        /// <summary>
        /// 演示账号密码（SysUserSeeder 固定 Demo!23，区分于基线默认 Qwe!23）。
        /// </summary>
        private const string DemoPassword = "Demo!23";

        public DemoAccountGuardApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Demo_ChangePassword_ShouldBeRejected()
        {
            await Auth.LoginAsAsync("demo", DemoPassword);

            var response = await Client.PutAsJsonAsync(PasswordPath, new
            {
                password = DemoPassword,
                newPassword = "NewDemo!23",
                confirmPassword = "NewDemo!23"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("演示账号");
        }

        [Fact]
        public async Task Demo_UpdateProfile_ShouldBeRejected()
        {
            await Auth.LoginAsAsync("demo", DemoPassword);

            var response = await Client.PutAsJsonAsync(ProfilePath, new { realName = "HACKED" });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("演示账号");
        }

        [Fact]
        public async Task Demo_CancelAccount_ShouldBeRejected()
        {
            await Auth.LoginAsAsync("demo", DemoPassword);

            var response = await Client.PostAsJsonAsync(CancelPath, new
            {
                password = DemoPassword,
                confirm = true,
                reason = "guard test"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("演示账号");
        }

        [Fact]
        public async Task Operator_ChangePassword_ShouldNotBeAffected()
        {
            // 对照：非 Demo 角色的普通账号改密应走原逻辑（旧密码错误 -> 400「旧密码」），证明守卫没误伤
            await Auth.LoginAsAsync(TestAuth.OperatorUser);

            var response = await Client.PutAsJsonAsync(PasswordPath, new
            {
                password = "WrongP0!2345",
                newPassword = "NewP0Smoke!2345",
                confirmPassword = "NewP0Smoke!2345"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("旧密码");
        }
    }
}