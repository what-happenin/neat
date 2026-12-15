using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
    /// Manager 模块 P0 冒烟用例：管理员 CRUD 主链路、鉴权边界、审计日志落库。
    /// <para>全部经 HTTP 打真实 SQL Server，每个用例在自己的事务内执行、结束回滚。</para>
    /// </summary>
    public class IdentityUserApiTests : NeatApiTestBase
    {
        /// <summary>
        /// SysUserSeeder 播种的「系统管理员」角色 Id。
        /// </summary>
        private const int SystemAdminRoleId = 2;

        /// <summary>
        /// 满足后端强密码正则（大写+小写+数字+符号，长度≥8）的测试密码。
        /// </summary>
        private const string TestPassword = "P0Smoke!2345";

        public IdentityUserApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_Admin_ShouldPersistUserAndManagerRecords()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0create");

            var created = await CreateAdminAsync(userName);

            created.GetRequiredInt32("id").Should().BeGreaterThan(0);
            created.GetStringOrNull("userName").Should().Be(userName);
            created.GetRequiredInt32("roleId").Should().Be(SystemAdminRoleId);
            var userId = created.GetRequiredInt32("userId");

            // 数据一致性：用户记录应真实落库，且用户编码已生成。
            // 注意：WithScope 直查的是"无中间件注入"的裸 DbContext（ScopeMode 默认 Self、CurrentUserId=0），
            // 若不绕过数据权限过滤，会错误拦截由 superadmin 创建（CreateId=superadminId>0）的新用户。
            // 此处用 BypassQueryFilters（仅放开数据权限维度、保留 IsDeleted 软删过滤）验证"落库"事实。
            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                db.BypassQueryFilters = true;
                (await db.Users.AnyAsync(u => u.UserName == userName)).Should().BeTrue();
                (await db.Users.AnyAsync(u => u.Id == userId && !string.IsNullOrEmpty(u.UserCode))).Should().BeTrue();
            });
        }

        [Fact]
        public async Task GetById_AfterCreate_ShouldReturnSameAdmin()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0detail");
            var created = await CreateAdminAsync(userName, realName: "冒烟详情");
            var id = created.GetRequiredInt32("id");

            var response = await Client.GetAsync($"/api/admin/identity/IdentityUsers/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var detail = await response.ReadAsJsonAsync();
            detail.GetRequiredInt32("id").Should().Be(id);
            detail.GetStringOrNull("userName").Should().Be(userName);
            detail.GetStringOrNull("realName").Should().Be("冒烟详情");
        }

        [Fact]
        public async Task GetList_WithKeyword_ShouldHitCreatedAdmin_AndExposePaginationHeader()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0list");
            await CreateAdminAsync(userName);

            var response = await Client.GetAsync($"/api/admin/identity/IdentityUsers?keyword={userName}&pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPaginationTotalCount().Should().Be(1);

            var list = await response.ReadAsJsonAsync();
            list.ValueKind.Should().Be(JsonValueKind.Array);
            list.GetArrayLength().Should().Be(1);
            list[0].GetStringOrNull("userName").Should().Be(userName);
        }

        [Fact]
        public async Task Update_Admin_ShouldPersistNameAndRole()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0update");
            var created = await CreateAdminAsync(userName);
            var id = created.GetRequiredInt32("id");

            var response = await Client.PutAsJsonAsync($"/api/admin/identity/IdentityUsers/{id}", new
            {
                userName,
                email = $"{userName}@neat.test",
                roleId = SystemAdminRoleId,
                realName = "改后的姓名",
                status = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/identity/IdentityUsers/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("realName").Should().Be("改后的姓名");
        }

        [Fact]
        public async Task UpdateStatusBatch_Disable_ShouldPersistDisabledStatus()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0status");
            var created = await CreateAdminAsync(userName);
            var id = created.GetRequiredInt32("id");

            // 3 = 禁用（UserAccountStatus.Disable）
            var response = await Client.PatchAsJsonAsync("/api/admin/identity/IdentityUsers/status/batch", new
            {
                ids = new[] { id },
                status = 3
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/identity/IdentityUsers/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("status").Should().Be(3);

            // 禁用账号不可再登录
            var login = await Auth.PostLoginAsync(userName, TestPassword);
            login.StatusCode.Should().NotBe(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Create_User_WithPositionId_ShouldReturnPositionTitle_InDetail()
        {
            await Auth.LoginAsSuperAdminAsync();
            var positionName = "测试岗位" + TestId.UniqueSuffix();
            var positionId = await CreatePositionAsync(positionName);

            var userName = NewUserName("p0posdetail");
            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName,
                email = $"{userName}@neat.test",
                password = TestPassword,
                roleId = SystemAdminRoleId,
                realName = "岗位关联测试",
                status = 0,
                positionId
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var created = await response.ReadAsJsonAsync();

            var id = created.GetRequiredInt32("id");
            var detail = await (await Client.GetAsync($"/api/admin/identity/IdentityUsers/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("positionId").Should().Be(positionId);
            detail.GetStringOrNull("positionTitle").Should().Be(positionName);
        }

        [Fact]
        public async Task GetList_FilterByPositionId_ShouldOnlyMatchUsersWithThatPosition()
        {
            await Auth.LoginAsSuperAdminAsync();
            var positionName = "岗位筛选" + TestId.UniqueSuffix();
            var positionId = await CreatePositionAsync(positionName);
            var matchUser = NewUserName("p0posfilter");
            await CreateAdminWithPositionAsync(matchUser, positionId);

            var response = await Client.GetAsync($"/api/admin/identity/IdentityUsers?positionId={positionId}&keyword={matchUser}&pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPaginationTotalCount().Should().Be(1);

            var list = await response.ReadAsJsonAsync();
            list.GetArrayLength().Should().Be(1);
            list[0].GetStringOrNull("userName").Should().Be(matchUser);
            list[0].GetStringOrNull("positionTitle").Should().Be(positionName);
        }

        private async Task<int> CreatePositionAsync(string name)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/positions", new
            {
                name,
                code = "POS" + TestId.UniqueSuffix(),
                description = "集成测试岗位",
                sortOrder = 30,
                isActive = true
            });
            response.StatusCode.Should().Be(HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
            return (await response.ReadAsJsonAsync()).GetRequiredInt32("id");
        }

        [Fact]
        public async Task Update_User_ChangePositionId_ShouldPersistNewPosition()
        {
            await Auth.LoginAsSuperAdminAsync();
            var posA = await CreatePositionAsync("岗位A-改岗前");
            var posB = await CreatePositionAsync("岗位B-改岗后");
            var userName = NewUserName("p0changepos");
            var created = await CreateAdminWithPositionAsync(userName, posA);
            var id = created.GetRequiredInt32("id");

            var response = await Client.PutAsJsonAsync($"/api/admin/identity/IdentityUsers/{id}", new
            {
                userName,
                email = $"{userName}@neat.test",
                roleId = SystemAdminRoleId,
                realName = "改岗测试",
                status = 0,
                positionId = posB
            });
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync());

            var detail = await (await Client.GetAsync($"/api/admin/identity/IdentityUsers/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("positionId").Should().Be(posB);
            detail.GetStringOrNull("positionTitle").Should().Be("岗位B-改岗后");
        }

        [Fact]
        public async Task Update_User_ClearPositionId_ShouldSetNull()
        {
            await Auth.LoginAsSuperAdminAsync();
            var pos = await CreatePositionAsync("岗位-待清空");
            var userName = NewUserName("p0clearpos");
            var created = await CreateAdminWithPositionAsync(userName, pos);
            var id = created.GetRequiredInt32("id");

            // 显式传 positionId=null（清空岗位），语义与前端「清空岗位下拉」一致
            var response = await Client.PutAsJsonAsync($"/api/admin/identity/IdentityUsers/{id}", new
            {
                userName,
                email = $"{userName}@neat.test",
                roleId = SystemAdminRoleId,
                realName = "清空岗位测试",
                status = 0,
                positionId = (long?)null
            });
            response.StatusCode.Should().Be(HttpStatusCode.NoContent, await response.Content.ReadAsStringAsync());

            var detail = await (await Client.GetAsync($"/api/admin/identity/IdentityUsers/{id}")).ReadAsJsonAsync();
            detail.TryGetProperty("positionId", out var posIdProp).Should().BeTrue();
            posIdProp.ValueKind.Should().Be(JsonValueKind.Null);
            detail.GetStringOrNull("positionTitle").Should().BeNull();
        }

        [Fact]
        public async Task Create_User_WithUnknownPositionId_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName = NewUserName("p0badpos"),
                email = $"p0badpos{TestId.UniqueSuffix()}@neat.test",
                password = TestPassword,
                roleId = SystemAdminRoleId,
                realName = "岗位不存在测试",
                status = 0,
                positionId = 999999999L
            });

            // 服务层抛 PositionNotFound → 全局异常中间件返回 400（而不是落外键失败 500）
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());
        }

        private async Task<JsonElement> CreateAdminWithPositionAsync(string userName, int positionId)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName,
                email = $"{userName}@neat.test",
                password = TestPassword,
                roleId = SystemAdminRoleId,
                realName = "岗位筛选用户",
                status = 0,
                positionId
            });
            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }

        [Fact]
        public async Task Delete_Admin_ShouldRemoveManagerAndUser()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0delete");
            var created = await CreateAdminAsync(userName);
            var id = created.GetRequiredInt32("id");
            var userId = created.GetRequiredInt32("userId");

            var response = await Client.DeleteAsync($"/api/admin/identity/IdentityUsers/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                (await db.Users.AnyAsync(u => u.Id == userId)).Should().BeFalse();
            });
        }

        [Fact]
        public async Task Create_Admin_WithUnknownRole_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName = NewUserName("p0badrole"),
                email = $"p0badrole{TestId.UniqueSuffix()}@neat.test",
                password = TestPassword,
                roleId = 999_999,
                realName = "不存在的角色"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("角色");
        }

        [Fact]
        public async Task Create_Admin_WithDuplicateUserName_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0dup");
            await CreateAdminAsync(userName);

            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName,
                email = $"p0dup{TestId.UniqueSuffix()}@neat.test",
                password = TestPassword,
                roleId = SystemAdminRoleId,
                realName = "重复用户名"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("用户名");
        }

        [Fact]
        public async Task Create_Admin_WithInvalidUserName_ShouldReturnFriendlyMessage()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName = $"bad user {TestId.UniqueSuffix()}",
                email = $"p0invalid{TestId.UniqueSuffix()}@neat.test",
                password = TestPassword,
                roleId = SystemAdminRoleId,
                realName = "非法用户名"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Be("用户名格式不正确");
        }

        [Fact]
        public async Task WriteOperation_ByAuthenticatedUser_ShouldWriteAuditLog()
        {
            await Auth.LoginAsSuperAdminAsync();
            // 一次已登录的写操作（GlobalRequestFilter 仅记录已登录用户的写/错请求）
            await CreateAdminAsync(NewUserName("p0audit"));

            var response = await Client.GetAsync($"/api/admin/system/audit-logs?keyword={TestAuth.SuperAdminUser}&pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.GetPaginationTotalCount().Should().BeGreaterThan(0, "超管的写操作应被审计日志记录");

            var logs = await response.ReadAsJsonAsync();
            logs.ValueKind.Should().Be(JsonValueKind.Array);
            logs.GetArrayLength().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task GetList_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            var response = await Client.GetAsync("/api/admin/identity/IdentityUsers?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetList_WithNonPrivilegedAdmin_ShouldReturn403()
        {
            // auditor（Auditor 角色）未分配任何权限 Claim，应被授权过滤器拒绝。
            // （admin 已被 RoleClaimSeeder 授予系统管理全量权限码，不再是无权限账号）
            await Auth.LoginAsAsync("auditor", TestAuth.DefaultPassword);

            var response = await Client.GetAsync("/api/admin/identity/IdentityUsers?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
            (await response.ReadAsJsonAsync()).GetRequiredInt32("code").Should().Be(40300);
        }

        [Fact]
        public async Task Patch_Admin_ShouldApplyPartialUpdate()
        {
            await Auth.LoginAsSuperAdminAsync();
            var userName = NewUserName("p0patch");
            var created = await CreateAdminAsync(userName);
            var id = created.GetRequiredInt32("id");

            var response = await Client.PatchJsonPatchAsync($"/api/admin/identity/IdentityUsers/{id}", new[]
            {
                new { op = "replace", path = "/realName", value = "补丁后的姓名" }
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
            var detail = await (await Client.GetAsync($"/api/admin/identity/IdentityUsers/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("realName").Should().Be("补丁后的姓名");
        }

        [Fact]
        public async Task DeleteByIds_ShouldRemoveCreatedAdmins()
        {
            await Auth.LoginAsSuperAdminAsync();
            var first = await CreateAdminAsync(NewUserName("p0batch1"));
            var second = await CreateAdminAsync(NewUserName("p0batch2"));
            var id1 = first.GetRequiredInt32("id");
            var id2 = second.GetRequiredInt32("id");

            var response = await Client.DeleteAsync($"/api/admin/identity/IdentityUsers/batch?ids={id1}&ids={id2}");

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
            await WithScope(async sp =>
            {
                var db = sp.GetRequiredService<AppDbContext>();
                (await db.Users.AnyAsync(u => u.Id == id1 || u.Id == id2)).Should().BeFalse();
            });
        }

        [Fact]
        public async Task CurrentAccountInfo_AndNavigationMenu_ShouldReturnOk()
        {
            await Auth.LoginAsSuperAdminAsync();

            var info = await Client.GetAsync("/api/admin/identity/account/info");
            info.StatusCode.Should().Be(HttpStatusCode.OK);
            (await info.ReadAsJsonAsync()).GetStringOrNull("userName").Should().Be(TestAuth.SuperAdminUser);

            var menu = await Client.GetAsync("/api/admin/identity/account/menu");
            menu.StatusCode.Should().Be(HttpStatusCode.OK);
            (await menu.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Array);
        }

        [Fact]
        public async Task Unlock_Admin_ShouldReturn204()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAdminAsync(NewUserName("p0unlock"));
            var id = created.GetRequiredInt32("id");

            var response = await Client.PostAsync($"/api/admin/identity/IdentityUsers/{id}/unlock", null);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ExportAndImportTemplate_ShouldReturnFiles()
        {
            await Auth.LoginAsSuperAdminAsync();

            var export = await Client.GetAsync("/api/admin/identity/IdentityUsers/export");
            export.StatusCode.Should().Be(HttpStatusCode.OK);
            (await export.Content.ReadAsByteArrayAsync()).Length.Should().BeGreaterThan(0);

            var template = await Client.GetAsync("/api/admin/identity/IdentityUsers/import/template?format=xlsx");
            template.StatusCode.Should().Be(HttpStatusCode.OK);
            (await template.Content.ReadAsByteArrayAsync()).Length.Should().BeGreaterThan(0);
        }

        /// <summary>
        /// 生成唯一用户名（避免撞唯一索引，重复运行互不干扰）。
        /// </summary>
        private static string NewUserName(string prefix)
        {
            return prefix + TestId.UniqueSuffix();
        }

        /// <summary>
        /// 创建管理员并返回响应 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> CreateAdminAsync(string userName, string? realName = null, int roleId = SystemAdminRoleId)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/IdentityUsers", new
            {
                userName,
                email = $"{userName}@neat.test",
                password = TestPassword,
                roleId,
                // RealName 有 MaxLength(30) 约束，不能用长用户名兜底
                realName = realName ?? "冒烟管理员",
                status = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}


