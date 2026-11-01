using System.Net;
using System.Net.Http.Json;
using Domain.Dtos.Login;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;
using Core.Infrastructure.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-验证码链路冒烟：图形码签发（Key + base64 PNG）、正确校验放行、
    /// 错误校验拒绝、连续错误锁定。覆盖 <c>VerifyCodeController</c>。
    /// </summary>
    [Trait("Category", "Smoke")]
    public class VerifyCodeApiTests : NeatApiTestBase
    {
        /// <summary>
        /// 验证码路由前缀。
        /// </summary>
        private const string VerifyCodePath = "/api/admin/system/verify-codes";

        public VerifyCodeApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetCode_ShouldReturnKeyAndBase64Image()
        {
            var response = await Client.GetAsync(VerifyCodePath);

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var json = await response.ReadAsJsonAsync();
            json.GetStringOrNull("key").Should().NotBeNullOrWhiteSpace();
            json.GetStringOrNull("data").Should().NotBeNullOrWhiteSpace();
            json.GetStringOrNull("data").Should().StartWith("data:image/png;base64,");
        }

        [Fact]
        public async Task ValidateCode_WithCorrectValue_ShouldReturn204()
        {
            var cache = GetService<ICacheService>();
            var key = Guid.NewGuid().ToString("N");
            await cache.SetAsync(key, "8888", TimeSpan.FromMinutes(5));

            var response = await Client.PostAsJsonAsync(VerifyCodePath, new VerifyCode
            {
                CodeKey = key,
                CodeValue = "8888"
            });

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ValidateCode_WithWrongValue_ShouldReturn400()
        {
            var cache = GetService<ICacheService>();
            var key = Guid.NewGuid().ToString("N");
            await cache.SetAsync(key, "8888", TimeSpan.FromMinutes(5));

            var response = await Client.PostAsJsonAsync(VerifyCodePath, new VerifyCode
            {
                CodeKey = key,
                CodeValue = "0000"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await response.ReadAsJsonAsync()).GetStringOrNull("message").Should().Contain("验证码");
        }

        [Fact]
        public async Task ValidateCode_WithExpiredKey_ShouldReturn400()
        {
            var response = await Client.PostAsJsonAsync(VerifyCodePath, new VerifyCode
            {
                CodeKey = "not-exist-key-" + Guid.NewGuid().ToString("N"),
                CodeValue = "8888"
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ValidateCode_WithRepeatedFails_ShouldLockAndRequireNewCode()
        {
            var cache = GetService<ICacheService>();
            var key = Guid.NewGuid().ToString("N");
            await cache.SetAsync(key, "8888", TimeSpan.FromMinutes(5));

            // 同一 key 连续错 5 次：锁定并吊销该验证码（服务端按 RemoteIpAddress+key 计次）
            for (var i = 0; i < 5; i++)
            {
                var fail = await Client.PostAsJsonAsync(VerifyCodePath, new VerifyCode
                {
                    CodeKey = key,
                    CodeValue = "0000"
                });
                fail.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            }

            // 锁定期内提交正确值仍被拒绝（第 5 次失败已吊销该验证码 key，服务端给出业务提示）
            var locked = await Client.PostAsJsonAsync(VerifyCodePath, new VerifyCode
            {
                CodeKey = key,
                CodeValue = "8888"
            });
            locked.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await locked.ReadAsJsonAsync()).GetStringOrNull("message").Should().NotBeNullOrWhiteSpace();
        }
    }
}
