using System.Net;
using FluentAssertions;
using IntegrationTests.Setup;
using Xunit;

namespace IntegrationTests.Template
{
    /// <summary>
    /// 第三层：模板出口最小冒烟验证。
    /// 不追求完整业务回归，只验证保留域（System/Manager/OAuth/Notification/OpenApi）的最小基础链路
    /// 可用——即「模板不是能编译但一启动就坏」。需要可连通的测试库（同其它集成测试）。
    /// </summary>
    [Trait("Category", "TemplateFence")]
    public class TemplateSmokeTests : NeatApiTestBase
    {
        public TemplateSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task SystemDomain_MinimalChain_ShouldWork()
        {
            // 保留域 System 最小链路：登录（基线账号）→ 组织树
            var token = await Auth.LoginAsSuperAdminAsync();
            token.Should().NotBeNullOrWhiteSpace();

            var tree = await Client.GetAsync("/api/admin/system/sys-org/tree");
            tree.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ProtectedEndpoint_WithoutToken_ShouldReturn401()
        {
            // 鉴权边界依然生效，模板出口不因「最小化」而裸奔
            var response = await Client.GetAsync("/api/admin/system/sys-org/tree");
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}
