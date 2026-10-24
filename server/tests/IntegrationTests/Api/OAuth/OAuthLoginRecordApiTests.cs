using System.Net;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.OAuth
{
    /// <summary>
    /// OAuth 模块-授权记录冒烟：分页查询与删除契约、权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class OAuthLoginRecordApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/oauth/login-records";

        public OAuthLoginRecordApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetList_ShouldReturnPaginatedResult()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPagination().Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task Delete_NonExistent_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.DeleteAsync($"{PathPrefix}/999999");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetList_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync($"{PathPrefix}?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}