using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Identity
{
    /// <summary>
    /// Manager 模块-角色 P0 冒烟用例：角色 CRUD、权限分配闭环、删除约束。
    /// </summary>
    public class RoleApiTests : NeatApiTestBase
    {
        /// <summary>
        /// SysUserSeeder 播种的「超级管理员」角色（IsSystem=1，不可删除）。
        /// </summary>
        private const int SuperAdminRoleId = 1;

        /// <summary>
        /// SysUserSeeder 播种的「运维人员」角色（IsSystem=0，已分配用户）。
        /// </summary>
        private const int SchoolAdminRoleId = 3;

        /// <summary>
        /// SysUserSeeder 播种的「审计人员」角色（IsSystem=0，用于权限分配生效验证）。
        /// </summary>
        private const int TeacherRoleId = 4;

        /// <summary>
        /// DataScopeMode.Self
        /// </summary>
        private const int DataScopeSelf = 4;

        public RoleApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_Role_ShouldBeQueryableAndDeletable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var name = "p0role" + TestId.UniqueSuffix();

            var roleId = await CreateRoleAsync(name);
            roleId.Should().BeGreaterThan(0);

            // 列表可见（关键字检索）
            var listResponse = await Client.GetAsync($"/api/admin/identity/roles?keyword={name}&pageIndex=1&pageSize=10");
            listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            listResponse.GetPaginationTotalCount().Should().Be(1);

            // 详情可见
            var detail = await (await Client.GetAsync($"/api/admin/identity/roles/{roleId}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("id").Should().Be(roleId);
            detail.GetStringOrNull("name").Should().Be(name);

            // 未分配用户的角色可删除
            var deleteResponse = await Client.DeleteAsync($"/api/admin/identity/roles/{roleId}");
            deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Update_Role_ShouldPersistTitleAndActiveFlag()
        {
            await Auth.LoginAsSuperAdminAsync();
            var name = "p0roleupd" + TestId.UniqueSuffix();
            var roleId = await CreateRoleAsync(name);

            var response = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{roleId}", new
            {
                name,
                title = "改名后的角色",
                isSystem = 0,
                isActive = false,
                sortOrder = 5,
                dataScope = DataScopeSelf
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/identity/roles/{roleId}")).ReadAsJsonAsync();
            detail.GetStringOrNull("title").Should().Be("改名后的角色");
            detail.GetBoolOrDefault("isActive").Should().BeFalse();
        }

        [Fact]
        public async Task SaveAuthorize_ThenReadBack_ShouldRoundTripPermissions()
        {
            await Auth.LoginAsSuperAdminAsync();
            var roleId = await CreateRoleAsync("p0roleauth" + TestId.UniqueSuffix());

            var save = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{roleId}/authorize", new
            {
                roleId,
                dataScope = DataScopeSelf,
                menuIds = new[] { "system:user:view", "system:role:view" }
            });
            save.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var authorize = await (await Client.GetAsync($"/api/admin/identity/roles/{roleId}/authorize")).ReadAsJsonAsync();
            authorize.GetRequiredInt32("roleId").Should().Be(roleId);

            var menuIds = authorize.GetProperty("menuIds").EnumerateArray().Select(static x => x.GetString()).ToList();
            menuIds.Should().Contain("system:user:view").And.Contain("system:role:view");
        }

        [Fact]
        public async Task SaveAuthorize_OnSystemRole_ShouldBeRejected()
        {
            await Auth.LoginAsSuperAdminAsync();

            // M8：内置角色（IsSystem==1，如 SuperAdmin）禁止修改权限 → 业务拒绝 400
            var response = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{SuperAdminRoleId}/authorize", new
            {
                roleId = SuperAdminRoleId,
                dataScope = DataScopeSelf,
                menuIds = new[] { "identity:user:edit" }
            });
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Update_SystemRole_Name_ShouldBeIgnored()
        {
            await Auth.LoginAsSuperAdminAsync();

            // M8：内置角色改名应被忽略（其余无害字段仍允许；此处校验 Name 不被篡改）
            var response = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{SuperAdminRoleId}", new
            {
                name = "HackedName",
                title = "平台超级管理员",
                isSystem = 1,
                isActive = true,
                sortOrder = 1,
                dataScope = DataScopeSelf
            });
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/identity/roles/{SuperAdminRoleId}")).ReadAsJsonAsync();
            detail.GetStringOrNull("name").Should().Be("SuperAdmin");
        }

        [Fact]
        public async Task SaveAuthorize_GrantingPermission_ShouldTakeEffectOnNextLogin()
        {
            const string logsEndpoint = "/api/admin/system/audit-logs?pageIndex=1&pageSize=5";

            // 0) 先清空 Auditor 角色的权限 Claim，使用例自洽（不受历史数据残留影响）
            await Auth.LoginAsSuperAdminAsync();
            var reset = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{TeacherRoleId}/authorize", new
            {
                roleId = TeacherRoleId,
                dataScope = DataScopeSelf,
                menuIds = Array.Empty<string>()
            });
            reset.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // 1) 无任何权限 Claim → 403
            await Auth.LoginAsAsync(TestAuth.AuditorUser);
            (await Client.GetAsync(logsEndpoint)).StatusCode.Should().Be(HttpStatusCode.Forbidden);

            // 2) 超管给 Auditor 角色授予 system:log:view
            await Auth.LoginAsSuperAdminAsync();
            var save = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{TeacherRoleId}/authorize", new
            {
                roleId = TeacherRoleId,
                dataScope = DataScopeSelf,
                menuIds = new[] { "system:log:view" }
            });
            save.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // 3) 权限点已作为角色 Claim 落库
            var authorize = await (await Client.GetAsync($"/api/admin/identity/roles/{TeacherRoleId}/authorize")).ReadAsJsonAsync();
            authorize.GetProperty("menuIds").EnumerateArray().Select(static x => x.GetString())
                .Should().Contain("system:log:view");

            // 4) 权限在签发 JWT 时写入 Claims → 重新登录后生效
            await Auth.LoginAsAsync(TestAuth.AuditorUser);
            (await Client.GetAsync(logsEndpoint)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task SaveAuthorize_WithMismatchedRoleId_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();
            var roleId = await CreateRoleAsync("p0rolemis" + TestId.UniqueSuffix());

            var response = await Client.PutAsJsonAsync($"/api/admin/identity/roles/{roleId}/authorize", new
            {
                roleId = roleId + 1,
                dataScope = DataScopeSelf,
                menuIds = Array.Empty<string>()
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Delete_SystemRole_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.DeleteAsync($"/api/admin/identity/roles/{SuperAdminRoleId}");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Delete_RoleAssignedToUsers_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.DeleteAsync($"/api/admin/identity/roles/{SchoolAdminRoleId}");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task GetList_ShouldReturnSeededRoles()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/identity/roles?pageIndex=1&pageSize=50");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            // SysUserSeeder 播种 4 个角色（SuperAdmin/SystemAdmin/Operator/Auditor）
            response.GetPaginationTotalCount().Should().BeGreaterThanOrEqualTo(4);
        }

        [Fact]
        public async Task GetList_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync("/api/admin/identity/roles?pageIndex=1&pageSize=10");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Patch_Role_ShouldApplyPartialUpdate_AndMenuTreeShouldReturnOk()
        {
            await Auth.LoginAsSuperAdminAsync();
            var name = "p0rolepatch" + TestId.UniqueSuffix();
            var roleId = await CreateRoleAsync(name);

            var patch = await Client.PatchJsonPatchAsync($"/api/admin/identity/roles/{roleId}", new[]
            {
                new { op = "replace", path = "/title", value = "补丁后的角色" }
            });
            patch.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/identity/roles/{roleId}")).ReadAsJsonAsync();
            detail.GetStringOrNull("title").Should().Be("补丁后的角色");

            // 菜单授权树按角色 ID 查询（当前契约：menu-tree/{roleId}）
            var menuTree = await Client.GetAsync($"/api/admin/identity/roles/menu-tree/{roleId}");
            menuTree.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        /// <summary>
        /// 创建一个非系统角色，返回其 Id。
        /// </summary>
        private async Task<int> CreateRoleAsync(string name)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/roles", new
            {
                name,
                title = "P0 冒烟角色",
                isSystem = 0,
                isActive = true,
                sortOrder = 99,
                dataScope = DataScopeSelf
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            // 该接口返回新角色 Id（裸 int）
            return await response.Content.ReadFromJsonAsync<int>();
        }
    }
}



