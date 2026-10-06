using Domain.Dtos.OpenApi;

namespace Contracts.Platform.Auth
{
    /// <summary>
    /// 令牌服务接口（访问令牌签发、刷新与撤销）
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 归属 Auth 模块：令牌签发属动态认证能力
    /// 2. 签发时写 iat/jti，并登记在线会话，供踢出机制比对
    /// </remarks>
    public interface ITokenService : IBaseService
    {
        /// <summary>
        /// 创建访问令牌
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>访问令牌与刷新令牌</returns>
        Task<Tokens> CreateTokenAsync(int userId);

        /// <summary>
        /// 刷新令牌
        /// </summary>
        /// <param name="refreshToken">刷新令牌</param>
        /// <returns>新的访问令牌与刷新令牌</returns>
        Task<Tokens> GetRefreshTokenAsync(string? refreshToken);

        /// <summary>
        /// 撤销用户的刷新令牌
        /// </summary>
        /// <param name="userId">用户ID</param>
        Task RevokeRefreshTokenAsync(int userId);

        /// <summary>
        /// 创建客户端访问令牌
        /// </summary>
        /// <param name="clientId">客户端ID</param>
        /// <param name="clientSecret">客户端密钥</param>
        /// <returns>返回客户端访问令牌，凭据错误时返回 null</returns>
        Task<TokenResponseDto?> CreateClientTokenAsync(string clientId, string clientSecret);
    }
}
