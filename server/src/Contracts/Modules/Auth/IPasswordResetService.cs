namespace Contracts.Modules.Auth
{
    /// <summary>
    /// 验证码重置密码服务。
    /// </summary>
    public interface IPasswordResetService
    {
        /// <summary>
        /// 通过手机或邮箱验证码重置密码。
        /// </summary>
        /// <param name="modelDto">重置参数。</param>
        /// <returns>是否重置成功。</returns>
        Task<bool> ResetAsync(PasswordResetDto modelDto);
    }
}
