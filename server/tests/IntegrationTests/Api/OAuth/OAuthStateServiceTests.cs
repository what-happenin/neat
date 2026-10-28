using Contracts.Modules.OAuth;
using FluentAssertions;
using IntegrationTests.Setup;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Api.OAuth
{
    /// <summary>
    /// 授权 state 会话（OAUTH-STATE-01/02）：一次性消费、伪造/重复使用一律拒绝。
    /// </summary>
    public class OAuthStateServiceTests : NeatServiceTestBase
    {
        public OAuthStateServiceTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateThenConsume_ShouldReturnSameSession()
        {
            var session = await WithScope(async sp =>
            {
                var stateService = sp.GetRequiredService<IOAuthStateService>();
                var state = await stateService.CreateAsync("github", "http://localhost:5173/oauth-callback.html", "verifier-1");
                var consumed = await stateService.ConsumeAsync(state);

                consumed.Should().NotBeNull();
                consumed!.Provider.Should().Be("github");
                consumed.RedirectUri.Should().Be("http://localhost:5173/oauth-callback.html");
                consumed.CodeVerifier.Should().Be("verifier-1");
                return consumed;
            });

            session.Should().NotBeNull();
        }

        [Fact]
        public async Task ConsumeTwice_ShouldRejectSecondUse()
        {
            await WithScope(async sp =>
            {
                var stateService = sp.GetRequiredService<IOAuthStateService>();
                var state = await stateService.CreateAsync("github", "http://localhost:5173/oauth-callback.html");

                (await stateService.ConsumeAsync(state)).Should().NotBeNull();
                (await stateService.ConsumeAsync(state)).Should().BeNull("state 必须一次性消费");
            });
        }

        [Fact]
        public async Task Consume_WithForgedState_ShouldReturnNull()
        {
            await WithScope(async sp =>
            {
                var stateService = sp.GetRequiredService<IOAuthStateService>();
                (await stateService.ConsumeAsync("forged-state-value")).Should().BeNull();
                (await stateService.ConsumeAsync(null)).Should().BeNull();
            });
        }
    }
}
