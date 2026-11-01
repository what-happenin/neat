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
    /// Notification 模块-站内信冒烟：发送（多接收人）/列表/详情/已读标记/我的消息/未读计数/权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class UserMessageApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/notification/user-messages";

        public UserMessageApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Send_ShouldCreateMessageForEachReceiver()
        {
            await Auth.LoginAsSuperAdminAsync();
            var title = "P1站内信" + TestId.UniqueSuffix();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                userIds = new[] { 1, 2 },
                title,
                content = "P1 站内信内容",
                type = 1,
                priority = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var created = await response.ReadAsJsonAsync();
            created.GetStringOrNull("title").Should().Be(title);
            created.GetRequiredInt32("userId").Should().BePositive();

            // 列表可见（发送 2 个接收人）
            var list = await Client.GetAsync($"{PathPrefix}?title={title}&pageIndex=1&pageSize=10");
            list.StatusCode.Should().Be(HttpStatusCode.OK);
            list.GetPaginationTotalCount().Should().Be(2);
        }

        [Fact]
        public async Task Send_WithoutReceivers_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                userIds = new int[0],
                title = "无接收人消息",
                content = "不应发送"
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task GetById_NonExistent_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/999999");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task MarkAsRead_ShouldUpdateReadFlag()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await SendAsync(new[] { 2 }, "P1站内信读" + TestId.UniqueSuffix());
            var id = created.GetRequiredInt32("id");

            var mark = await Client.PutAsync($"{PathPrefix}/{id}/read", null);
            mark.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"{PathPrefix}/{id}")).ReadAsJsonAsync();
            detail.GetBoolOrDefault("isRead").Should().BeTrue();
        }

        [Fact]
        public async Task MyMessages_ShouldReturnOwnMessages_AndUnreadCount()
        {
            await Auth.LoginAsSuperAdminAsync();
            var title = "P1我的消息" + TestId.UniqueSuffix();
            // 给自己发送站内信
            await SendAsync(new[] { 1 }, title);

            var mine = await Client.GetAsync($"{PathPrefix}/mine?pageIndex=1&pageSize=10");
            mine.StatusCode.Should().Be(HttpStatusCode.OK);
            mine.GetPaginationTotalCount().Should().BeGreaterThan(0, "superadmin 已发送给自己的消息应出现在我的消息中");

            var unread = await Client.GetAsync($"{PathPrefix}/mine/unread-count");
            unread.StatusCode.Should().Be(HttpStatusCode.OK);
            var count = await unread.Content.ReadFromJsonAsync<int>();
            count.Should().BeGreaterThan(0, "未标已读的消息应计入未读数");
        }

        [Fact]
        public async Task Delete_ShouldMakeUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await SendAsync(new[] { 2 }, "P1站内信删" + TestId.UniqueSuffix());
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
        /// 给指定用户发送站内信并返回首个实体 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> SendAsync(int[] userIds, string title)
        {
            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                userIds,
                title,
                content = "P1 站内信内容",
                type = 1,
                priority = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}
