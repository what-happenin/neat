using System.Net;
using System.Net.Http.Json;
using Domain.Dtos.Auth;
using Domain.Dtos.Config;
using Domain.Dtos.Login;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-密码复杂度 API 边界冒烟：验证复杂度校验在 API 层真实生效（非仅配置层），
    /// 以及「安全策略档位切换 → 下次校验按新档位执行」的配置联动。
    /// <para>四档位各自的正则边界已由 <c>UnitTests/PasswordComplexityValidatorTests</c> 单测覆盖，
    /// 此处只补 API 闭环：默认 MEDIUM 拒弱密码 + NONE 档放行弱密码。</para>
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AuthPasswordComplexityApiTests : NeatApiTestBase
    {
        /// <summary>
        /// 账号设置聚合接口（Register + SecurityPolicy）。
        /// </summary>
        private const string AccountConfigPath = "/api/admin/system/config/account";

        /// <summary>
        /// 当前账号改密接口。
        /// </summary>
        private const string PasswordPath = "/api/admin/identity/account/password";

        public AuthPasswordComplexityApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task UpdatePassword_WithTooWeakNewPassword_ShouldBeRejected_UnderDefaultMediumLevel()
        {
            await Auth.LoginAsSuperAdminAsync();

            // 默认档位 MEDIUM：新密码"Abc123"仅 6 位且样式不全
            // （PasswordDto.NewPassword 自带 [MinLength(8)] + 正则 → 模型校验 422，复杂度校验兜底不在此分支）
            var change = await Client.PutAsJsonAsync(PasswordPath, new PasswordDto
            {
                Password = TestAuth.DefaultPassword,
                NewPassword = "Abc123",
                ConfirmPassword = "Abc123"
            });

            change.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Register_WithTooWeakPassword_ShouldReturn400()
        {
            var userName = "p0weak" + TestId.UniqueSuffix();

            var response = await Auth.PostRegisterAsync(new { userName, password = "123" });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("密码");
        }

        [Fact]
        public async Task SecurityPolicyToNone_ShouldAllowWeakPassword_AndRestoreAfterwards()
        {
            await Auth.LoginAsSuperAdminAsync();
            var original = await GetAccountConfigAsync();

            // 切到 NONE：弱密码应放行（验证档位配置联动到 API 校验链）
            await SaveAccountConfigAsync(new AccountSettingConfigDto
            {
                Register = original.Register,
                SecurityPolicy = new SecurityPolicyConfig { PasswordComplexityLevel = "NONE" }
            });

            try
            {
                var userName = "p0none" + TestId.UniqueSuffix();
                var response = await Auth.PostRegisterAsync(new { userName, password = "123" });

                response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
                var json = await response.ReadAsJsonAsync();
                json.GetRequiredInt32("id").Should().BePositive();
            }
            finally
            {
                // 恢复安全策略，避免污染同测试类后续用例（配置缓存不会随事务回滚回滚）
                await Auth.LoginAsSuperAdminAsync();
                await SaveAccountConfigAsync(original);
            }
        }

        private async Task<AccountSettingConfigDto> GetAccountConfigAsync()
        {
            var response = await Client.GetAsync(AccountConfigPath);
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            return await response.Content.ReadFromJsonAsync<AccountSettingConfigDto>()
                ?? throw new InvalidOperationException("账号设置配置不存在");
        }

        private Task<HttpResponseMessage> SaveAccountConfigAsync(AccountSettingConfigDto config)
            => Client.PostAsJsonAsync(AccountConfigPath, config);
    }
}
