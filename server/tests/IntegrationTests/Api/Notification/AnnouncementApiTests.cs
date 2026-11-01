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
    /// Notification 模块-公告 CRUD 冒烟：发布/详情/分页/编辑/删除/已读标记/权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AnnouncementApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/notification/announcements";

        public AnnouncementApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ShouldReturnDto_AndBeQueryable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var title = "P1公告" + TestId.UniqueSuffix();

            var created = await CreateAsync(title);

            created.GetStringOrNull("title").Should().Be(title);
            var id = created.GetRequiredInt32("id");
            id.Should().BeGreaterThan(0);

            // 分页可见
            var list = await Client.GetAsync($"{PathPrefix}?title={title}&pageIndex=1&pageSize=10");
            list.StatusCode.Should().Be(HttpStatusCode.OK);
            list.GetPaginationTotalCount().Should().Be(1);
        }

        [Fact]
        public async Task GetById_NonExistent_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/999999999");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Create_WithoutTitle_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                content = "缺标题公告"
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Update_ShouldPersistTitle()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAsync("P1公告改" + TestId.UniqueSuffix());
            var id = created.GetRequiredInt32("id");

            var update = await Client.PutAsJsonAsync($"{PathPrefix}/{id}", new
            {
                title = "改名后的公告",
                content = "改写后的公告内容",
                scope = 0,
                scopeValue = "",
                status = 0
            });

            update.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"{PathPrefix}/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("title").Should().Be("改名后的公告");
        }

        [Fact]
        public async Task Delete_ShouldMakeUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAsync("P1公告删" + TestId.UniqueSuffix());
            var id = created.GetRequiredInt32("id");

            (await Client.DeleteAsync($"{PathPrefix}/{id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await Client.GetAsync($"{PathPrefix}/{id}");
            detail.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task DeleteBatch_ShouldRemoveAll()
        {
            await Auth.LoginAsSuperAdminAsync();
            var first = await CreateAsync("P1公告删1" + TestId.UniqueSuffix());
            var second = await CreateAsync("P1公告删2" + TestId.UniqueSuffix());

            var response = await Client.DeleteAsync($"{PathPrefix}/batch?ids={first.GetRequiredInt32("id")}&ids={second.GetRequiredInt32("id")}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ChangeStatus_ShouldPublish_AndMarkAsReadShouldWork()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAsync("P1公告发布" + TestId.UniqueSuffix());
            var id = created.GetRequiredInt32("id");

            // 发布 → 状态 1
            var publish = await Client.PutAsync($"{PathPrefix}/{id}/status?status=1", null);
            publish.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"{PathPrefix}/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("status").Should().Be(1);

            // 当前用户标记已读（匿名接口前已登录）
            var read = await Client.PutAsync($"{PathPrefix}/{id}/read", null);
            read.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task List_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync($"{PathPrefix}?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        /// <summary>
        /// 创建公告并返回响应 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> CreateAsync(string title)
        {
            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                title,
                content = "P1 公告内容",
                scope = 0,
                scopeValue = "",
                status = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}
