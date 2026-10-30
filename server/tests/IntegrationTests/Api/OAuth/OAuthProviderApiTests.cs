using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.OAuth
{
    /// <summary>
    /// OAuth 模块-开放平台配置/授权记录冒烟：Provider CRUD、记录分页与权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class OAuthProviderApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/oauth/providers";

        public OAuthProviderApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ShouldReturnDto_AndBeQueryable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var title = "P1平台" + TestId.UniqueSuffix();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                provider = "qq",
                // 用 mp：测试库里已有 qq/web 基线行，(Provider,Type) 唯一索引会拒绝重复
                type = "mp",
                title,
                clientId = "p1clientid",
                clientSecret = "p1secret",
                sortOrder = 99,
                status = 1
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var created = await response.ReadAsJsonAsync();
            created.GetStringOrNull("title").Should().Be(title);
            var id = created.GetRequiredInt32("id");
            id.Should().BeGreaterThan(0);

            // 分页检索
            var list = await Client.GetAsync($"{PathPrefix}?keyword={title}&pageIndex=1&pageSize=10");
            list.StatusCode.Should().Be(HttpStatusCode.OK);
            list.GetPaginationTotalCount().Should().Be(1);
        }

        [Fact]
        public async Task Create_WithoutClientId_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                provider = "qq",
                type = "web",
                title = "缺凭据平台",
                clientSecret = "p1secret"
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Update_ShouldPersistTitle()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateProviderAsync();
            var id = created.GetRequiredInt32("id");

            var update = await Client.PutAsJsonAsync($"{PathPrefix}/{id}", new
            {
                provider = "qq",
                type = "mp",
                title = "改名后的平台",
                clientId = "p1clientid",
                clientSecret = "p1secret",
                sortOrder = 99,
                status = 1
            });

            update.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"{PathPrefix}/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("title").Should().Be("改名后的平台");
        }

        [Fact]
        public async Task Delete_ShouldMakeUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateProviderAsync();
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
        /// 新增开放平台配置并返回响应 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> CreateProviderAsync()
        {
            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                provider = "qq",
                type = "mp",
                title = "P1平台" + TestId.UniqueSuffix(),
                clientId = "p1clientid",
                clientSecret = "p1secret",
                sortOrder = 99,
                status = 1
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}
