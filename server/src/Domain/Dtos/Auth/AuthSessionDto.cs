using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Auth
{
    /// <summary>
    /// 账号安全配置（防爆破 + 会话）
    /// </summary>
    /// <remarks>
    /// 由 IdentitySettings:Lockout 与 IdentitySettings:Security 绑定，阈值与 Identity 内置锁定策略同源
    /// </remarks>
    public class AccountSecurityOptions
    {
        /// <summary>
        /// 连续登录失败锁定阈值（默认 5 次）
        /// </summary>
        [Display(Name = "登录失败锁定阈值")]
        public int MaxFailedAttempts { get; set; } = 5;

        /// <summary>
        /// 锁定时长（分钟，默认 15）
        /// </summary>
        [Display(Name = "锁定时长(分钟)")]
        public int LockMinutes { get; set; } = 15;

        /// <summary>
        /// 单用户最大保留会话数（默认 20，超出后淘汰最早登录的会话）
        /// </summary>
        [Display(Name = "最大会话数")]
        public int MaxSessions { get; set; } = 20;
    }

    /// <summary>
    /// 在线会话（登录设备）信息
    /// </summary>
    public class AuthSessionDto
    {
        /// <summary>
        /// 会话标识（即令牌 jti）
        /// </summary>
        public string SessionId { get; set; } = string.Empty;

        /// <summary>
        /// 用户ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string? RealName { get; set; }

        /// <summary>
        /// 登录 IP
        /// </summary>
        public string? Ip { get; set; }

        /// <summary>
        /// 登录设备（User-Agent）
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// 登录时间
        /// </summary>
        public DateTime LoginTime { get; set; }

        /// <summary>
        /// 会话过期时间
        /// </summary>
        public DateTime ExpiredTime { get; set; }

        /// <summary>
        /// 是否为当前请求所用会话（查询时由服务端标记，不参与缓存）
        /// </summary>
        public bool IsCurrent { get; set; }
    }
}
