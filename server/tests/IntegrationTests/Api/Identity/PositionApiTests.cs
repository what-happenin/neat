using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Identity
{
    /// <summary>
    /// 岗位管理（Position）集成测试：标准 CRUD + 搜索/分页 + Options + Patch + 批量删除 + 越权 403。
    /// 数据隔离依赖基座每用例事务回滚（库回到基线），无需手工清理。
    /// </summary>
    public class PositionApiTests : NeatApiTestBase
    {
        public PositionApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_Position_ShouldReturnCreated_WithIdAndFields()
        {
            await Auth.LoginAsSuperAdminAsync();
            var name = "开发工程师" + TestId.UniqueSuffix();

            var response = await Client.PostAsJsonAsync("/api/admin/identity/positions", new
            {
                name,
                code = "DEV" + TestId.UniqueSuffix(),
                description = "负责业务研发",
                sortOrder = 10,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
            var created = await response.ReadAsJsonAsync();
            created.GetRequiredInt32("id").Should().BeGreaterThan(0);
            created.GetStringOrNull("name").Should().Be(name);
            created.GetBoolOrDefault("isActive").Should().BeTrue();
        }

        [Fact]
        public async Task Create_ThenQueryAndDelete_ShouldRoundTrip()
        {
            await Auth.LoginAsSuperAdminAsync();
            var name = "测试岗位" + TestId.UniqueSuffix();
            var code = "POS" + TestId.UniqueSuffix();

            var create = await Client.PostAsJsonAsync("/api/admin/identity/positions", new
            {
                name,
                code,
                description = "集成测试岗位",
                sortOrder = 5,
                isActive = true
            });
            create.StatusCode.Should().Be(HttpStatusCode.Created);
            var id = (await create.ReadAsJsonAsync()).GetRequiredInt32("id");

            // 列表可见（keyword 模糊检索 name）
            var list = await Client.GetAsync($"/api/admin/identity/positions?keyword={name}&pageIndex=1&pageSize=10");
            list.StatusCode.Should().Be(HttpStatusCode.OK);
            list.GetPaginationTotalCount().Should().Be(1);

            // 详情回显
            var detail = await (await Client.GetAsync($"/api/admin/identity/positions/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("id").Should().Be(id);
            detail.GetStringOrNull("name").Should().Be(name);
            detail.GetStringOrNull("code").Should().Be(code);

            // 删除
            var delete = await Client.DeleteAsync($"/api/admin/identity/positions/{id}");
            delete.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Update_Position_ShouldPersistChangedFields()
        {
            await Auth.LoginAsSuperAdminAsync();
            var id = await CreatePositionAsync("更新前岗位");

            var update = await Client.PutAsJsonAsync($"/api/admin/identity/positions/{id}", new
            {
                name = "更新后岗位",
                code = "UPD" + TestId.UniqueSuffix(),
                description = "已更新描述",
                sortOrder = 20,
                isActive = false
            });
            update.StatusCode.Should().Be(HttpStatusCode.NoContent, await update.Content.ReadAsStringAsync());

            var detail = await (await Client.GetAsync($"/api/admin/identity/positions/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("name").Should().Be("更新后岗位");
            detail.GetBoolOrDefault("isActive").Should().BeFalse();
        }

        [Fact]
        public async Task Update_NotExist_ShouldReturnError()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PutAsJsonAsync("/api/admin/identity/positions/999999999", new
            {
                name = "不存在的岗位",
                sortOrder = 1,
                isActive = true
            });

            // 服务层抛 ResponseException（不存在）→ 全局异常中间件返回 400
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Patch_Position_ShouldApplyPartialUpdate()
        {
            await Auth.LoginAsSuperAdminAsync();
            var id = await CreatePositionAsync("补丁前岗位");

            var patch = await Client.PatchJsonPatchAsync($"/api/admin/identity/positions/{id}", new[]
            {
                new { op = "replace", path = "/description", value = "行内快改后的描述" }
            });
            patch.StatusCode.Should().Be(HttpStatusCode.NoContent, await patch.Content.ReadAsStringAsync());

            var detail = await (await Client.GetAsync($"/api/admin/identity/positions/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("description").Should().Be("行内快改后的描述");
        }

        [Fact]
        public async Task Patch_WithPrimaryKeyPath_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();
            var id = await CreatePositionAsync("主键补丁岗位");

            var patch = await Client.PatchJsonPatchAsync($"/api/admin/identity/positions/{id}", new[]
            {
                new { op = "replace", path = "/id", value = 123 }
            });

            patch.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task DeleteBatch_Position_ShouldReturnNoContent()
        {
            await Auth.LoginAsSuperAdminAsync();
            var id1 = await CreatePositionAsync("批量删除岗位1");
            var id2 = await CreatePositionAsync("批量删除岗位2");

            var response = await Client.DeleteAsyncByBody("/api/admin/identity/positions/batch", new[] { id1, id2 });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task GetPage_ShouldSupportKeywordAndStringExactFilter()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = "EXACT" + TestId.UniqueSuffix();
            await CreatePositionAsync("精确过滤岗位", code);

            // string 字段（Code）精确查询：DTO Parameter 已放开 string 字段
            var byCode = await Client.GetAsync($"/api/admin/identity/positions?code={code}&pageIndex=1&pageSize=10");
            byCode.StatusCode.Should().Be(HttpStatusCode.OK);
            byCode.GetPaginationTotalCount().Should().BeGreaterThanOrEqualTo(1);

            // keyword 模糊检索（Name 子串）
            var byKeyword = await Client.GetAsync("/api/admin/identity/positions?keyword=精确过滤岗位&pageIndex=1&pageSize=10");
            byKeyword.StatusCode.Should().Be(HttpStatusCode.OK);
            byKeyword.GetPaginationTotalCount().Should().BeGreaterThanOrEqualTo(1);

            // SortOrder 精确筛选
            var bySort = await Client.GetAsync("/api/admin/identity/positions?sortOrder=30&pageIndex=1&pageSize=10");
            bySort.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Options_Position_ShouldReturnOk()
        {
            await Auth.LoginAsSuperAdminAsync();
            await CreatePositionAsync("下拉选项岗位");

            var response = await Client.GetAsync("/api/admin/identity/positions/options?limit=100");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var options = await response.ReadAsJsonAsync();
            options.GetProperty("items").GetArrayLength().Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task GetList_WithoutPermission_ShouldReturn403()
        {
            // Auditor 角色无 identity:position:* 权限码
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync("/api/admin/identity/positions?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Create_InvalidRequest_ShouldReturnError()
        {
            await Auth.LoginAsSuperAdminAsync();

            // Name 超长（>100 触发 StringLength 校验）→ [ApiController] 模型校验失败返回 422 UnprocessableEntity
            var response = await Client.PostAsJsonAsync("/api/admin/identity/positions", new
            {
                name = new string('岗', 101),
                sortOrder = 1,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        /// <summary>
        /// 创建一个岗位，返回其 Id。
        /// </summary>
        private async Task<int> CreatePositionAsync(string name, string? code = null)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/positions", new
            {
                name,
                code = code ?? "POS" + TestId.UniqueSuffix(),
                description = "测试岗位",
                sortOrder = 30,
                isActive = true
            });
            response.StatusCode.Should().Be(HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
            return (await response.ReadAsJsonAsync()).GetRequiredInt32("id");
        }
    }
}
