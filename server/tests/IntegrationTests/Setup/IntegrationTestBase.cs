using System.Diagnostics.CodeAnalysis;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 集成测试基类
    /// 提供 HttpClient 和 Factory 的基础封装
    /// </summary>
    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields",
        Justification = "测试基类以 protected readonly 字段形式向派生测试暴露 HttpClient/Factory。")]
    public class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        protected readonly HttpClient _client;
        protected readonly CustomWebApplicationFactory<Program> _factory;

        public IntegrationTestBase(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }
    }
}


