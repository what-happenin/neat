namespace Domain.Dtos.System
{
    /// <summary>
    /// 登录方式枚举值
    /// </summary>
    public static class LoginTypes
    {
        /// <summary>
        /// 用户名/邮箱/手机号 + 密码
        /// </summary>
        public const int Password = 1;

        /// <summary>
        /// 短信验证码
        /// </summary>
        public const int Sms = 2;

        /// <summary>
        /// 三方授权换令牌
        /// </summary>
        public const int OAuth = 3;

        /// <summary>
        /// 刷新令牌
        /// </summary>
        public const int Refresh = 4;
    }

    /// <summary>
    /// 登录审计日志
    /// </summary>
    public class LoginLogDto
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 用户ID（登录失败且账号不存在时为 0）
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 登录标识（用户名/手机号/邮箱等输入值）
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 登录方式：1 密码 2 短信 3 三方授权 4 令牌刷新
        /// </summary>
        public int LoginType { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string? FailReason { get; set; }

        /// <summary>
        /// 登录 IP
        /// </summary>
        public string? Ip { get; set; }

        /// <summary>
        /// 登录设备（User-Agent）
        /// </summary>
        public string? UserAgent { get; set; }

        /// <summary>
        /// 操作系统（从 User-Agent 解析，旧记录为空）
        /// </summary>
        public string? OperatingSystem { get; set; }

        /// <summary>
        /// 浏览器（与首页"浏览器分布"统计同口径）
        /// </summary>
        public string? Browser { get; set; }

        /// <summary>
        /// 登录时间
        /// </summary>
        public DateTime LoginTime { get; set; }
    }
}
