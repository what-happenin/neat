using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Notification
{
    /// <summary>
    /// Notification 模块-通知模板 CRUD 冒烟：模板新增/分页/详情/编辑/删除与权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class NotifyTemplateApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/notification/templates";

        public NotifyTemplateApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ShouldReturnDto_AndBeQueryable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var callIndex = "p1tmpl" + TestId.UniqueSuffix();

            var created = await CreateAsync(callIndex);

            created.GetStringOrNull("callIndex").Should().Be(callIndex);
            created.GetStringOrNull("title").Should().NotBeNullOrWhiteSpace();
            var id = created.GetRequiredInt32("id");
            id.Should().BeGreaterThan(0);

            // 分页检索
            var list = await Client.GetAsync($"{PathPrefix}?callIndex={callIndex}&pageIndex=1&pageSize=10");
            list.StatusCode.Should().Be(HttpStatusCode.OK);
            list.GetPaginationTotalCount().Should().Be(1);
        }

        [Fact]
        public async Task GetById_NonExistent_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/999999");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Create_WithoutContent_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                type = 1,
                callIndex = "p1tmplx" + TestId.UniqueSuffix(),
                title = "缺内容模板"
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Update_ShouldPersistTitle()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAsync("p1tmplu" + TestId.UniqueSuffix());
            var id = created.GetRequiredInt32("id");

            var update = await Client.PutAsJsonAsync($"{PathPrefix}/{id}", new
            {
                type = 1,
                callIndex = created.GetStringOrNull("callIndex"),
                title = "改名后的模板",
                content = "更新后的模板内容",
                isSystem = 0,
                remark = "P1 更新"
            });

            update.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"{PathPrefix}/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("title").Should().Be("改名后的模板");
        }

        [Fact]
        public async Task Delete_ShouldMakeUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAsync("p1tmpld" + TestId.UniqueSuffix());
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
        /// 创建通知模板并返回响应 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> CreateAsync(string callIndex)
        {
            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                type = 1,
                callIndex,
                title = "P1 通知模板",
                content = "尊敬的用户：{content}",
                isSystem = 0,
                remark = "P1 冒烟模板"
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}
