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
    /// System 模块-组织架构 P0 冒烟用例：父子组织创建、节点移动（Path 级联）、组织树查询、删除。
    /// <para>
    /// 组织名在同一父级下唯一（服务端校验），因此名称与编码都追加唯一后缀，
    /// 保证重复运行、以及底座事务隔离未生效造成的残留数据都不会导致用例失败。
    /// </para>
    /// </summary>
    public class OrgApiTests : NeatApiTestBase
    {
        private const string BaseEndpoint = "/api/admin/identity/org";

        /// <summary>
        /// OrgSeeder 播种的「简序科技」（Company 根节点）。
        /// </summary>
        private const long RootCompanyId = 1000;

        /// <summary>
        /// OrgType.Department
        /// </summary>
        private const int Department = 200;

        public OrgApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ParentAndChildOrg_ShouldBuildTreeHierarchyAndPath()
        {
            await Auth.LoginAsSuperAdminAsync();
            var suffix = TestId.UniqueSuffix();
            var parentCode = "p0orgroot" + suffix;
            var childCode = "p0orgkid" + suffix;

            var parent = await CreateOrgAsync("P0冒烟父组织" + suffix, parentCode, RootCompanyId);
            var parentId = parent.GetRequiredInt32("id");
            parent.GetStringOrNull("path").Should().Contain($",{parentId},");

            var child = await CreateOrgAsync("P0冒烟子组织" + suffix, childCode, parentId);
            child.GetRequiredInt32("level").Should().Be(parent.GetRequiredInt32("level") + 1);
            // 子节点 Path 以父节点 Path 为前缀
            child.GetStringOrNull("path").Should().StartWith(parent.GetStringOrNull("path"));

            // 组织树中父子成层级
            var tree = await (await Client.GetAsync("/api/admin/identity/org/tree")).ReadAsJsonAsync();
            var parentNode = FindNode(tree, parentCode);
            parentNode.Should().NotBeNull("新建父组织应出现在组织树中");
            ChildrenContainCode(parentNode, childCode).Should().BeTrue("子组织应挂在父组织的 children 下");
        }

        [Fact]
        public async Task Move_OrgToAnotherParent_ShouldCascadePathAndLevel()
        {
            await Auth.LoginAsSuperAdminAsync();
            var suffix = TestId.UniqueSuffix();
            var movingName = "P0待移动组织" + suffix;
            var movingCode = "p0orgmove" + suffix;

            var moving = await CreateOrgAsync(movingName, movingCode, RootCompanyId);
            var target = await CreateOrgAsync("P0目标父组织" + suffix, "p0orghost" + suffix, RootCompanyId);
            var movingId = moving.GetRequiredInt32("id");
            var targetId = target.GetRequiredInt32("id");

            var response = await Client.PutAsJsonAsync($"/api/admin/identity/org/{movingId}", new
            {
                name = movingName,
                code = movingCode,
                type = Department,
                parentId = targetId,
                isActive = true
            });

            // 更新接口返回 bool 成功标记
            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());

            var moved = await (await Client.GetAsync($"/api/admin/identity/org/{movingId}")).ReadAsJsonAsync();
            moved.GetRequiredInt32("parentId").Should().Be(targetId);
            moved.GetStringOrNull("path").Should().StartWith(target.GetStringOrNull("path"));
        }

        [Fact]
        public async Task Move_OrgUnderOwnDescendant_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();
            var suffix = TestId.UniqueSuffix();
            var parentName = "P0循环父组织" + suffix;
            var parentCode = "p0orgcyc" + suffix;

            var parent = await CreateOrgAsync(parentName, parentCode, RootCompanyId);
            var parentId = parent.GetRequiredInt32("id");
            var child = await CreateOrgAsync("P0循环子组织" + suffix, "p0orgcyckid" + suffix, parentId);
            var childId = child.GetRequiredInt32("id");

            // 把父节点挂到自己的子节点下 → 形成环，应被拒绝
            var response = await Client.PutAsJsonAsync($"/api/admin/identity/org/{parentId}", new
            {
                name = parentName,
                code = parentCode,
                type = Department,
                parentId = childId,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Delete_Org_ShouldRemoveItFromTree()
        {
            await Auth.LoginAsSuperAdminAsync();
            var suffix = TestId.UniqueSuffix();
            var code = "p0orgdel" + suffix;
            var created = await CreateOrgAsync("P0待删组织" + suffix, code, RootCompanyId);
            var id = created.GetRequiredInt32("id");

            var response = await Client.DeleteAsync($"/api/admin/identity/org/{id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var tree = await (await Client.GetAsync("/api/admin/identity/org/tree")).ReadAsJsonAsync();
            FindNode(tree, code).Should().BeNull("已删除组织不应再出现在组织树中");
        }

        [Fact]
        public async Task GetOptions_ShouldReturnTreeOptionsWithHasMoreFlag()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/identity/org/options?limit=10");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var options = await response.ReadAsJsonAsync();
            options.TryGetProperty("items", out var items).Should().BeTrue();
            items.ValueKind.Should().Be(JsonValueKind.Array);
            options.TryGetProperty("hasMore", out _).Should().BeTrue();
        }

        [Fact]
        public async Task Create_Org_WithoutName_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync("/api/admin/identity/org", new
            {
                code = "p0orgnoname" + TestId.UniqueSuffix(),
                type = Department,
                parentId = RootCompanyId
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task GetTree_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            (await Client.GetAsync("/api/admin/identity/org/tree")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Patch_OrgSortOrder_ShouldPersist()
        {
            await Auth.LoginAsSuperAdminAsync();
            var suffix = TestId.UniqueSuffix();
            var created = await CreateOrgAsync("P0补丁组织" + suffix, "p0orgpatch" + suffix, RootCompanyId);
            var id = created.GetRequiredInt32("id");

            var response = await Client.PatchJsonPatchAsync($"/api/admin/identity/org/{id}", new[]
            {
                new { op = "replace", path = "/sortOrder", value = 42 }
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var detail = await (await Client.GetAsync($"/api/admin/identity/org/{id}")).ReadAsJsonAsync();
            detail.GetRequiredInt32("sortOrder").Should().Be(42);
        }

        /// <summary>
        /// 创建组织并返回响应实体 JSON（断言 200）。
        /// </summary>
        private async Task<JsonElement> CreateOrgAsync(string name, string code, long parentId)
        {
            var response = await Client.PostAsJsonAsync("/api/admin/identity/org", new
            {
                name,
                code,
                type = Department,
                parentId,
                sortOrder = 10,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }

        /// <summary>
        /// 在组织树中递归查找指定 Code 的节点。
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





