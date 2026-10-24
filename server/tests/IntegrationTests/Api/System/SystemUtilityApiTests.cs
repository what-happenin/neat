using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-登录日志/通用接口/前端日志冒烟：分页契约、枚举查询、匿名上报。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class SystemUtilityApiTests : NeatApiTestBase
    {
        public SystemUtilityApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task LoginLogs_ShouldReturnPaginatedResult()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/system/login-logs?pageSize=5&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPagination().Should().NotBeNullOrWhiteSpace();
        }

        [Fact]
        public async Task LoginLogs_WithoutPermission_ShouldReturn403()
        {
            // 清场：确保 Auditor 角色无权限 Claim（避免前置授权用例的顺序残留影响断言）
            await ResetRolePermissionsAsync("Auditor");
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync("/api/admin/system/login-logs?pageSize=5&pageIndex=1");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task CommonEnums_ShouldReturnEnumOptions()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/system/common/enums/DataScopeMode");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var enums = await response.ReadAsJsonAsync();
            enums.ValueKind.Should().Be(global::System.Text.Json.JsonValueKind.Array);
            enums.GetArrayLength().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task CommonEnums_Unknown_ShouldReturn404()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/system/common/enums/NotExistedEnum");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task CommonEnums_WithoutToken_ShouldReturn401()
        {
            var response = await Client.GetAsync("/api/admin/system/common/enums/DataScopeMode");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ClientLogs_Anonymous_ShouldReturn204()
        {
            var response = await Client.PostAsJsonAsync("/api/client/logs", new[]
            {
                new { level = "error", message = "P1 前端冒烟异常", module = "/login" }
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ClientLogs_EmptyBatch_ShouldReturn204()
        {
            var response = await Client.PostAsJsonAsync("/api/client/logs", Array.Empty<object>());

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
