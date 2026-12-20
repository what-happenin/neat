using System.Net;
using System.Net.Http.Json;
using Domain.Dtos.Login;
using FluentAssertions;
using IntegrationTests.Helpers;
using IntegrationTests.Setup;

namespace IntegrationTests.Api.System
{
    /// <summary>
    /// System 模块-滑块验证码链路冒烟（LazySlideCaptcha）：题面签发、无效/空轨迹拒绝、
    /// 失败计数锁定。覆盖 <c>VerifyCodeController</c> 的 slide 端点。
    /// </summary>
    /// <remarks>
    /// 滑块轨迹校验依赖库内部存储的缺口位置，测试无法预知正确落点；
    /// 且测试宿主运行于 Local 环境，登录时验证码校验按设计豁免（见 AuthLoginSmokeTests），
    /// 故这里只覆盖不受豁免影响的 HTTP 契约面：题面返回结构、非法题面/轨迹拒绝、失败计数锁定。
    /// 生产环境的登录态令牌防重放由「验后即删」逻辑保证（CaptchaValidatorService.VerifySlideAsync）。
    /// </remarks>
    [Trait("Category", "Smoke")]
    public class VerifyCodeSlideApiTests : NeatApiTestBase
    {
        private const string SlidePath = "/api/admin/system/verify-codes/slide";
        private const string SlideCheckPath = "/api/admin/system/verify-codes/slide/check";

        public VerifyCodeSlideApiTests(NeatTestFactory factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetSlide_ShouldReturnIdAndTwoBase64Images()
        {
            var response = await Client.GetAsync(SlidePath);

            response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
            var json = await response.ReadAsJsonAsync();
            json.GetStringOrNull("id").Should().NotBeNullOrWhiteSpace();
            json.GetStringOrNull("backgroundImage").Should().StartWith("data:image/png;base64,");
            json.GetStringOrNull("sliderImage").Should().StartWith("data:image/png;base64,");
        }

        [Fact]
        public async Task CheckSlide_WithUnknownId_ShouldReturn400()
        {
            var response = await Client.PostAsJsonAsync(SlideCheckPath, new SlideCheckRequest
            {
                Id = "not-exist-" + Guid.NewGuid().ToString("N"),
                BackgroundImageWidth = 340,
                BackgroundImageHeight = 212,
                SliderImageWidth = 42,
                SliderImageHeight = 42,
                StartTime = DateTime.Now.AddSeconds(-5),
                EndTime = DateTime.Now,
                Tracks = [new SlideTrackPoint { X = 150, Y = 0, T = 500 }],
            });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task CheckSlide_WithEmptyTracks_ShouldReturn400()
        {
            var generator = await Client.GetAsync(SlidePath);
            var challenge = await generator.ReadAsJsonAsync();
            var id = challenge.GetStringOrNull("id");

            var response = await Client.PostAsJsonAsync(SlideCheckPath, new SlideCheckRequest
            {
                Id = id,
                BackgroundImageWidth = 340,
                BackgroundImageHeight = 212,
                SliderImageWidth = 42,
                SliderImageHeight = 42,
                StartTime = DateTime.Now.AddSeconds(-5),
                EndTime = DateTime.Now,
                Tracks = [],
            });

            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity, await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task CheckSlide_RepeatedFails_ShouldLock()
        {
            var messages = new List<string>();
            // 同一客户端连续失败达到 5 次：触发锁定提示（服务端按 RemoteIpAddress 计次，命中后删除计数键）;
            // 测试共享同一 HTTP 客户端（同 IP），失败计数可能被本类前序用例累积，故断言"循环期间出现过锁定提示"。
            for (var i = 1; i <= 5; i++)
            {
                var response = await Client.PostAsJsonAsync(SlideCheckPath, new SlideCheckRequest
                {
                    Id = "fake-" + Guid.NewGuid().ToString("N"),
                    BackgroundImageWidth = 340,
                    BackgroundImageHeight = 212,
                    SliderImageWidth = 42,
                    SliderImageHeight = 42,
                    StartTime = DateTime.Now.AddSeconds(-5),
                    EndTime = DateTime.Now,
                    Tracks = [new SlideTrackPoint { X = 150, Y = 0, T = 500 }],
                });
                response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
                messages.Add((await response.ReadAsJsonAsync()).GetStringOrNull("message") ?? string.Empty);
            }

            // 5 次连续失败内必然出现锁定提示（错误次数过多）
            messages.Should().Contain(m => m.Contains("错误次数过多") || m.Contains("Too many"));
        }
    }
}