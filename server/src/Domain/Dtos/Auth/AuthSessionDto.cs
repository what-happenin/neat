namespace Domain.Dtos.Auth
{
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
