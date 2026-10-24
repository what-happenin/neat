using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-实时消息/代码生成器冒烟：合同断言（不依赖 SSE 长连接与真实写盘）。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class SystemToolApiTests : NeatApiTestBase
    {
        public SystemToolApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Realtime_Stats_ShouldReturnOk()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/system/realtime/stats");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Realtime_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            var response = await Client.GetAsync("/api/admin/system/realtime/stats");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task CodeGen_Entities_ShouldReturnEntityList()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/system/code-gen/entities");

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var entities = await response.ReadAsJsonAsync();
            entities.ValueKind.Should().Be(JsonValueKind.Array);
            entities.GetArrayLength().Should().BeGreaterThan(0, "Domain 程序集应能扫描出实体");
        }

        [Fact]
        public async Task CodeGen_WithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.AuditorUser);

            var response = await Client.GetAsync("/api/admin/system/code-gen/entities");

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Upload_WithoutFile_ShouldReturnValidationError()
        {
            await Auth.LoginAsSuperAdminAsync();

            using var content = new MultipartFormDataContent();
            // 空表单体导致 [FromForm] IFormCollection 绑定为空 → ModelState 校验 422
            var response = await Client.PostAsync("/api/admin/system/uploads", content);

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }

        [Fact]
        public async Task Upload_WithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            using var content = new MultipartFormDataContent();
            var response = await Client.PostAsync("/api/admin/system/uploads", content);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Upload_RemoteInvalidUrl_ShouldReturn400()
        {
            await Auth.LoginAsSuperAdminAsync();

            var response = await Client.GetAsync("/api/admin/system/uploads/remote?uri=not-a-http-url");

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
