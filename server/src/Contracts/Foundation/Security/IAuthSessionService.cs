using Domain.Dtos.Auth;

namespace Contracts.Foundation.Security
{
    /// <summary>
    /// 认证安全服务接口：全局踢出时间戳、在线会话与登录失败计数
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 令牌无状态，登出/禁用/改密后需写踢出时间戳，让旧 access token 立即失效
    /// 2. 会话集合承载"在线设备列表 / 踢出指定设备"
    /// 3. 登录失败计数支撑"连续 N 次锁定 M 分钟"的防爆破策略
    /// </remarks>
    public interface IAuthSessionService
    {
        /// <summary>
        /// 强制用户下线：写全局踢出时间戳、吊销全部会话并清除权限缓存
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="reason">踢出原因（仅用于日志）</param>
        Task KickoutAsync(int userId, string? reason = null);

        /// <summary>
        /// 判断令牌是否已被踢出（比对踢出时间戳与令牌签发时间）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="sessionId">会话标识（令牌 jti）</param>
        /// <param name="issuedAt">令牌签发时间戳（iat，秒）</param>
        /// <returns>true 表示令牌已失效</returns>
        Task<bool> IsTokenRevokedAsync(int userId, string? sessionId, long issuedAt);

        /// <summary>
        /// 登记在线会话（登录成功后调用）
        /// </summary>
        /// <param name="session">会话信息</param>
        /// <param name="expiredTime">会话过期时间</param>
        Task RegisterSessionAsync(AuthSessionDto session, DateTime expiredTime);

        /// <summary>
        /// 查询用户在线会话列表（已过期会话会被顺带清理）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>按登录时间倒序的在线会话</returns>
        Task<List<AuthSessionDto>> GetSessionsAsync(int userId);

        /// <summary>
        /// 查询全部在线会话（管理员视角，跨用户聚合）
        /// 用于「在线用户监控」：枚举会话缓存的全部用户键，合并 + 过滤已过期 + 按登录时间倒序。
        /// </summary>
        /// <returns>全部用户的在线会话列表</returns>
        Task<List<AuthSessionDto>> GetAllSessionsAsync();

        /// <summary>
        /// 踢出指定会话（单设备下线）
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="sessionId">会话标识（令牌 jti）</param>
        /// <returns>是否命中并移除了该会话</returns>
        Task<bool> RevokeSessionAsync(int userId, string sessionId);

        /// <summary>
        /// 吊销用户全部会话并写入会话级吊销标记
        /// </summary>
        /// <param name="userId">用户ID</param>
        Task RemoveSessionsAsync(int userId);

        /// <summary>
        /// 清空用户登录失败计数（解锁账号后调用）
        /// </summary>
        /// <param name="userId">用户ID</param>
        Task ResetLoginFailuresAsync(int userId);

        /// <summary>
        /// 读取当前请求的客户端信息（IP / User-Agent）
        /// </summary>
        /// <returns>客户端信息，无请求上下文时字段为空</returns>
        ClientInfo GetClientInfo();
    }

    /// <summary>
    /// 客户端信息（IP / User-Agent）
    /// </summary>
    public class ClientInfo
    {
        /// <summary>
        /// 客户端 IP
        /// </summary>
        public string? Ip { get; set; }

        /// <summary>
        /// 客户端 User-Agent
        /// </summary>
        public string? UserAgent { get; set; }
    }
}
