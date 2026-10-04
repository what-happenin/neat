using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api
{
    /// <summary>
    /// System 模块-配置与站点 P0 冒烟用例：全局配置读写与缓存刷新、站点 CRUD、鉴权边界。
    /// </summary>
    public class SystemConfigApiTests : NeatApiTestBase
    {
        public SystemConfigApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        #region (Site)
        [Fact]
        public async Task SiteBaseConfig_SaveThenGet_ShouldRoundTripAndRefreshCache()
        {
            await Auth.LoginAsSuperAdminAsync();

            // 先读一次，让配置进入缓存
            (await Client.GetAsync("/api/admin/system/config/site-base")).StatusCode.Should().Be(HttpStatusCode.OK);

            var webName = "P0冒烟站点" + TestId.UniqueSuffix();
            var save = await Client.PostAsJsonAsync("/api/admin/system/config/site-base", new
            {
                webName,
                webUrl = "https://p0-smoke.neat.test",
                webVersion = "P0 0.0.1"
            });
            save.StatusCode.Should().Be(HttpStatusCode.OK);

            // 写入后缓存应被失效，再次读取必须拿到新值（否则说明缓存未刷新）
            var latest = await (await Client.GetAsync("/api/admin/system/config/site-base")).ReadAsJsonAsync();
            latest.GetStringOrNull("webName").Should().Be(webName);
            latest.GetStringOrNull("webUrl").Should().Be("https://p0-smoke.neat.test");
        }

        [Fact]
        public async Task SiteBaseConfig_SaveWithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.EmployeeUser);

            var response = await Client.PostAsJsonAsync("/api/admin/system/config/site-base", new
            {
                webName = "越权写入",
                webUrl = "https://forbidden.neat.test",
                webVersion = "x"
            });

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task SiteBaseConfig_GetWithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            (await Client.GetAsync("/api/admin/system/config/site-base")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Sites_CreateUpdateDelete_ShouldRoundTrip()
        {
            await Auth.LoginAsSuperAdminAsync();
            var suffix = TestId.UniqueSuffix();
            var name = "p0site" + suffix;

            // 1) 创建
            var create = await Client.PostAsJsonAsync("/api/admin/system/sites", new
            {
                name,
                dirPath = "p0" + suffix,
                title = "P0 冒烟站点"
            });
            create.StatusCode.Should().Be(HttpStatusCode.OK, await create.Content.ReadAsStringAsync());
            var created = await create.ReadAsJsonAsync();
            var siteId = created.GetRequiredInt32("id");

            // 2) 分页列表包含新站点（分页信息走 x-pagination 头）
            var listResponse = await Client.GetAsync($"/api/admin/system/sites?pageIndex=1&pageSize=50");
            listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            listResponse.GetPaginationTotalCount().Should().BeGreaterThanOrEqualTo(2, "基线上已有 1 个播种站点，加上新建的应至少 2 个");

            // 3) 更新标题
            var update = await Client.PutAsJsonAsync($"/api/admin/system/sites/{siteId}", new
            {
                name,
                dirPath = "p0" + suffix,
                title = "P0 冒烟站点-已更新"
            });
            update.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/system/sites/{siteId}")).ReadAsJsonAsync();
            detail.GetStringOrNull("title").Should().Be("P0 冒烟站点-已更新");

            // 4) 删除
            var delete = await Client.DeleteAsync($"/api/admin/system/sites/{siteId}");
            delete.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var afterDelete = await Client.GetAsync($"/api/admin/system/sites/{siteId}");
            afterDelete.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Sites_GetListWithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.EmployeeUser);

            var response = await Client.GetAsync("/api/admin/system/sites?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Sites_CountTopListAndDetail_ShouldReturnOk()
        {
            await Auth.LoginAsSuperAdminAsync();

            (await Client.GetAsync("/api/admin/system/sites/view/count")).StatusCode.Should().Be(HttpStatusCode.OK);

            var topList = await Client.GetAsync("/api/admin/system/sites/view/5");
            topList.StatusCode.Should().Be(HttpStatusCode.OK);
            (await topList.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Array);

            var detail = await Client.GetAsync("/api/admin/system/sites/1");
            detail.StatusCode.Should().Be(HttpStatusCode.OK);
            (await detail.ReadAsJsonAsync()).GetRequiredInt32("id").Should().Be(1);
        }

        [Fact]
        public async Task Sites_PatchAndDeleteByIds_ShouldWork()
        {
            await Auth.LoginAsSuperAdminAsync();
            var suffix = TestId.UniqueSuffix();
            var name = "p0sitepatch" + suffix;

            var create = await Client.PostAsJsonAsync("/api/admin/system/sites", new
            {
                name,
                dirPath = "p0p" + suffix,
                title = "P0 补丁站点"
            });
            create.StatusCode.Should().Be(HttpStatusCode.OK, await create.Content.ReadAsStringAsync());
            var siteId = (await create.ReadAsJsonAsync()).GetRequiredInt32("id");

            var patch = await Client.PatchAsJsonAsync($"/api/admin/system/sites/{siteId}", new[]
            {
                new { op = "replace", path = "/title", value = "补丁后的站点" }
            });
            patch.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/system/sites/{siteId}")).ReadAsJsonAsync();
            detail.GetStringOrNull("title").Should().Be("补丁后的站点");

            var delete = await Client.DeleteAsync($"/api/admin/system/sites?Ids={siteId}");
            delete.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
        #endregion

        [Theory]
        [InlineData("email")]
        [InlineData("sms")]
        [InlineData("storage")]
        [InlineData("member")]
        public async Task ConfigSections_GetThenSave_ShouldRoundTrip(string section)
        {
            await Auth.LoginAsSuperAdminAsync();

            var get = await Client.GetAsync($"/api/admin/system/config/{section}");
            get.StatusCode.Should().Be(HttpStatusCode.OK);

            // 用 GET 的响应体原样回写，覆盖各配置段的读取与保存链路（不触发任何第三方调用）
            var current = await get.ReadAsJsonAsync();
            var save = await Client.PostAsJsonAsync($"/api/admin/system/config/{section}", current);
            save.StatusCode.Should().Be(HttpStatusCode.OK, await save.Content.ReadAsStringAsync());

            var reload = await Client.GetAsync($"/api/admin/system/config/{section}");
            reload.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
