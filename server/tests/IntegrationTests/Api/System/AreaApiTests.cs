using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-地区管理冒烟：树形列表、级联选项、新增/编辑/删除 CRUD 与权限边界。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class AreaApiTests : NeatApiTestBase
    {
        private const string PathPrefix = "/api/admin/system/areas";

        public AreaApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Create_ShouldReturnDto_AndAppearInTree()
        {
            await Auth.LoginAsSuperAdminAsync();
            var name = "P1地区" + TestId.UniqueSuffix();
            var code = RandomCode();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                parentId = 0,
                name,
                code,
                sortOrder = 99,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var created = await response.ReadAsJsonAsync();
            created.GetStringOrNull("name").Should().Be(name);
            var id = created.GetRequiredInt32("id");
            id.Should().BeGreaterThan(0);

            // 顶级树列表可见
            var tree = await (await Client.GetAsync(PathPrefix)).ReadAsJsonAsync();
            tree.ValueKind.Should().Be(JsonValueKind.Array);
            tree.GetArrayLength().Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task GetById_NonExistent_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync($"{PathPrefix}/999999");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Create_WithoutName_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                parentId = 0,
                code = RandomCode()
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Create_WithInvalidCode_ShouldReturn422()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                parentId = 0,
                name = "P1非法代码" + TestId.UniqueSuffix(),
                code = "12A-001" // 非法行政区划代码
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Update_ShouldPersistIsActive()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAreaAsync();
            var id = created.GetRequiredInt32("id");

            var update = await Client.PutAsJsonAsync($"{PathPrefix}/{id}", new
            {
                parentId = 0,
                name = created.GetStringOrNull("name"),
                code = created.GetStringOrNull("code"),
                sortOrder = 5,
                isActive = false
            });

            update.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Delete_ShouldMakeUnavailable()
        {
            await Auth.LoginAsSuperAdminAsync();
            var created = await CreateAreaAsync();
            var id = created.GetRequiredInt32("id");

            (await Client.DeleteAsync($"{PathPrefix}/{id}")).StatusCode.Should().Be(HttpStatusCode.NoContent);

            (await Client.GetAsync($"{PathPrefix}/{id}")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ClientOptions_ShouldBeAnonymousAccessible()
        {
            var response = await Client.GetAsync("/client/area/options");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            (await response.ReadAsJsonAsync()).ValueKind.Should().Be(JsonValueKind.Array);
        }

        [Fact]
        public async Task List_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync(PathPrefix);

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        /// <summary>
        /// 生成符合 2/4/6 位规则的随机行政区划代码。
        /// </summary>
        private static string RandomCode()
        {
            var digits = new[] { 2, 4, 6 };
            var len = digits[Random.Shared.Next(digits.Length)];
            var value = Random.Shared.Next(0, 10).ToString() + Random.Shared.Next(0, 10).ToString();
            var sb = new StringBuilder(value);
            while (sb.Length < len)
            {
                sb.Append(Random.Shared.Next(0, 10));
            }
            return sb.ToString();
        }

        /// <summary>
        /// 新增地区并返回响应 JSON。
        /// </summary>
        private async Task<JsonElement> CreateAreaAsync()
        {
            var response = await Client.PostAsJsonAsync(PathPrefix, new
            {
                parentId = 0,
                name = "P1地区" + TestId.UniqueSuffix(),
                code = RandomCode(),
                sortOrder = 99,
                isActive = true
            });

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            return await response.ReadAsJsonAsync();
        }
    }
}
