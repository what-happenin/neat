using System.Net;
using System.Net.Http.Json;
using Domain.Dtos.Config;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-公开注册冒烟用例：注册开关、保留关键字、用户名唯一、审核联动、返回体收敛。
    /// <para>
    /// 未覆盖"同 IP 注册间隔（RegCtrl）"：TestServer 下 <c>RemoteIpAddress</c> 为空，服务端按设计跳过该限制，
    /// 需在具备真实来源 IP 的环境（如容器内 e2e）验证。
    /// </para>
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AuthRegisterSmokeTests : NeatApiTestBase
    {
        /// <summary>
        /// 满足后端强密码正则的测试密码。
        /// </summary>
        private const string TestPassword = "P0Smoke!2345";

        /// <summary>
        /// 账户注册设置接口（管理端，账号设置聚合接口：Register + SecurityPolicy）。
        /// </summary>
        private const string AccountConfigPath = "/api/admin/system/config/account";

        private const string ReservedUserName = "administrator";

        public AuthRegisterSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Register_WithValidInput_ShouldReturnMinimalPayload_AndAllowLogin()
        {
            var userName = "p0reg" + TestId.UniqueSuffix();

            var response = await Auth.PostRegisterAsync(new { userName, password = TestPassword });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var json = await response.ReadAsJsonAsync();
            json.GetRequiredInt32("id").Should().BePositive();
            json.GetStringOrNull("userName").Should().Be(userName);

            // 公开接口不得回传内部账号字段（组织、状态、审计信息等）
            json.TryGetProperty("email", out _).Should().BeFalse();
            json.TryGetProperty("status", out _).Should().BeFalse();
            json.TryGetProperty("orgId", out _).Should().BeFalse();

            // 注册成功后即可用新账号登录
            (await Auth.LoginAsAsync(userName, TestPassword)).Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task Register_WithDuplicateUserName_ShouldReturn400()
        {
            var userName = "p0dup" + TestId.UniqueSuffix();
            (await Auth.PostRegisterAsync(new { userName, password = TestPassword }))
                .StatusCode.Should().Be(HttpStatusCode.OK);

            var again = await Auth.PostRegisterAsync(new { userName, password = TestPassword });

            again.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await again.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("已存在");
        }

        [Fact]
        public async Task Register_WithReservedKeyword_ShouldReturn400()
        {
            await WithRegisterConfigAsync(
                config => config.RegKeywords = ReservedUserName,
                async () =>
                {
                    var response = await Auth.PostRegisterAsync(new { userName = ReservedUserName, password = TestPassword });

                    response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
                    (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("不可注册");
                });
        }

        [Fact]
        public async Task Register_WhenClosed_ShouldReturn400()
        {
            await WithRegisterConfigAsync(
                config => config.RegStatus = 1,
                async () =>
                {
                    var response = await Auth.PostRegisterAsync(new { userName = "p0closed" + TestId.UniqueSuffix(), password = TestPassword });

                    response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
                    (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("关闭注册");
                });
        }

        [Fact]
        public async Task Register_WhenReviewRequired_ShouldSucceed_ButLoginBeRejected()
        {
            var userName = "p0review" + TestId.UniqueSuffix();

            await WithRegisterConfigAsync(
                config => config.RegVerify = 1,
                async () =>
                {
                    var register = await Auth.PostRegisterAsync(new { userName, password = TestPassword });
                    register.StatusCode.Should().Be(HttpStatusCode.OK, await register.Content.ReadAsStringAsync());

                    // 开启人工审核后账号置为「待审核」，登录必须被拒绝
                    var login = await Auth.PostLoginAsync(userName, TestPassword);
                    login.StatusCode.Should().Be(HttpStatusCode.BadRequest);
                    (await login.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("待审核");
                });
        }

        /// <summary>
        /// 以管理员身份改写「账户注册设置」，执行 <paramref name="act"/> 后恢复原值。
        /// <para>
        /// 注意：配置在服务端有缓存，数据库事务回滚不会回滚缓存，因此必须显式恢复，
        /// 否则会污染同一测试类内的后续用例。
        /// </para>
        /// </summary>
        private async Task WithRegisterConfigAsync(Action<AccountRegisterConfig> mutate, Func<Task> act)
        {
            await Auth.LoginAsSuperAdminAsync();
            var original = await GetAccountConfigAsync();

            var changed = new AccountSettingConfigDto
            {
                Register = CopyOf(original.Register),
                SecurityPolicy = original.SecurityPolicy
            };
            mutate(changed.Register);
            (await SaveAccountConfigAsync(changed)).StatusCode.Should().Be(HttpStatusCode.OK);

            try
            {
                await act();
            }
            finally
            {
                // act 内可能执行过匿名登录（TestAuth 会清空 Bearer 头），恢复配置前必须重新以管理员登录
                await Auth.LoginAsSuperAdminAsync();
                (await SaveAccountConfigAsync(original)).StatusCode.Should().Be(HttpStatusCode.OK);
            }
        }

        private async Task<AccountRegisterConfig> GetRegisterConfigAsync()
            => (await GetAccountConfigAsync()).Register;

        /// <summary>
        /// 读取账号设置聚合配置（Register + SecurityPolicy）。
        /// </summary>
        private async Task<AccountSettingConfigDto> GetAccountConfigAsync()
        {
            var response = await Client.GetAsync(AccountConfigPath);
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            return await response.Content.ReadFromJsonAsync<AccountSettingConfigDto>()
                ?? new AccountSettingConfigDto();
        }

        private Task<HttpResponseMessage> SaveAccountConfigAsync(AccountSettingConfigDto config)
            => Client.PostAsJsonAsync(AccountConfigPath, config);

        private static AccountRegisterConfig CopyOf(AccountRegisterConfig source) => new()
        {
            RegStatus = source.RegStatus,
            RegVerify = source.RegVerify,
            RegMsgStatus = source.RegMsgStatus,
            RegMsgTxt = source.RegMsgTxt,
            RegKeywords = source.RegKeywords,
            RegCtrl = source.RegCtrl,
            RegCodeCtrl = source.RegCodeCtrl,
            RegCodeLength = source.RegCodeLength,
            RegSmsExpired = source.RegSmsExpired,
            RegEmailExpired = source.RegEmailExpired,
            RegRules = source.RegRules,
            RegRulesTxt = source.RegRulesTxt
        };
    }
}
