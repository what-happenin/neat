using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Contracts.Foundation.Config;
using Core.Infrastructure.Cache;
using Domain.Dtos.Config;
using Domain.Dtos.Login;
using Domain.Enums.System;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-登录冒烟用例：登录 / 刷新 / 登出主链路 + 异常链路（错误密码、未知用户、验证码豁免、连续失败锁定、伪造 Token）。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AuthLoginSmokeTests : NeatApiTestBase
    {
        /// <summary>
        /// 仅要求"已认证"的探针端点（用于判定令牌有效/失效，避免权限差异干扰断言）。
        /// </summary>
        private const string AuthProbeEndpoint = "/api/admin/identity/account/profile";

        /// <summary>
        /// SysUserSeeder 播种的「系统管理员」角色 Id（用于造"可锁定"账号）。
        /// </summary>
        private const int SystemAdminRoleId = 2;

        /// <summary>
        /// 满足后端强密码正则的测试密码。
        /// </summary>
        private const string TestPassword = "P0Smoke!2345";

        public AuthLoginSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnTokens_AndAllowProtectedAccess()
        {
            var response = await Auth.PostLoginAsync(TestAuth.SuperAdminUser, TestAuth.DefaultPassword);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var tokens = await response.Content.ReadFromJsonAsync<Tokens>();
            tokens.Should().NotBeNull();
            tokens.AccessToken.Should().NotBeNullOrWhiteSpace();
            tokens.RefreshToken.Should().NotBeNullOrWhiteSpace();

            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
            (await Client.GetAsync(AuthProbeEndpoint)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Login_WithWrongPassword_ShouldReturn400()
        {
            var response = await Auth.PostLoginAsync(TestAuth.SuperAdminUser, "Wrong!2345");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("密码");
        }

        [Fact]
        public async Task Login_WithUnknownUser_ShouldReturn400()
        {
            var response = await Auth.PostLoginAsync("ghost" + TestId.UniqueSuffix(), TestAuth.DefaultPassword);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Login_WithWrongCaptcha_ShouldBeBypassed_InLocalEnvironment()
        {
            // 验证码校验在开发/本地/测试环境按设计豁免（AuthService.IsVerificationBypassed），生产环境才强制校验；
            // 测试宿主运行于 Local，故提交与缓存值不一致的验证码仍会正常签发令牌。
            var cache = GetService<ICacheService>();
            var codeKey = Guid.NewGuid().ToString("N");
            await cache.SetAsync(codeKey, "1234", TimeSpan.FromMinutes(5));

            var response = await Client.PostAsJsonAsync(TestAuth.LoginPath, new LoginDto
            {
                UserName = TestAuth.SuperAdminUser,
                Password = TestAuth.DefaultPassword,
                CodeKey = codeKey,
                CodeValue = "9999"
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var tokens = await response.Content.ReadFromJsonAsync<Tokens>();
            tokens!.AccessToken.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task Login_WithSliderConfig_ShouldBypassCaptcha_InLocalEnvironment()
        {
            // 登录设置切到滑块形态：滑块校验在开发/本地/测试环境同样豁免（CaptchaValidatorService.IsVerificationBypassed），
            // 因此不带滑块一次性令牌（CodeKey 空）直接登录仍应正常签发令牌——等价前端 dev 模式不弹滑块。
            await WithScope(async sp =>
            {
                var configService = sp.GetRequiredService<IConfigService>();
                await configService.SaveConfigAsync(new LoginPageConfig
                {
                    CaptchaEnabled = true,
                    CaptchaType = CaptchaType.Slider
                });
            });

            var response = await Client.PostAsJsonAsync(TestAuth.LoginPath, new LoginDto
            {
                UserName = TestAuth.SuperAdminUser,
                Password = TestAuth.DefaultPassword,
                CodeKey = null,
                CodeValue = null
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var sliderTokens = await response.Content.ReadFromJsonAsync<Tokens>();
            sliderTokens!.AccessToken.Should().NotBeNullOrWhiteSpace();

            // 清理缓存：配置写库随测试事务回滚，但 SystemConfig:LoginPage 内存缓存会残留 Slider 形态；
            // 主动清除，让后续用例回落到库中基线（避免滑块形态泄漏污染其他登录用例）。
            await WithScope(async sp =>
            {
                await sp.GetRequiredService<ICacheService>().RemoveAsync("SystemConfig:LoginPage");
            });
        }

        [Fact]
        public async Task Login_WithRepeatedFailures_ShouldLockAccount_AndUnlockShouldRecover()
        {
            // 基线账号由 SysUserSeeder 直插（未走 UserManager.CreateAsync），LockoutEnabled 为 false，
            // 不会触发锁定；因此经管理端接口新建一个"可锁定"账号来验证 防爆破 + 解锁 全链路。
            await Auth.LoginAsSuperAdminAsync();
            var user = "p0lock" + TestId.UniqueSuffix();
            var create = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName = user,
                email = $"{user}@neat.test",
                password = TestPassword,
                roleId = SystemAdminRoleId,
                realName = "锁定用例",
                status = 0
            });
            create.StatusCode.Should().Be(HttpStatusCode.OK, await create.Content.ReadAsStringAsync());
            var createdId = (await create.ReadAsJsonAsync()).GetRequiredInt32("id");

            // 匿名上下文做连续失败尝试（验证码为一次性消费，每次都要注入新的 CodeKey）
            Client.DefaultRequestHeaders.Authorization = null;

            var statuses = new List<HttpStatusCode>();
            for (var i = 0; i < 6; i++)
            {
                var response = await Auth.PostLoginAsync(user, "Wrong!2345");
                statuses.Add(response.StatusCode);

                if (response.StatusCode == HttpStatusCode.Locked)
                {
                    break;
                }
            }

            statuses.Should().Contain(HttpStatusCode.Locked, "连续密码错误应触发账号锁定");
            statuses.TakeWhile(static x => x != HttpStatusCode.Locked)
                .Should().OnlyContain(static x => x == HttpStatusCode.BadRequest, "锁定前的失败应为 400");

            // 锁定后即使密码正确也会被拒绝（423）；管理端建号按 D-1 语义实际生效的是全局默认密码
            (await Auth.PostLoginAsync(user, TestAuth.DefaultPassword)).StatusCode.Should().Be(HttpStatusCode.Locked);

            // 管理员解锁后应恢复可用（同时清空防爆破计数器与失败次数）
            await Auth.LoginAsSuperAdminAsync();
            (await Client.PostAsync($"/api/admin/identity/IdentityUsers/{createdId}/unlock", null))
                .StatusCode.Should().Be(HttpStatusCode.NoContent);

            (await Auth.PostLoginAsync(user, TestAuth.DefaultPassword)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task RefreshToken_WithValidToken_ShouldIssueNewAccessToken()
        {
            var login = await Auth.PostLoginAsync(TestAuth.SuperAdminUser, TestAuth.DefaultPassword);
            var tokens = await login.Content.ReadFromJsonAsync<Tokens>();

            var response = await Auth.PostRefreshTokenAsync(tokens!.RefreshToken);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var refreshed = await response.Content.ReadFromJsonAsync<Tokens>();
            refreshed!.AccessToken.Should().NotBeNullOrWhiteSpace();
            refreshed.RefreshToken.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task RefreshToken_WithUnknownToken_ShouldReturn401()
        {
            var response = await Auth.PostRefreshTokenAsync("not-a-real-refresh-token");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Logout_ShouldRevokeRefreshToken_AndInvalidateAccessToken()
        {
            var login = await Auth.PostLoginAsync(TestAuth.SuperAdminUser, TestAuth.DefaultPassword);
            var tokens = await login.Content.ReadFromJsonAsync<Tokens>();
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);

            (await Auth.PostLogoutAsync()).StatusCode.Should().Be(HttpStatusCode.NoContent);

            // 登出后：refreshToken 已作废
            (await Auth.PostRefreshTokenAsync(tokens.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            // 登出后：已签发的 accessToken 立即失效（踢出时间戳链路，非等待过期）
            var probe = await Client.GetAsync(AuthProbeEndpoint);
            probe.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            probe.Headers.TryGetValues("token-revoked", out var values).Should().BeTrue();
            values!.First().Should().Be("true");
        }

        [Fact]
        public async Task AccessProtectedEndpoint_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            (await Client.GetAsync(AuthProbeEndpoint)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task AccessProtectedEndpoint_WithForgedToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "forged.jwt.value");

            (await Client.GetAsync(AuthProbeEndpoint)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
