using Domain.Dtos.OpenApi;

namespace Contracts.Identity
{
    /// <summary>
    /// 身份认证服务接口（登录、令牌、三方授权、密码重置统一入口）
    /// </summary>
    public interface IAuthService : IBaseService
    {
        Task<Tokens> LoginAsync(LoginDto loginDto);
        Task<Tokens> PhoneAsync(LoginPhoneDto modelDto);
        Task<Tokens> OAuthAsync(int userId);
        Task<bool> ResetAsync(PasswordResetDto modelDto);
    }
}