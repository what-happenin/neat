using Domain.Dtos.OpenApi;

namespace Contracts.Identity
{
    public interface IAuthenticationManager : IBaseService
    {
        Task<Tokens> LoginAsync(LoginDto loginDto);
        Task<Tokens> PhoneAsync(LoginPhoneDto modelDto);
        Task<Tokens> OAuthAsync(int userId);
        Task<bool> ResetAsync(PasswordResetDto modelDto);
    }
}
