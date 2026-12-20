using System.Net;
using System.Net.Http.Json;
using DataAccess.Database;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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
        public async Task GetOptions_Status1_ShouldExcludeDisabledPositions()
        {
            await Auth.LoginAsSuperAdminAsync();
            await CreatePositionAsync("启用岗位-下拉");
            var disabled = await CreateDisabledPositionAsync("禁用岗位-下拉");

            // 用户编辑页岗位下拉传 status=1（只取启用岗位）：禁用岗位不得出现在候选中
            var response = await Client.GetAsync("/api/admin/identity/positions/options?limit=1000&status=1");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var options = await response.ReadAsJsonAsync();
            var items = options.GetProperty("items");
            items.EnumerateArray()
                .Select(x => x.GetProperty("id").GetInt32())
                .Should().NotContain(disabled);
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

        [Fact]
        public async Task Create_WithDuplicateCode_ShouldReturnError()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = "DUP" + TestId.UniqueSuffix();
            await CreatePositionAsync("首个岗位", code);

            var response = await Client.PostAsJsonAsync("/api/admin/identity/positions", new
            {
                name = "重复编码岗位",
                code,
                sortOrder = 1,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Update_WithDuplicateCode_ShouldReturnError()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = "DUPU" + TestId.UniqueSuffix();
            var id1 = await CreatePositionAsync("更新目标岗位");
            await CreatePositionAsync("编码占用岗位", code);

            var response = await Client.PutAsJsonAsync($"/api/admin/identity/positions/{id1}", new
            {
                name = "更新目标岗位",
                code,
                sortOrder = 10,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task GetPage_StatusFilter_ShouldOnlyReturnMatchingActiveState()
        {
            await Auth.LoginAsSuperAdminAsync();
            await CreatePositionAsync("启用岗位-筛选");
            var disabled = await CreateDisabledPositionAsync("禁用岗位-筛选");

            // 状态 = 1（启用）→ 只应返回启用岗位（不能出现 isActive=false）
            var enabled = await Client.GetAsync("/api/admin/identity/positions?status=1&pageIndex=1&pageSize=50");
            enabled.StatusCode.Should().Be(HttpStatusCode.OK);
            var enabledList = await enabled.ReadAsJsonAsync();
            enabledList.EnumerateArray().Should().NotBeEmpty();
            enabledList.EnumerateArray().Select(x => x.GetBoolOrDefault("isActive")).Should().AllBeEquivalentTo(true);

            // 状态 = 0（禁用）→ 被筛到的岗位 id 包含 disabled
            var disabledList = await Client.GetAsync("/api/admin/identity/positions?status=0&pageIndex=1&pageSize=50");
            disabledList.StatusCode.Should().Be(HttpStatusCode.OK);
            var disabledItems = await disabledList.ReadAsJsonAsync();
            disabledItems.EnumerateArray().Select(x => x.GetProperty("id").GetInt32()).Should().Contain(disabled);
        }

        [Fact]
        public async Task Delete_ReferencedByUser_ShouldReject_AndKeepData()
        {
            await Auth.LoginAsSuperAdminAsync();
            var positionId = await CreatePositionAsync("被引用岗位");
            // 建一个用户挂该岗位（用系统管理员角色，见 IdentityUserApiTests 同口径）
            var userName = "p0pos" + TestId.UniqueSuffix();
            var createUser = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName,
                email = $"{userName}@neat.test",
                password = "P0Smoke!2345",
                roleId = 2,
                realName = "岗位引用测试",
                status = 0,
                positionId
            });
            createUser.StatusCode.Should().Be(HttpStatusCode.OK, await createUser.Content.ReadAsStringAsync());

            // 单个删除被拒绝
            var delete = await Client.DeleteAsync($"/api/admin/identity/positions/{positionId}");
            delete.StatusCode.Should().Be(HttpStatusCode.BadRequest, await delete.Content.ReadAsStringAsync());

            // 数据仍在：详情可查
            var detail = await Client.GetAsync($"/api/admin/identity/positions/{positionId}");
            detail.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task DeleteBatch_WithReferencedPosition_ShouldRejectWholeBatch()
        {
            await Auth.LoginAsSuperAdminAsync();
            var freePos = await CreatePositionAsync("可删岗位");
            var usedPos = await CreatePositionAsync("被引用岗位-批量");

            var userName = "p0batch" + TestId.UniqueSuffix();
            var createUser = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName,
                email = $"{userName}@neat.test",
                password = "P0Smoke!2345",
                roleId = 2,
                realName = "批量引用测试",
                status = 0,
                positionId = usedPos
            });
            createUser.StatusCode.Should().Be(HttpStatusCode.OK, await createUser.Content.ReadAsStringAsync());

            // 整批拒绝：被引用岗位存在时，即使里面有可删岗位也整批失败
            var response = await Client.DeleteAsyncByBody("/api/admin/identity/positions/batch", new[] { freePos, usedPos });
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());

            // 未被引用的岗位也保留（整批拒绝的口径）
            var freeDetail = await Client.GetAsync($"/api/admin/identity/positions/{freePos}");
            freeDetail.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Delete_ReferencedBySoftDeletedUser_ShouldReject_AndKeepData()
        {
            await Auth.LoginAsSuperAdminAsync();
            var positionId = await CreatePositionAsync("被注销用户引用岗位");

            var userName = "p0deleted" + TestId.UniqueSuffix();
            var createUser = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName,
                email = $"{userName}@neat.test",
                password = "P0Smoke!2345",
                roleId = 2,
                realName = "注销引用测试",
                status = 0,
                positionId
            });
            createUser.StatusCode.Should().Be(HttpStatusCode.OK, await createUser.Content.ReadAsStringAsync());
            var userId = (await createUser.ReadAsJsonAsync()).GetRequiredInt32("userId");

            // 模拟注销（软删 IsDeleted=true 且保留 PositionId）——删除保护必须把注销用户也算作引用
            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                db.BypassQueryFilters = true;
                var user = await db.Users.FirstAsync(u => u.Id == userId);
                user.IsDeleted = true;
                user.DeletedTime = DateTime.Now;
                await db.SaveChangesAsync();
            });

            var delete = await Client.DeleteAsync($"/api/admin/identity/positions/{positionId}");
            delete.StatusCode.Should().Be(HttpStatusCode.BadRequest, await delete.Content.ReadAsStringAsync());

            // 数据仍在
            var detail = await Client.GetAsync($"/api/admin/identity/positions/{positionId}");
            detail.StatusCode.Should().Be(HttpStatusCode.OK);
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

        /// <summary>
        /// 创建一个禁用岗位，返回其 Id。
        /// </summary>
        private async Task<int> CreateDisabledPositionAsync(string name)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/positions", new
            {
                name,
                code = "POSD" + TestId.UniqueSuffix(),
                description = "测试岗位",
                sortOrder = 30,
                isActive = false
            });
            response.StatusCode.Should().Be(HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
            return (await response.ReadAsJsonAsync()).GetRequiredInt32("id");
        }
    }
}
