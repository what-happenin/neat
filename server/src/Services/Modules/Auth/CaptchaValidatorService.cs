using Contracts.Modules.Auth;
using Core.Exceptions;
using Core.Infrastructure.Cache;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Services.Modules.Auth
{
    /// <summary>
    /// 图形验证码校验服务。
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
        /// 开发/本地/测试环境是否跳过图形验证码校验。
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
