using Domain.Dtos.OpenApi;

namespace Contracts.Identity
{
    /// <summary>
    /// 身份认证服务接口（登录、令牌、三方授权、密码重置统一入口）
    /// </summary>
    public interface IAuthService : IBaseService
    {
        /// <summary>用户名/邮箱/手机号 + 密码登录，校验验证码后颁发访问令牌</summary>
        Task<Tokens> LoginAsync(LoginDto loginDto);

        /// <summary>短信验证码直接登录并颁发访问令牌</summary>
        Task<Tokens> PhoneAsync(LoginPhoneDto modelDto);

        /// <summary>三方授权回调换取令牌：按外部平台的用户标识签发本系统令牌</summary>
        Task<Tokens> OAuthAsync(int userId);

        /// <summary>通过手机或邮箱验证码重设登录密码</summary>
        Task<bool> ResetAsync(PasswordResetDto modelDto);
    }
}