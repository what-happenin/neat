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
    /// System 模块-开放平台客户端凭据冒烟：客户端 CRUD、密钥重置、选项列表与权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class OpenApiClientApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/system/openapi-clients";

        public OpenApiClientApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ShouldReturnDto_AndBeQueryable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var name = "P1客户端" + TestId.UniqueSuffix();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                name,
                appKey = "p1appkey" + TestId.UniqueSuffix(),
                appSecret = "p1appsecret",
                isActive = true,
                sortOrder = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
            var created = await response.ReadAsJsonAsync();
            created.GetStringOrNull("name").Should().Be(name);
            var id = created.GetRequiredInt32("id");
            id.Should().BeGreaterThan(0);

            // 列表可见
            var list = await Client.GetAsync($"{PathPrefix}?keyword={name}&pageIndex=1&pageSize=10");
            list.StatusCode.Should().Be(HttpStatusCode.OK);
            list.GetPaginationTotalCount().Should().Be(1);

            // 下拉选项可用
            var options = await Client.GetAsync($"{PathPrefix}/options");
            options.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Create_WithoutName_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                appKey = "p1bad" + TestId.UniqueSuffix()
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task GetById_AfterCreate_ShouldReturnSameClient()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateClientAsync();
            var id = created.GetRequiredInt32("id");

            var detail = await (await Client.GetAsync($"{PathPrefix}/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("id").Should().Be(id);
        }

        [Fact]
        public async Task Update_ShouldPersistName()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateClientAsync();
            var id = created.GetRequiredInt32("id");
            var name = "改名客户端" + TestId.UniqueSuffix();

            var update = await Client.PutAsJsonAsync($"{PathPrefix}/{id}", new
            {
                name,
                appKey = created.GetStringOrNull("appKey"),
                isActive = true
            });

            update.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"{PathPrefix}/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("name").Should().Be(name);
        }

        [Fact]
        public async Task ResetSecret_ShouldReturnNewPlainSecret()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateClientAsync();
            var id = created.GetRequiredInt32("id");

            var response = await Client.PostAsync($"{PathPrefix}/{id}/reset-secret", null);

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var json = await response.ReadAsJsonAsync();
            json.GetStringOrNull("createdSecret").Should().NotBeNullOrWhiteSpace("重置接口应返回一次明文密钥");
        }

        [Fact]
        public async Task Delete_ShouldMakeUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateClientAsync();
            var id = created.GetRequiredInt32("id");

            (await Client.DeleteAsync($"{PathPrefix}/{id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);

            (await Client.GetAsync($"{PathPrefix}/{id}")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task List_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync($"{PathPrefix}?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        /// <summary>
        /// 创建开放平台客户端，断言 201 并返回 JSON。
        /// </summary>
        private async Task<JsonElement> CreateClientAsync()
        {
            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                name = "P1客户端" + TestId.UniqueSuffix(),
                appKey = "p1appkey" + TestId.UniqueSuffix(),
                appSecret = "p1appsecret",
                isActive = true,
                sortOrder = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}
