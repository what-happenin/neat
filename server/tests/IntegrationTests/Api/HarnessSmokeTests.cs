using System.Net;
using FluentAssertions;
using IntegrationTests.Setup;

namespace IntegrationTests.Api
{
    /// <summary>
    /// 测试底座自检：验证"宿主启动 + 真实库迁移/种子 + 登录鉴权 + 每测试事务回滚"最小闭环可用。
    /// <para>运行需要可连通的测试库：设置环境变量 <c>NEAT_TEST_DB</c>（如 docker-compose 的 neat-sqlserver），
    /// 或本地 LocalDB 的 <c>Neat_Test</c> 库。编译不依赖数据库。</para>
    /// </summary>
    [Trait("Category", "Smoke")]
    public class HarnessSmokeTests : NeatApiTestBase
    {
        public HarnessSmokeTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task Login_AsSuperAdmin_ShouldReturnToken_AndAccessProtectedEndpoint()
        {
            // 登录（注入验证码 → TestAuth.LoginPath）成功，即证明宿主 + 真实库 + 鉴权链路可用
            var token = await Auth.LoginAsSuperAdminAsync();
            token.Should().NotBeNullOrWhiteSpace();

            // 带 token 访问受保护的组织树接口，应 200
            var response = await Client.GetAsync("/api/admin/identity/org/tree");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task AccessProtectedEndpoint_WithoutToken_ShouldReturn401()
        {
            // 未登录访问受保护接口应 401（禁止跳登录页，直接返回 401）
            var response = await Client.GetAsync("/api/admin/identity/org/tree");
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }
}




