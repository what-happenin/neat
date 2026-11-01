using System.Net;
using System.Net.Http.Json;
using Contracts.Foundation.Config;
using Core.Infrastructure.Serialization;
using Domain.Dtos.Config;
using FluentAssertions;
using IntegrationTests.Data;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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
        [InlineData("ai")]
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

        // AI 配置：即便种子未执行/Config 表缺行，内置默认白名单也应兜底，后台"可选模型"不为空
        [Fact]
        public async Task AiConfig_Get_ShouldReturnBuiltinModelWhitelist()
        {
            await Auth.LoginAsSuperAdminAsync();

            var get = await Client.GetAsync("/api/admin/system/config/ai");
            get.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = await get.Content.ReadAsStringAsync();
            body.Should().Contain("qwen3.8-flash");      // 聊天默认模型
            body.Should().Contain("qwen-vl-max");        // 视觉理解默认模型
            body.Should().Contain("qwen-image-2.1-pro"); // 生图默认模型
        }

        // 实证：库中旧版 Ai JSON（PascalCase、无 vision 键）经项目序列化器反序列化后，chat/image 字段必须保留
        [Fact]
        public void AiConfig_DeserializeLegacyJson_ShouldKeepGroupFields()
        {
            const string legacy = "{\"ChatSettings\":{\"DefaultModel\":\"qwen3.8-flash\",\"Models\":[\"qwen3.8-flash\",\"qwen3.8-max\",\"qwen-vl-max\"]},\"ImageSettings\":{\"DefaultModel\":\"qwen-image-2.1-pro\",\"Models\":[\"qwen-image-2.1-pro\"]},\"StrictModelCheck\":false}";

            var config = legacy.DeserializeJson<AiConfig>();

            config.Should().NotBeNull();
            config!.ChatSettings.DefaultModel.Should().Be("qwen3.8-flash");
            config.ChatSettings.Models.Should().Contain("qwen3.8-flash");
            config.ImageSettings.DefaultModel.Should().Be("qwen-image-2.1-pro");
            config.VisionSettings.DefaultModel.Should().Be("qwen-vl-max"); // 旧 JSON 无该键 → DTO 初始化器兜底
        }

        // 诊断：服务层 GetAsync<AiConfig> 返回值（绕过 HTTP，定位序列化/缓存/EF 哪层出问题）
        [Fact]
        public async Task AiConfig_Diagnostic_ServiceLayerValue()
        {
            // 1) EF 直接读原始 JsonData
            var db = Factory.Services.GetRequiredService<DataAccess.Database.AppDbContext>();
            var row = await db.Set<Domain.Entities.System.SystemConfig>().FirstOrDefaultAsync(x => x.Type == "Ai");
            var raw = row?.JsonData ?? "<null>";
            raw.Should().Contain("ChatSettings", $"EF 读到的原始 JsonData: {raw}");

            // 2) 对原始 JsonData 反序列化
            var cfg = raw.DeserializeJson<AiConfig>();
            var json = cfg!.SerializeJson();
            json.Should().Contain("qwen3.8-flash", $"反序列化结果: {json}");

            // 3) 服务层（缓存 + 仓库）对比：先清缓存键，排除 static 缓存污染
            var cacheService = Factory.Services.GetRequiredService<Core.Infrastructure.Cache.ICacheService>();
            await cacheService.RemoveAsync("SystemConfig:Ai");
            var configService = Factory.Services.GetRequiredService<IConfigService>();
            var svc = await configService.GetAsync<AiConfig>();
            var svcJson = svc.SerializeJson();
            svcJson.Should().Contain("qwen3.8-flash", $"服务层返回: {svcJson}");
        }

        }
}



