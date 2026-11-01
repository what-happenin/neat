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
    /// System 模块-文件资产冒烟：登记、单查、分页、删除与权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class FileAssetApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/system/file-assets";

        public FileAssetApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ShouldReturnDto_AndBeQueryable()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                path = "/upload/p1-smoke.txt",
                storageProvider = "Local",
                sha256 = "p1smokehash",
                size = 10,
                contentType = "text/plain"
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var created = await response.ReadAsJsonAsync();
            created.GetRequiredInt32("id").Should().BeGreaterThan(0);
            created.GetStringOrNull("path").Should().Be("/upload/p1-smoke.txt");

            var list = await Client.GetAsync($"{PathPrefix}?storageProvider=Local&pageSize=10&pageIndex=1");
            list.StatusCode.Should().Be(HttpStatusCode.OK);
            list.GetPaginationTotalCount().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task GetById_NonExistent_ShouldReturn404()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/999999");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Create_WithoutPath_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                size = 10
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Delete_ShouldMakeUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateFileAssetAsync();
            var id = created.GetRequiredInt32("id");

            (await Client.DeleteAsync($"{PathPrefix}/{id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);

            (await Client.GetAsync($"{PathPrefix}/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task List_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            var response = await Client.GetAsync($"{PathPrefix}?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        /// <summary>
        /// 登记文件资产并返回响应 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> CreateFileAssetAsync()
        {
            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                path = "/upload/p1-" + TestId.UniqueSuffix() + ".txt",
                storageProvider = "Local",
                sha256 = "p1hash",
                size = 10,
                contentType = "text/plain"
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}
