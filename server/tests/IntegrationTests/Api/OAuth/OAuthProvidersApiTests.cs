using System.Net;
using System.Net.Http.Json;
using Core.Infrastructure.Cache;
using DataAccess.Database;
using Domain.Dtos.Login;
using Domain.Entities.OAuth;
using Domain.Entities.System;
using Domain.Enums.System;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using JsonValueKind = System.Text.Json.JsonValueKind;

namespace IntegrationTests.Api.OAuth
{
    /// <summary>
    /// 第三方登录基础链路（OAUTH-API-* / OAUTH-ENAB-*）：
    /// 登录页总开关、匿名 providers 清单、已配置平台的授权地址生成。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class OAuthProvidersApiTests : NeatApiTestBase
    {
        private const string OAuthPath = "/api/auth/v1/oauth";
        private const string RedirectUri = "http://localhost:5173/oauth-callback.html";

        public OAuthProvidersApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Providers_WhenSwitchOff_ShouldReturnEmpty()
        {
            await ArrangeAsync(switchOn: false, enableGithub: true, withCredential: true);

            var response = await Client.GetAsync($"{OAuthPath}/providers");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.ReadAsJsonAsync();
            body.ValueKind.Should().Be(JsonValueKind.Array);
            body.GetArrayLength().Should().Be(0);
        }

        [Fact]
        public async Task Providers_WhenSwitchOn_ShouldReturnEnabledAndConfiguredProviders()
        {
            await ArrangeAsync(switchOn: true, enableGithub: true, withCredential: true);

            var response = await Client.GetAsync($"{OAuthPath}/providers");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var body = await response.ReadAsJsonAsync();
            body.GetArrayLength().Should().BeGreaterThan(0);

            var providers = body.EnumerateArray().Select(x => x.GetStringOrNull("provider")).ToList();
            providers.Should().Contain("github");
            // 不返回 secret
            body.GetRawText().Should().NotContain("test-secret");
        }

        [Fact]
        public async Task Providers_WhenSwitchOnButNoCredential_ShouldSkipProvider()
        {
            await ArrangeAsync(switchOn: true, enableGithub: true, withCredential: false);

            var response = await Client.GetAsync($"{OAuthPath}/providers");

            var body = await response.ReadAsJsonAsync();
            var providers = body.EnumerateArray().Select(x => x.GetStringOrNull("provider")).ToList();
            providers.Should().NotContain("github");
        }

        [Fact]
        public async Task Redirect_WhenConfigured_ShouldReturnAuthorizeUrlWithState()
        {
            await ArrangeAsync(switchOn: true, enableGithub: true, withCredential: true);

            var response = await Client.GetAsync(
                $"{OAuthPath}/redirect?provider=github&type=web&redirectUri={Uri.EscapeDataString(RedirectUri)}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            // 契约：redirect 直接返回纯文本授权地址（非 JSON）
            var url = await response.Content.ReadAsStringAsync();

            url.Should().NotBeNullOrWhiteSpace();
            url.Should().StartWith("https://github.com/login/oauth/authorize");
            url.Should().Contain("client_id=test-client-id");
            url.Should().Contain("state=");
            url.Should().Contain(Uri.EscapeDataString(RedirectUri));
        }

        [Fact]
        public async Task Redirect_WhenProviderDisabled_ShouldReturn400()
        {
            await ArrangeAsync(switchOn: true, enableGithub: false, withCredential: true);

            var response = await Client.GetAsync(
                $"{OAuthPath}/redirect?provider=github&type=web&redirectUri={Uri.EscapeDataString(RedirectUri)}");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task SignIn_WithForgedState_ShouldReturn400()
        {
            var response = await Client.PostAsJsonAsync($"{OAuthPath}/login", new LoginOAuthDto
            {
                Provider = "github",
                Type = "web",
                Code = "fake-code",
                RedirectUri = RedirectUri,
                State = "forged-state"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().BeOneOf("OAuth.State.Invalid", "授权会话已失效，请重新发起登录");
        }

        /// <summary>
        /// 准备：登录页开关 + github 平台启停与凭据，并清理相关缓存
        /// </summary>
        private async Task ArrangeAsync(bool switchOn, bool enableGithub, bool withCredential)
        {
            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();

                var provider = await db.Set<OAuthProviders>().IgnoreQueryFilters()
                    .FirstOrDefaultAsync(x => x.Provider == "github" && x.Type == "web");
                if (provider == null)
                {
                    provider = new OAuthProviders { Provider = "github", Type = "web", Title = "GitHub" };
                    db.Set<OAuthProviders>().Add(provider);
                }

                provider.Status = enableGithub ? EnableStatus.Enabled : EnableStatus.Disabled;
                provider.ClientId = withCredential ? "test-client-id" : null;
                provider.ClientSecret = withCredential ? "test-secret" : null;

                var config = await db.Set<SystemConfig>().IgnoreQueryFilters()
                    .FirstOrDefaultAsync(x => x.Type == ConfigType.OAuthLogin.ToString());
                if (config == null)
                {
                    config = new SystemConfig { Type = ConfigType.OAuthLogin.ToString() };
                    db.Set<SystemConfig>().Add(config);
                }

                config.JsonData = $"{{\"LoginPageEnabled\":{(switchOn ? "true" : "false")}}}";
                await db.SaveChangesAsync();

                var cache = sp.GetRequiredService<ICacheService>();
                await cache.RemovePatternAsync("OAuth:*");
            });
        }
    }
}
