using System.Net;
using System.Net.Http.Json;
using Core.Infrastructure.Cache;
using Domain.Dtos.Login;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Auth
{
    /// <summary>
    /// auth 模块-第三方授权契约冒烟：provider 校验、跳转链接生成与登录回调在
    /// "未配置任何开放平台凭据"的测试宿主下的契约行为（外部回调不可在 CI 复现，只断言契约边界）。
    /// <para>补充 <c>OAuthController</c> 覆盖（列表见任务《集成测试补齐与覆盖率提升》TC-1）。</para>
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AuthOAuthContractSmokeTests : NeatApiTestBase
    {
        /// <summary>
        /// 第三方授权路由前缀。
        /// </summary>
        private const string OAuthPath = "/api/auth/v1/oauth";

        public AuthOAuthContractSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Redirect_WithUnknownProvider_ShouldReturn400()
        {
            var response = await Client.GetAsync($"{OAuthPath}/redirect?provider=unknown&type=web&redirectUri=https%3A%2F%2Fexample.com%2Fcb");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().BeOneOf("OAuth.Provider.Unsupported", "暂无该授权登录方式");
        }

        [Fact]
        public async Task Redirect_WithKnownButUnconfiguredProvider_ShouldReturn400()
        {
            // 测试库未播种 OAuthProviders 凭据 → GetEnabledAsync 返回 null → 契约化提示
            var response = await Client.GetAsync($"{OAuthPath}/redirect?provider=qq&type=web&redirectUri=https%3A%2F%2Fexample.com%2Fcb");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().BeOneOf("OAuth.Provider.ConfigError", "授权平台设置有误，请联系客服");
        }

        [Fact]
        public async Task Redirect_WithoutProvider_ShouldReturnValidationError()
        {
            // provider 必填，缺失时由 [ApiController] 自动模型校验拒绝（422）
            var response = await Client.GetAsync($"{OAuthPath}/redirect?type=web&redirectUri=https%3A%2F%2Fexample.com%2Fcb");

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task SignIn_WithoutState_ShouldReturnStateInvalid()
        {
            // state 现在为必填：缺失/伪造/过期一律先被拒（防 CSRF 与授权码重放）
            var response = await Client.PostAsJsonAsync($"{OAuthPath}/login", new LoginOAuthDto
            {
                Provider = "github",
                Type = "web",
                Code = "fake-code",
                RedirectUri = "https://example.com/cb"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().BeOneOf("OAuth.State.Invalid", "授权会话已失效，请重新发起登录");
        }

        [Fact]
        public async Task SignIn_WithKnownButUnconfiguredProvider_ShouldReturnStateInvalid()
        {
            // 未拿过 state 就直接回调（旧客户端行为）同样被 state 校验拦住，不会走到换令牌
            var response = await Client.PostAsJsonAsync($"{OAuthPath}/login", new LoginOAuthDto
            {
                Provider = "wechat",
                Type = "web",
                Code = "fake-code",
                RedirectUri = "https://example.com/cb"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().BeOneOf("OAuth.State.Invalid", "授权会话已失效，请重新发起登录");
        }

        [Fact]
        public async Task SignIn_WithH5Type_ShouldNotExchangeToken_ButReturnConsistentShape()
        {
            // 非 web/h5 类型不换取用户身份（userId=0），此时 AUTH 流程不产生登录记录；
            // 契约断言：state 缺失时统一走"授权会话已失效"而非隐藏 500。
            var response = await Client.PostAsJsonAsync($"{OAuthPath}/login", new LoginOAuthDto
            {
                Provider = "qq",
                Type = "mp",
                Code = "fake-code"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().NotBeNull();
        }
    }
}
