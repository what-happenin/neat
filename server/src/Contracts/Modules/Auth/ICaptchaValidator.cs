namespace Contracts.Modules.Auth
{
    /// <summary>
    /// 图形验证码校验服务。
    /// </summary>
    public interface ICaptchaValidator
    {
        /// <summary>
        /// 校验图形验证码。
        /// </summary>
        /// <param name="codeKey">验证码缓存键。</param>
        /// <param name="codeValue">验证码值。</param>
        Task VerifyAsync(string? codeKey, string? codeValue);
    }
}
