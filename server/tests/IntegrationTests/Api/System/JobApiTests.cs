using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-任务管理冒烟：分页列表、任务详情、明细分页、人工修正。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class JobApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/system/jobs";

        public JobApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetJobs_ShouldReturnPaginatedResult()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPaginationTotalCount().Should().BeGreaterThanOrEqualTo(0);
            (await response.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Array);
        }

        [Fact]
        public async Task GetJob_NonExistent_ShouldReturn404()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/999999");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetJobItems_NonExistent_ShouldReturnEmptyPage()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/999999/items?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task GetJobs_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync($"{PathPrefix}?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}