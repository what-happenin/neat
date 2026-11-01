using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// Manager 模块-审计日志 P0 冒烟用例：日志落库可见、分页头、时间过滤、详情与鉴权边界。
    /// </summary>
    public class AuditLogApiTests : NeatApiTestBase
    {
        /// <summary>
        /// SysUserSeeder 播种的超级管理员对应的管理员记录 Id。
        /// </summary>
        private const int SeededSuperAdminManagerId = 1;

        public AuditLogApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetList_ShouldExposeAuditLogOfAuthenticatedWrite()
        {
            await Auth.LoginAsSuperAdminAsync();
            await TriggerAuditedWriteAsync();

            var response = await Client.GetAsync($"/api/admin/system/audit-logs?keyword={TestAuth.SuperAdminUser}&pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPaginationTotalCount().Should().BeGreaterThan(0);

            var logs = await response.ReadAsJsonAsync();
            logs.ValueKind.Should().Be(JsonValueKind.Array);
            logs.GetArrayLength().Should().BeGreaterThan(0);

            var first = logs[0];
            first.GetStringOrNull("userName").Should().Be(TestAuth.SuperAdminUser);
            first.GetStringOrNull("method").Should().Be("PATCH");
            first.GetStringOrNull("path").Should().Contain("/api/admin/identity/IdentityUsers/status/batch");
        }

        [Fact]
        public async Task GetList_WithFutureTimeRange_ShouldReturnEmpty()
        {
            await Auth.LoginAsSuperAdminAsync();
            await TriggerAuditedWriteAsync();

            var response = await Client.GetAsync(
                "/api/admin/system/audit-logs?pageIndex=1&pageSize=10&startTime=2030-01-01&endTime=2030-12-31");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPaginationTotalCount().Should().Be(0);
            (await response.ReadAsJsonAsync()).GetArrayLength().Should().Be(0);
        }

        [Fact]
        public async Task GetById_ShouldReturnLogDetail()
        {
            await Auth.LoginAsSuperAdminAsync();
            await TriggerAuditedWriteAsync();

            var list = await (await Client.GetAsync($"/api/admin/system/audit-logs?keyword={TestAuth.SuperAdminUser}&pageIndex=1&pageSize=10"))
                .ReadAsJsonAsync();
            var logId = list[0].GetRequiredInt32("id");

            var response = await Client.GetAsync($"/api/admin/system/audit-logs/{logId}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            (await response.ReadAsJsonAsync()).GetRequiredInt32("id").Should().Be(logId);
        }

        [Fact]
        public async Task GetById_WithUnknownId_ShouldReturn404()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/system/audit-logs/2147483000");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Delete_ShouldCleanupExpiredLogsAndReturn204()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.DeleteAsync("/api/admin/system/audit-logs");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task GetList_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            var response = await Client.GetAsync("/api/admin/system/audit-logs?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetList_WithoutPermission_ShouldReturn403()
        {
            // 使用 Employee 角色账号：该角色不参与任何其它用例的权限分配，结果稳定
            await Auth.LoginAsAsync(TestAuth.OperatorUser);

            var response = await Client.GetAsync("/api/admin/system/audit-logs?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        /// <summary>
        /// 触发一次「已登录 + 成功」的写请求：
        /// GlobalRequestFilter 只记录已登录用户的写操作/错误请求，故用它来生成一条审计日志。
        /// </summary>
        private async Task TriggerAuditedWriteAsync()
        {
            var response = await Client.PatchAsJsonAsync("/api/admin/identity/IdentityUsers/status/batch", new
            {
                ids = new[] { SeededSuperAdminManagerId },
                status = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}



