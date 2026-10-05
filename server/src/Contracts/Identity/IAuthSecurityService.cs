using Domain.Dtos.Identity;

namespace Contracts.Identity
{
    /// <summary>
    /// 认证安全服务：全局踢出时间戳、会话（在线设备）管理、登录失败计数
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 解决 JWT 无状态导致的"登出后 access token 仍有效"问题
    /// 2. 所有写操作都应落在缓存层，鉴权链路只读
    /// </remarks>
    public interface IAuthSecurityService : IBaseService
    {
        /// <summary>
        /// 全局踢出指定用户：写入踢出时间戳、清空会话与权限缓存。
        /// 早于该时间戳签发的令牌将被鉴权链路判定为失效。
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="reason">踢出原因（仅用于日志排查）</param>
        Task KickoutAsync(int userId, string? reason = null);

        /// <summary>
        /// 判断令牌是否已被吊销（用户级踢出时间戳 + 会话级吊销标记）
        /// </summary>
        /// <param name="userId">令牌所属用户ID</param>
        /// <param name="sessionId">令牌 jti（会话标识）</param>
        /// <param name="issuedAt">令牌签发时间（Unix 秒）</param>
        Task<bool> IsTokenRevokedAsync(int userId, string? sessionId, long issuedAt);

        /// <summary>
        /// 登记一次在线会话（登录/刷新令牌成功时调用）
        /// </summary>
        Task RegisterSessionAsync(AuthSessionDto session, DateTime expiredTime);

        /// <summary>
        /// 查询用户的在线会话列表（已剔除过期项）
        /// </summary>
        Task<List<AuthSessionDto>> GetSessionsAsync(int userId);

        /// <summary>
        /// 踢出指定会话（单设备下线）
        /// </summary>
        Task<bool> RevokeSessionAsync(int userId, string sessionId);

        /// <summary>
        /// 清空用户的全部会话
        /// </summary>
        Task RemoveSessionsAsync(int userId);

        /// <summary>
        /// 清除用户的登录失败计数（解锁账号时调用）
        /// </summary>
        Task ResetLoginFailuresAsync(int userId);

        /// <summary>
        /// 记录当前请求的客户端信息（IP / User-Agent）到会话与日志上下文
        /// </summary>
        ClientInfo GetClientInfo();
    }

    /// <summary>
    /// 客户端信息（IP / User-Agent）
    /// </summary>
    public class ClientInfo
    {
        /// <summary>客户端 IP</summary>
        public string? Ip { get; set; }

        /// <summary>客户端 User-Agent</summary>
        public string? UserAgent { get; set; }
    }
}
