namespace Contracts.Modules.Auth
{
    /// <summary>
    /// 认证工作流：登录、短信登录与三方登录统一入口。
    /// </summary>
    public interface IAuthenticationWorkflow
    {
        /// <summary>
        /// 用户名/邮箱/手机号 + 密码登录。
        /// </summary>
        /// <param name="loginDto">登录参数。</param>
        /// <returns>访问令牌与刷新令牌。</returns>
        Task<Tokens> LoginAsync(LoginDto loginDto);

        /// <summary>
        /// 短信验证码直接登录。
        /// </summary>
        /// <param name="modelDto">手机号与短信验证码。</param>
        /// <returns>访问令牌与刷新令牌。</returns>
        Task<Tokens> PhoneAsync(LoginPhoneDto modelDto);

        /// <summary>
        /// 三方授权登录。
        /// </summary>
        /// <param name="userId">本系统用户ID。</param>
        /// <returns>访问令牌与刷新令牌。</returns>
        Task<Tokens> OAuthAsync(int userId);
    }
}
