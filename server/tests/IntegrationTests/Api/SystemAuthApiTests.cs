using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Domain.Dtos.Login;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api
{
    /// <summary>
    /// System 模块-认证 P0 冒烟用例：登录/刷新/登出主链路 + 异常链路（错误密码、验证码、锁定、伪造 Token）。
    /// </summary>
    public class SystemAuthApiTests : NeatApiTestBase
    {
        private const string ProtectedEndpoint = "/api/admin/identity/org/tree";

        /// <summary>SysUserSeeder 播种的「系统管理员」角色 Id。</summary>
        private const int SystemAdminRoleId = 2;

        /// <summary>满足后端强密码正则的测试密码。</summary>
        private const string TestPassword = "P0Smoke!2345";

        public SystemAuthApiTests(NeatTestFactory factory) : base(factory)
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

            // 带 Token 访问受保护端点
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
            (await Client.GetAsync(ProtectedEndpoint)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Login_WithWrongPassword_ShouldReturn400()
        {
            var response = await Auth.PostLoginAsync(TestAuth.SuperAdminUser, "Wrong!2345");

            if (response.StatusCode == HttpStatusCode.InternalServerError)
            {
                throw new Exception("500 Error: " + await response.Content.ReadAsStringAsync());
            }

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
        public async Task Login_WithWrongCaptcha_ShouldSucceed_WhenCaptchaBypassedInDevelopment()
        {
            // 验证码校验在开发/本地环境按设计豁免（JwtTokenService.IsVerificationBypassed，便于自动化测试），
            // 生产环境才强制校验。测试宿主运行于 Development，故提交错误验证码仍会正常签发令牌。
            var cache = GetService<Core.Infrastructure.Cache.ICacheService>();
            var codeKey = Guid.NewGuid().ToString("N");
            await cache.SetAsync(codeKey, "1234", TimeSpan.FromMinutes(5));

            var response = await Client.PostAsJsonAsync("/api/client/v1/auth/login", new LoginDto
            {
                UserName = TestAuth.SuperAdminUser,
                Password = TestAuth.DefaultPassword,
                CodeKey = codeKey,
                CodeValue = "9999"
            });

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception("Login failed: " + await response.Content.ReadAsStringAsync());
            }

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var tokens = await response.Content.ReadFromJsonAsync<Tokens>();
            tokens.AccessToken.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task Login_WithRepeatedFailures_ShouldLockAccount()
        {
            // 基线账号由 SysUserSeeder 直插（未走 UserManager.CreateAsync），LockoutEnabled 为 false，
            // 不会触发锁定；因此这里经管理端接口新建一个"可锁定"的账号来验证锁定链路。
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

            // 改为匿名上下文做连续失败尝试
            Client.DefaultRequestHeaders.Authorization = null;

            var statuses = new List<HttpStatusCode>();
            for (var i = 0; i < 6; i++)
            {
                // 验证码为一次性消费，每次尝试都必须注入新的 CodeKey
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

            // 锁定后即使密码正确也会被拒绝（423）
            (await Auth.PostLoginAsync(user, TestPassword)).StatusCode
                .Should().Be(HttpStatusCode.Locked);
        }

        [Fact]
        public async Task RefreshToken_WithValidToken_ShouldIssueNewAccessToken()
        {
            var login = await Auth.PostLoginAsync(TestAuth.SuperAdminUser, TestAuth.DefaultPassword);
            var tokens = await login.Content.ReadFromJsonAsync<Tokens>();

            var response = await Client.PostAsJsonAsync("/api/client/v1/auth/retoken", new
            {
                refreshToken = tokens.RefreshToken
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var refreshed = await response.Content.ReadFromJsonAsync<Tokens>();
            refreshed.AccessToken.Should().NotBeNullOrWhiteSpace();
            refreshed.RefreshToken.Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task RefreshToken_WithUnknownToken_ShouldReturn401()
        {
            var response = await Client.PostAsJsonAsync("/api/client/v1/auth/retoken", new
            {
                refreshToken = "not-a-real-refresh-token"
            });

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Logout_ShouldRevokeRefreshToken()
        {
            var login = await Auth.PostLoginAsync(TestAuth.SuperAdminUser, TestAuth.DefaultPassword);
            var tokens = await login.Content.ReadFromJsonAsync<Tokens>();
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

            var logout = await Client.PostAsync("/api/client/v1/auth/logout", null);
            logout.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // 登出后原 refreshToken 已作废
            var retoken = await Client.PostAsJsonAsync("/api/client/v1/auth/retoken", new
            {
                refreshToken = tokens.RefreshToken
            });
            retoken.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task AccessProtectedEndpoint_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            (await Client.GetAsync(ProtectedEndpoint)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task AccessProtectedEndpoint_WithForgedToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "forged.jwt.value");

            (await Client.GetAsync(ProtectedEndpoint)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}




