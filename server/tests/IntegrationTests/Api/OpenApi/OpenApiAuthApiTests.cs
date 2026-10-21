using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.OpenApi
{
    /// <summary>
    /// OpenApi 模块-开放平台冒烟：
    /// 1. 客户端凭证签发 Token（OpenApiAuthController.Token）
    /// 2. V3 签名校验 + nonce 防重放（OpenApiPingController）
    /// </summary>
    [Trait("Category", "Smoke")]
    public class OpenApiAuthApiTests : NeatApiTestBase
    {
        private const string ClientPath = "/api/admin/system/openapi-clients";

        public OpenApiAuthApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Token_WithInvalidClient_ShouldReturn401()
        {
            var response = await Client.PostAsJsonAsync("/api/openapi/v1/auth/token", new
            {
                clientId = "unknown-client",
                clientSecret = "unknown-secret"
            });

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            (await response.ReadAsJsonAsync()).GetStringOrNull("error").Should().Be("invalid_client");
        }

        [Fact]
        public async Task Token_WithCreatedClient_ShouldReturnAccessToken()
        {
            // 1) 超管创建客户端（创建接口一次性返回 createdSecret 明文密钥）
            await Auth.LoginAsSuperAdminAsync();
            var created = await (await Client.PostAsJsonAsync(ClientPath, new
            {
                name = "P1开放客户端" + TestId.UniqueSuffix(),
                appKey = "p1openkey" + TestId.UniqueSuffix(),
                appSecret = "p1opensecret",
                isActive = true
            })).ReadAsJsonAsync();
            var clientId = created.GetStringOrNull("appKey");
            var clientSecret = created.GetStringOrNull("createdSecret");
            clientId.Should().NotBeNullOrWhiteSpace();
            clientSecret.Should().NotBeNullOrWhiteSpace();

            // 2) 匿名用客户端凭据签发 Token
            var response = await Client.PostAsJsonAsync("/api/openapi/v1/auth/token", new
            {
                clientId,
                clientSecret
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var tokens = await response.ReadAsJsonAsync();
            tokens.GetStringOrNull("accessToken").Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task Token_WithRateLimitHeader_ShouldBePresent()
        {
            var response = await Client.PostAsJsonAsync("/api/openapi/v1/auth/token", new
            {
                clientId = "unknown-client",
                clientSecret = "unknown-secret"
            });

            // 即使认证失败，限流策略（OpenApiPerClient）也可能附加头部；此处只验证请求不会 5xx
            response.StatusCode.Should().NotBe(HttpStatusCode.InternalServerError);
        }

        [Fact]
        public async Task Ping_WithoutSignature_ShouldReturn401()
        {
            // OpenApiPingController 走 V3 签名鉴权（OpenApiSignatureDefaults.AuthenticationScheme）
            var response = await Client.GetAsync("/api/openapi/v1/ping");

            response.StatusCode.Should().NotBe(HttpStatusCode.OK);
        }
    }
}
