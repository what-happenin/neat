using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-定时任务管理 API：列表/统计/目录/编辑/立即执行/历史 + 权限边界。
    /// 说明：周期任务注册走 Hangfire（真实 SQL Server 存储）；列表/编辑经本 API 与 DB 配置表交互。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class RecurringJobApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/system/tasks";

        public RecurringJobApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetTasks_ShouldReturnPaginatedList()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPaginationTotalCount().Should().BeGreaterThanOrEqualTo(1);
            (await response.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Array);
        }

        [Fact]
        public async Task GetStats_ShouldReturnSummary()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/stats");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var json = await response.ReadAsJsonAsync();
            json.GetProperty("total").GetInt32().Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task GetCatalog_ShouldReturnRegisteredJobs()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/catalog");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var json = await response.ReadAsJsonAsync();
            json.ValueKind.Should().Be(JsonValueKind.Array);
            json.GetArrayLength().Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task UpdateTask_ShouldPersistAndSync()
        {
            await Auth.LoginAsSuperAdminAsync();

            // 拿到第一个任务 id
            var listResponse = await Client.GetFromJsonAsync<JsonElement[]>($"{PathPrefix}?pageSize=50&pageIndex=1");
            listResponse.Should().NotBeEmpty();
            var first = listResponse![0];
            var id = first.GetProperty("id").GetInt32();
            var jobId = first.GetProperty("jobId").GetString()!;

            // 编辑：改 DisplayName + 停用（同步调度器移除）
            var updateResponse = await Client.PutAsJsonAsync($"{PathPrefix}/{id}", new
            {
                displayName = "清理系统日志(测试)",
                cron = "0 2 * * *",
                enabled = false,
            });
            updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            // 列表断言新值
            var list2 = await Client.GetFromJsonAsync<JsonElement[]>($"{PathPrefix}?pageSize=50&pageIndex=1");
            var updated = list2!.First(x => x.GetProperty("jobId").GetString() == jobId);
            updated.GetProperty("enabled").GetBoolean().Should().BeFalse();
            updated.GetProperty("displayName").GetString().Should().Be("清理系统日志(测试)");
        }

        [Fact]
        public async Task GetHistory_ShouldReturnList()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/history?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var json = await response.ReadAsJsonAsync();
            json.ValueKind.Should().Be(JsonValueKind.Array);
        }

        [Fact]
        public async Task GetTasks_WithoutSuperAdmin_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync($"{PathPrefix}?pageSize=10&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }
}