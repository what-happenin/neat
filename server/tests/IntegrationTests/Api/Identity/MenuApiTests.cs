using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.Identity
{
    /// <summary>
    /// Manager 模块-菜单 P0 冒烟用例：菜单 CRUD、树形层级、排序、校验与鉴权边界。
    /// </summary>
    public class MenuApiTests : NeatApiTestBase
    {
        public MenuApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ParentAndChildMenu_ShouldAppearInTreeHierarchy()
        {
            await Auth.LoginAsSuperAdminAsync();
            var parentCode = NewCode("p0menuroot");
            var childCode = NewCode("p0menukid");

            var parent = await CreateMenuAsync(parentCode, "P0 冒烟父菜单", parentId: 0);
            var parentId = parent.GetRequiredInt32("id");

            var child = await CreateMenuAsync(childCode, "P0 冒烟子菜单", parentId: parentId);
            child.GetRequiredInt32("parentId").Should().Be(parentId);

            // 树形查询：父子节点在返回的树中形成层级
            var tree = await (await Client.GetAsync("/api/admin/identity/menus")).ReadAsJsonAsync();
            tree.ValueKind.Should().Be(JsonValueKind.Array);

            var parentNode = FindNode(tree, parentCode);
            parentNode.Should().NotBeNull("新建的父菜单应出现在菜单树中");
            ChildrenContainCode(parentNode, childCode).Should().BeTrue("子菜单应挂在父菜单的 children 下");
        }

        [Fact]
        public async Task Update_MenuSortOrder_ShouldPersist()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = NewCode("p0menusort");
            var created = await CreateMenuAsync(code, "P0 排序菜单", parentId: 0);
            var id = created.GetRequiredInt32("id");

            var response = await Client.PutAsJsonAsync($"/api/admin/identity/menus/{id}", new
            {
                parentId = 0,
                code,
                name = "P0 排序菜单",
                sortOrder = 7,
                isActive = true,
                isSystem = false
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await (await Client.GetAsync($"/api/admin/identity/menus/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("sortOrder").Should().Be(7);
        }

        [Fact]
        public async Task Delete_Menu_ShouldMakeItUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = NewCode("p0menudel");
            var created = await CreateMenuAsync(code, "P0 待删菜单", parentId: 0);
            var id = created.GetRequiredInt32("id");

            var response = await Client.DeleteAsync($"/api/admin/identity/menus/{id}");
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var detail = await Client.GetAsync($"/api/admin/identity/menus/{id}");
            detail.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Create_Menu_WithDuplicateCode_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = NewCode("p0menudup");
            await CreateMenuAsync(code, "P0 重复标识菜单", parentId: 0);

            var response = await Client.PostAsJsonAsync("/api/admin/identity/menus", new
            {
                parentId = 0,
                code,
                name = "P0 重复标识菜单",
                sortOrder = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Create_Menu_WithoutName_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync("/api/admin/identity/menus", new
            {
                parentId = 0,
                code = NewCode("p0menunoname"),
                sortOrder = 0
            });

            // [Required] 未通过 → [ApiController] 自动校验失败返回 422
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Create_Menu_WithInvalidPermissionFormat_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync("/api/admin/identity/menus", new
            {
                parentId = 0,
                code = NewCode("p0menuperm"),
                name = "P0 非法权限菜单",
                // 权限标识只允许小写字母/数字/下划线/冒号
                permission = "System.User.View",
                sortOrder = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Create_Menu_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.PostAsJsonAsync("/api/admin/identity/menus", new
            {
                parentId = 0,
                code = NewCode("p0menu403"),
                name = "P0 越权菜单",
                sortOrder = 0
            });

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Patch_MenuSortOrder_And_DeleteByIds_ShouldWork()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = NewCode("p0menupatch");
            var created = await CreateMenuAsync(code, "P0 补丁菜单", parentId: 0);
            var id = created.GetRequiredInt32("id");

            var patch = await Client.PatchJsonPatchAsync($"/api/admin/identity/menus/{id}", new[]
            {
                new { op = "replace", path = "/sortOrder", value = 11 }
            });
            patch.StatusCode.Should().Be(HttpStatusCode.OK);

            var detail = await (await Client.GetAsync($"/api/admin/identity/menus/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("sortOrder").Should().Be(11);

            // 批量删除（Ids 为逗号分隔字符串）
            var delete = await Client.DeleteAsync($"/api/admin/identity/menus?Ids={id}");
            delete.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Update_Menu_AllFields_ShouldPersist_RoundTrip()
        {
            await Auth.LoginAsSuperAdminAsync();
            var code = NewCode("p0menuM1");
            var created = await CreateMenuAsync(code, "M1 全字段菜单", parentId: 0);
            var id = created.GetRequiredInt32("id");

            // M1：PUT 提交全部字段（含曾静默丢弃的 Redirect/IsKeepAlive/IsAffix/Badge/IsHidden/ChannelId）
            var put = await Client.PutAsJsonAsync($"/api/admin/identity/menus/{id}", new
            {
                parentId = 0,
                code,
                name = "M1 全字段菜单",
                icon = "Star",
                linkUrl = "/link",
                component = "home/index.vue",
                routerPath = "/m1",
                redirect = "/redirect-target",
                permission = "identity:menu:view",
                isKeepAlive = false,
                isAffix = true,
                badge = "NEW",
                isHidden = true,
                channelId = 9,
                sortOrder = 3,
                isActive = true,
                isSystem = false,
                resource = "view,edit",
            });
            put.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // GET 回来逐字段断言（往返一致）
            var detail = await (await Client.GetAsync($"/api/admin/identity/menus/{id}")).ReadAsJsonAsync();
            detail.GetStringOrNull("redirect").Should().Be("/redirect-target");
            detail.GetBoolOrDefault("isKeepAlive").Should().BeFalse();
            detail.GetBoolOrDefault("isAffix").Should().BeTrue();
            detail.GetStringOrNull("badge").Should().Be("NEW");
            detail.GetBoolOrDefault("isHidden").Should().BeTrue();
            detail.GetRequiredInt32("channelId").Should().Be(9);
            detail.GetStringOrNull("resource").Should().Be("view,edit");
        }

        /// <summary>
        /// 生成唯一菜单标识（Code 与 Name 均需唯一且 ≤50/100 字符）。
        /// </summary>
        private static string NewCode(string prefix)
        {
            return prefix + TestId.UniqueSuffix();
        }

        /// <summary>
        /// 新增菜单并返回响应 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> CreateMenuAsync(string code, string name, int parentId)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/menus", new
            {
                parentId,
                code,
                name,
                sortOrder = 0,
                isActive = true,
                isSystem = false
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }

        /// <summary>
        /// 在菜单树中递归查找指定 Code 的节点。
        /// </summary>
        private static JsonElement? FindNode(JsonElement nodes, string code)
        {
            foreach (var node in nodes.EnumerateArray())
            {
                if (node.GetStringOrNull("code") == code)
                {
                    return node;
                }

                if (node.TryGetProperty("children", out var children) && children.ValueKind == JsonValueKind.Array)
                {
                    var found = FindNode(children, code);
                    if (found.HasValue)
                    {
                        return found;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 判断节点的 children 中是否存在指定 Code。
        /// </summary>
        private static bool ChildrenContainCode(JsonElement? node, string code)
        {
            if (node is not { } value
                || !value.TryGetProperty("children", out var children)
                || children.ValueKind != JsonValueKind.Array)
            {
                return false;
            }

            return children.EnumerateArray().Any(x => x.GetStringOrNull("code") == code);
        }
    }
}



