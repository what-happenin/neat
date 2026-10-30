using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Core.Enums;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Identity
{
    /// <summary>
    /// Identity 模块-权限链路纵深冒烟（TC-2）：
    /// 1. 菜单接口按当前账号权限过滤（非超管只看到有权限的菜单）
    /// 2. 按钮级权限码接口 <c>/account/permissions</c> 返回值断言
    /// 3. 数据权限 4 种模式（All/Self/OrgOnly/OrgAndChild）在用户列表上的过滤效果
    /// </summary>
    [Trait("Category", "Smoke")]
    public class PermissionNavigationApiTests : NeatApiTestBase
    {
        /// <summary>
        /// 当前账号菜单树接口。
        /// </summary>
        private const string MyMenuPath = "/api/admin/identity/account/menu";

        /// <summary>
        /// 当前账号按钮级权限码接口。
        /// </summary>
        private const string MyPermissionsPath = "/api/admin/identity/account/permissions";

        /// <summary>
        /// 用户列表接口（需要 identity:user:view 权限，行级数据权限按用户 DataScope 过滤）。
        /// </summary>
        private const string IdentityUsersPath = "/api/admin/identity/IdentityUsers?pageIndex=1&pageSize=100";

        /// <summary>
        /// 账号管理菜单标识（Permission=identity:user:view 的叶子节点）。
        /// </summary>
        private const string SystemManagerMenuCode = "sys_manager";

        public PermissionNavigationApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task AccountMenu_AsSuperAdmin_ShouldContainPermissionLeaf()
        {
            await Auth.LoginAsSuperAdminAsync();

            var tree = await (await Client.GetAsync(MyMenuPath)).ReadAsJsonAsync();

            tree.ValueKind.Should().Be(JsonValueKind.Array);
            FindNodeCode(tree, SystemManagerMenuCode).Should().BeTrue("超管应看到全量菜单（含权限叶子节点）");
        }

        [Fact]
        public async Task AccountMenu_AsAuditor_WithoutAnyPermission_ShouldHidePermissionLeaf()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var tree = await (await Client.GetAsync(MyMenuPath)).ReadAsJsonAsync();

            tree.ValueKind.Should().Be(JsonValueKind.Array);
            FindNodeCode(tree, SystemManagerMenuCode).Should().BeFalse("auditor 无任何权限 Claim，不应看到有权限标识的菜单");
        }

        [Fact]
        public async Task MyPermissions_AsSystemAdmin_ShouldContainUserView()
        {
            // 用 admin（SystemAdmin 角色）验证：RoleClaimSeeder 为该角色种了全量权限码。
            // 超管是"角色名直通"授权（不种 Claims），permissions 返回空是设计行为，不在本用例断言。
            await Auth.LoginAsAsync(TestAuth.SystemAdminUser);

            var response = await Client.GetAsync(MyPermissionsPath);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var permissions = await response.ReadAsJsonAsync();
            permissions.ValueKind.Should().Be(JsonValueKind.Array);
            permissions.EnumerateArray().Select(static x => x.GetString())
                .Should().Contain("identity:user:view");
        }

        [Fact]
        public async Task MyPermissions_AsAuditor_WithoutPermissionClaims_ShouldBeEmpty()
        {
            // 清场：确保 Auditor 角色无任何权限 Claim（避免前置授权用例的顺序残留影响断言）
            await ResetRolePermissionsAsync("Auditor");
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync(MyPermissionsPath);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var permissions = await response.ReadAsJsonAsync();
            permissions.ValueKind.Should().Be(JsonValueKind.Array);
            permissions.GetArrayLength().Should().Be(0, "auditor 未绑定任何权限 Claim");
        }

        [Fact]
        public async Task DataScope_SelfUser_ShouldSeeOnlyHimself()
        {
            // 契约级断言：Self 用户只能看到"自己创建 + 本人"的记录（e.CreateId == 本人 || e.Id == 本人）。
            // 修复历史缺陷后（DataScopeMiddleware 补注入 CurrentUserId），
            // Self 过滤不再与默认值 0 比较，必须精确可见=仅本人。
            string selfUserName = "";
            string allUserName = "";
            await WithScope(async sp =>
            {
                var selfUser = await TestDataFactory.SeedManagerAsync(sp,
                    userName: "p0self", orgId: 1100, superAdmin: false,
                    roleName: "SystemAdmin", dataScope: DataScopeMode.Self);
                var allUser = await TestDataFactory.SeedManagerAsync(sp,
                    userName: "p0all", orgId: 1200, superAdmin: false,
                    roleName: "SystemAdmin", dataScope: DataScopeMode.All);
                selfUserName = selfUser.UserName ?? "";
                allUserName = allUser.UserName ?? "";
            });

            await Auth.LoginAsAsync(selfUserName);
            var selfResponse = await Client.GetAsync(IdentityUsersPath);
            selfResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var selfCount = selfResponse.GetPaginationTotalCount();

            await Auth.LoginAsAsync(allUserName);
            var allResponse = await Client.GetAsync(IdentityUsersPath);
            allResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var allCount = allResponse.GetPaginationTotalCount();

            // 说明：GetPageAsync 对非超管会排除 SuperAdmin 角色用户；
            // All 用户可见 = 基线 4 − superadmin + 新增 2 = 5。
            // Self 用户未创建过任何用户，故只可见本人 1 条（e.Id == 本人）。
            selfCount.Should().Be(1, "Self 用户只能看到自己的记录");
            allCount.Should().Be(5, "All 用户应看到除 superadmin 外的全部可见用户（基线 3 + 新增 2）");
            selfCount.Should().BeLessThan(allCount, "Self 可见量必须严格小于 All，证明行级过滤真正生效");
        }

        [Fact]
        public async Task DataScope_OrgOnly_ShouldSeeSameOrg_OrgAndChild_ShouldSeeOrgAndDescendants()
        {
            // 契约级断言：OrgOnly(1100) 只能看到同组织；OrgAndChild(1100) 多看到子组织 1110 的用户。
            // （依赖 AllowedOrgIds 过滤，该链路已由 DataScopeMiddleware 正确注入）
            string orgOnlyName = "";
            string childName = "";
            string orgAndChildName = "";
            await WithScope(async sp =>
            {
                var orgOnly = await TestDataFactory.SeedManagerAsync(sp,
                    userName: "p0orgonly", orgId: 1100, superAdmin: false,
                    roleName: "SystemAdmin", dataScope: DataScopeMode.OrgOnly);
                var childOrgUser = await TestDataFactory.SeedManagerAsync(sp,
                    userName: "p0child", orgId: 1110, superAdmin: false,
                    roleName: "SystemAdmin", dataScope: DataScopeMode.OrgOnly);
                var orgAndChild = await TestDataFactory.SeedManagerAsync(sp,
                    userName: "p0orgchild", orgId: 1100, superAdmin: false,
                    roleName: "SystemAdmin", dataScope: DataScopeMode.OrgAndChild);
                orgOnlyName = orgOnly.UserName ?? "";
                childName = childOrgUser.UserName ?? "";
                orgAndChildName = orgAndChild.UserName ?? "";
            });

            // OrgOnly(1100)：只看到 1100 组织（childUser 在 1110 被过滤），且小于 OrgAndChild 可见量
            await Auth.LoginAsAsync(orgOnlyName);
            var orgOnlyResponse = await Client.GetAsync(IdentityUsersPath);
            orgOnlyResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var orgOnlyCount = orgOnlyResponse.GetPaginationTotalCount();

            // OrgAndChild(1100)：可看到 1100 及子组织 1110
            await Auth.LoginAsAsync(orgAndChildName);
            var childResponse = await Client.GetAsync(IdentityUsersPath);
            childResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var childCount = childResponse.GetPaginationTotalCount();

            childCount.Should().BeGreaterThan(orgOnlyCount, "OrgAndChild 应比 OrgOnly 多看子组织用户");
            orgOnlyCount.Should().BeGreaterThan(0, "OrgOnly 至少能看到自己所在组织");
        }

        /// <summary>
        /// 在菜单树 JSON 中递归查找指定 code（含 children）。
        /// </summary>
        private static bool FindNodeCode(JsonElement nodes, string code)
        {
            foreach (var node in nodes.EnumerateArray())
            {
                if (node.TryGetProperty("code", out var codeProp) && codeProp.GetString() == code)
                {
                    return true;
                }

                if (node.TryGetProperty("children", out var children) && children.ValueKind == JsonValueKind.Array)
                {
                    if (FindNodeCode(children, code))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
