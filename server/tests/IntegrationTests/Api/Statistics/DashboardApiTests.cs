using System.Net;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Statistics
{
    /// <summary>
    /// Statistics 模块-仪表盘统计冒烟：只断言返回结构而非具体数值；覆盖 DashboardController。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class DashboardApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/statistics/dashboard";

        public DashboardApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetOverview_ShouldReturnStatisticShape()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/overview");

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var overview = await response.ReadAsJsonAsync();
            overview.ValueKind.Should().Be(JsonValueKind.Object);
            // 仅断言关键数值字段存在（具体值随库内数据变化）
            overview.GetRequiredInt32("userTotal").Should().BeGreaterThanOrEqualTo(0);
        }

        [Fact]
        public async Task GetTrends_ShouldReturnDatePoints()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/trends?days=7&onlySuccess=false");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            (await response.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Array);
        }

        [Fact]
        public async Task GetLoginUa_ShouldReturnDistribution()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/login-ua?days=7");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            (await response.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Array);
        }

        [Fact]
        public async Task GetHealth_ShouldReturnHealthShape()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/health?days=7");

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            (await response.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Object);
        }

        [Fact]
        public async Task GetEnvironment_ShouldReturnEnvironmentShape()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/environment");

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var env = await response.ReadAsJsonAsync();
            env.ValueKind.Should().Be(JsonValueKind.Object);
        }

        [Fact]
        public async Task GetOverview_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            var response = await Client.GetAsync($"{PathPrefix}/overview");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
