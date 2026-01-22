using Xunit;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Testing;

namespace IntegrationTests.Setup
{
    /// <summary>
    /// 集成测试基类
    /// 提供 HttpClient 和 Factory 的基础封装
    /// </summary>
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
