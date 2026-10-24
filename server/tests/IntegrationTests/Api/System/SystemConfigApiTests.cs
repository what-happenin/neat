using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-配置 P0 冒烟用例：全局配置读写与缓存刷新、鉴权边界。
    /// </summary>
    public class SystemConfigApiTests : NeatApiTestBase
    {
        public SystemConfigApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        #region (SiteBaseConfig)
        [Fact]
        public async Task SiteBaseConfig_SaveThenGet_ShouldRoundTripAndRefreshCache()
        {
            await Auth.LoginAsSuperAdminAsync();

            // 先读一次，让配置进入缓存
            (await Client.GetAsync("/api/admin/system/config/site-base")).StatusCode.Should().Be(HttpStatusCode.OK);

            var webName = "P0冒烟站点" + TestId.UniqueSuffix();
            var save = await Client.PostAsJsonAsync("/api/admin/system/config/site-base", new
            {
                webName,
                webUrl = "https://p0-smoke.neat.test",
                webVersion = "P0 0.0.1"
            });
            save.StatusCode.Should().Be(HttpStatusCode.OK);

            // 写入后缓存应被失效，再次读取必须拿到新值（否则说明缓存未刷新）
            var latest = await (await Client.GetAsync("/api/admin/system/config/site-base")).ReadAsJsonAsync();
            latest.GetStringOrNull("webName").Should().Be(webName);
            latest.GetStringOrNull("webUrl").Should().Be("https://p0-smoke.neat.test");
        }

        [Fact]
        public async Task SiteBaseConfig_SaveWithoutPermission_ShouldReturn403()
        {
            await Auth.LoginAsAsync(TestAuth.OperatorUser);

            var response = await Client.PostAsJsonAsync("/api/admin/system/config/site-base", new
            {
                webName = "越权写入",
                webUrl = "https://forbidden.neat.test",
                webVersion = "x"
            });

            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task SiteBaseConfig_GetWithoutToken_ShouldReturn401()
        {
            Client.DefaultRequestHeaders.Authorization = null;

            (await Client.GetAsync("/api/admin/system/config/site-base")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        // 说明：原「站点(Site)」域已随控制器分域重构整体删除（无对应控制器/服务），
        // 相关 Sites_* 用例（CRUD/权限/批量）一并移除；站点基础信息读取仍由 site-base 配置用例覆盖。
        #endregion

        [Theory]
        [InlineData("storage")]
        [InlineData("account")]
        public async Task ConfigSections_GetThenSave_ShouldRoundTrip(string section)
        {
            await Auth.LoginAsSuperAdminAsync();

            var get = await Client.GetAsync($"/api/admin/system/config/{section}");
            get.StatusCode.Should().Be(HttpStatusCode.OK);

            // 用 GET 的响应体原样回写，覆盖各配置段的读取与保存链路（不触发任何第三方调用）
            var current = await get.ReadAsJsonAsync();
            var save = await Client.PostAsJsonAsync($"/api/admin/system/config/{section}", current);
            save.StatusCode.Should().Be(HttpStatusCode.OK, await save.Content.ReadAsStringAsync());

            var reload = await Client.GetAsync($"/api/admin/system/config/{section}");
            reload.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task EmailConfig_SaveWithRequiredFields_ShouldRoundTrip()
        {
            await Auth.LoginAsSuperAdminAsync();

            // email 配置段邮箱必填字段（EmailSmtp/EmailFrom）未配置时回写会触发模型校验 422；
            // 这里提供合法值验证"读取 → 写入 → 回读"闭环。
            var save = await Client.PostAsJsonAsync("/api/admin/system/config/email", new
            {
                emailSmtp = "smtp.neat.test",
                emailPort = 465,
                emailSSL = 1,
                emailUserName = "p1mail@neat.test",
                emailFrom = "p1mail@neat.test",
                emailNickname = "Neat 通知"
            });
            save.StatusCode.Should().Be(HttpStatusCode.OK, await save.Content.ReadAsStringAsync());

            var reload = await Client.GetAsync("/api/admin/system/config/email");
            reload.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}



