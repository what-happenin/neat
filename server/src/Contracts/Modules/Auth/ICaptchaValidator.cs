namespace Contracts.Modules.Auth
{
    /// <summary>
    /// 登录验证码校验服务（图形验证码 + 滑块验证码，按「登录设置」形态分流）。
    /// </summary>
    public interface ICaptchaValidator
    {
        /// <summary>
        /// 校验图形验证码。
        /// </summary>
        /// <param name="codeKey">验证码缓存键。</param>
        /// <param name="codeValue">验证码值。</param>
        Task VerifyAsync(string? codeKey, string? codeValue);

        /// <summary>
        /// 校验滑块验证码一次性令牌（登录页拖动通过后签发，随登录提交）。
        /// </summary>
        /// <param name="token">滑块校验通过后下发的令牌。</param>
        Task VerifySlideAsync(string? token);
    }
}