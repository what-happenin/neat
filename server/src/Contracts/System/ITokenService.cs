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

        /// <summary>
        /// 创建客户端访问令牌
        /// </summary>
        /// <param name="clientId">客户端ID</param>
        /// <param name="clientSecret">客户端密钥</param>
        /// <returns>返回客户端访问令牌</returns>
        Task<TokenResponseDto?> CreateClientTokenAsync(string clientId, string clientSecret);
    }
}
