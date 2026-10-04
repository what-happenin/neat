using Domain.Dtos.OpenApi;

namespace Contracts
{
    /// <summary>
    /// Token服务接口
    /// </summary>
    public interface ITokenService : IBaseService
    {
        /// <summary>
        /// 创建访问令牌
        /// </summary>
        Task<Tokens> CreateTokenAsync(int userId);

        /// <summary>
        /// 刷新token
        /// </summary>
        Task<Tokens> GetRefreshTokenAsync(string? refreshToken);

        /// <summary>
        /// 撤销用户的RefreshToken
        /// </summary>
        Task RevokeRefreshTokenAsync(int userId);

        Task<TokenResponseDto?> CreateClientTokenAsync(string clientId, string clientSecret);
    }
}
