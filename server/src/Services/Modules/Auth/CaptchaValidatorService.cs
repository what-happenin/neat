using Contracts.Modules.Auth;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 登录验证码校验服务（图形验证码 + 滑块验证码）。
    /// </summary>
    public class CaptchaValidatorService(
        IConfiguration configuration,
        IWebHostEnvironment env,
        ICacheService cacheService,
        ITextProvider textProvider) : ICaptchaValidator
    {
        private readonly IConfiguration _configuration = configuration;
        private readonly IWebHostEnvironment _env = env;
        private readonly ICacheService _cacheService = cacheService;
        private readonly ITextProvider _textProvider = textProvider;

        /// <summary>
        /// 滑块通过令牌缓存键前缀（与图形验证码共同收敛在 ICacheService 一处维护）。
        /// </summary>
        public const string SlidePassKeyPrefix = "captcha:slide:pass:";

        /// <summary>
        /// 滑块通过令牌有效期（与图形验证码 120 秒口径一致）。
        /// </summary>
        public static readonly TimeSpan SlidePassExpiry = TimeSpan.FromSeconds(120);

        /// <summary>
        /// 校验图形验证码（开发/本地/测试环境可跳过）。
        /// </summary>
        /// <param name="codeKey">验证码缓存键。</param>
        /// <param name="codeValue">验证码值。</param>
        public async Task VerifyAsync(string? codeKey, string? codeValue)
        {
            if (IsVerificationBypassed())
            {
                return;
            }

            var code = await _cacheService.GetAsync<string>(codeKey ?? string.Empty)
                ?? throw new ResponseException(_textProvider.Get("Auth.Captcha.Expired"));

            if (!string.Equals(code, codeValue, StringComparison.OrdinalIgnoreCase))
            {
                throw new ResponseException(_textProvider.Get("Auth.Captcha.Invalid"));
            }

            await _cacheService.RemoveAsync(codeKey ?? string.Empty);
        }

        /// <summary>
        /// 校验滑块验证码一次性令牌（拖动通过后签发；通过即删除，防重放）。
        /// </summary>
        /// <param name="token">滑块校验通过后下发的令牌。</param>
        public async Task VerifySlideAsync(string? token)
        {
            if (IsVerificationBypassed())
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ResponseException(_textProvider.Get("Auth.Captcha.SlideRequired"));
            }

            var cacheKey = $"{SlidePassKeyPrefix}{token}";
            if (await _cacheService.GetAsync<string>(cacheKey) == null)
            {
                throw new ResponseException(_textProvider.Get("Auth.Captcha.SlideExpired"));
            }

            // 验后即删：一次性令牌不允许重复使用
            await _cacheService.RemoveAsync(cacheKey);
        }

        /// <summary>
        /// 开发/本地/测试环境是否跳过登录验证码校验。
        /// </summary>
        /// <returns>是否跳过。</returns>
        private bool IsVerificationBypassed()
        {
            var bypass = _configuration.GetValue<bool?>("SecuritySettings:BypassVerificationCode");
            if (bypass.HasValue)
            {
                return bypass.Value;
            }

            return _env.IsDevelopment() || _env.IsEnvironment("Local") || _env.IsEnvironment("Test");
        }
    }
}