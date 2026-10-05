using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Identity
{
    /// <summary>
    /// 用户（教师）简化注册 DTO：仅用户名+密码
    /// </summary>
    public class UserRegisterDto
    {
        [Required]
        [MaxLength(128)]
        public string UserName { get; set; } = default;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "密码长度不能少于8位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$", ErrorMessage = "密码需包含大写、小写、数字和符号，且长度≥8")]
        public string Password { get; set; } = default;
    }

    /// <summary>
    /// 通过邮箱发起找回密码
    /// </summary>
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default;
    }

    /// <summary>
    /// 通过邮箱Token重置密码
    /// </summary>
    public class ResetPasswordByEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default;

        [Required]
        public string Token { get; set; } = default;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "密码长度不能少于8位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$", ErrorMessage = "密码需包含大写、小写、数字和符号，且长度≥8")]
        public string NewPassword { get; set; } = default;
    }

    /// <summary>
    /// 账号安全配置（防爆破 + 会话）——由 IdentitySettings:Lockout / IdentitySettings:Security 绑定
    /// </summary>
    public class AccountSecurityOptions
    {
        /// <summary>连续登录失败锁定阈值（默认 5 次）</summary>
        [Display(Name = "登录失败锁定阈值")]
        public int MaxFailedAttempts { get; set; } = 5;

        /// <summary>锁定时长（分钟，默认 15）</summary>
        [Display(Name = "锁定时长(分钟)")]
        public int LockMinutes { get; set; } = 15;

        /// <summary>单用户最大保留会话数（默认 20，超出后淘汰最早登录的会话）</summary>
        [Display(Name = "最大会话数")]
        public int MaxSessions { get; set; } = 20;
    }

    /// <summary>
    /// 在线会话（登录设备）信息
    /// </summary>
    public class AuthSessionDto
    {
        /// <summary>会话标识（即令牌 jti）</summary>
        public string SessionId { get; set; } = string.Empty;

        /// <summary>用户ID</summary>
        public int UserId { get; set; }

        /// <summary>用户名</summary>
        public string? UserName { get; set; }

        /// <summary>姓名</summary>
        public string? RealName { get; set; }

        /// <summary>登录 IP</summary>
        public string? Ip { get; set; }

        /// <summary>登录设备（User-Agent）</summary>
        public string? UserAgent { get; set; }

        /// <summary>登录时间</summary>
        public DateTime LoginTime { get; set; }

        /// <summary>会话过期时间</summary>
        public DateTime ExpiredTime { get; set; }

        /// <summary>是否为当前请求所用会话（查询时由服务端标记，不参与缓存）</summary>
        public bool IsCurrent { get; set; }
    }

    /// <summary>
    /// 个人资料（当前登录用户，禁止传 userId）
    /// </summary>
    public class AccountProfileDto
    {
        /// <summary>用户ID</summary>
        public int Id { get; set; }

        /// <summary>用户编码</summary>
        public string? UserCode { get; set; }

        /// <summary>用户名</summary>
        public string? UserName { get; set; }

        /// <summary>姓名</summary>
        public string? RealName { get; set; }

        /// <summary>头像地址</summary>
        public string? Avatar { get; set; }

        /// <summary>邮箱（脱敏）</summary>
        public string? Email { get; set; }

        /// <summary>手机号（脱敏）</summary>
        public string? Phone { get; set; }
    }

    /// <summary>
    /// 个人资料修改入参（仅允许改姓名与头像，防 IDOR：不接受 userId）
    /// </summary>
    public class ProfileUpdateDto
    {
        /// <summary>姓名</summary>
        [Display(Name = "姓名")]
        [MaxLength(30, ErrorMessage = "{0}最多{1}位字符")]
        public string? RealName { get; set; }

        /// <summary>头像地址（对接 FileAsset/OSS 返回的 URL）</summary>
        [Display(Name = "头像")]
        [MaxLength(512, ErrorMessage = "{0}最多{1}位字符")]
        public string? Avatar { get; set; }
    }

    /// <summary>
    /// 账号注销入参
    /// </summary>
    public class AccountCancelDto
    {
        /// <summary>登录密码（账号已设置密码时必填，用于防止会话被盗后恶意注销）</summary>
        [Display(Name = "登录密码")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        /// <summary>二次确认（必须为 true）</summary>
        [Display(Name = "二次确认")]
        public bool Confirm { get; set; }

        /// <summary>注销原因（可不填）</summary>
        [Display(Name = "注销原因")]
        [MaxLength(200, ErrorMessage = "{0}最多{1}位字符")]
        public string? Reason { get; set; }
    }

    /// <summary>
    /// 登录审计日志
    /// </summary>
    public class LoginLogDto
    {
        /// <summary>日志ID</summary>
        public long Id { get; set; }

        /// <summary>用户ID（登录失败且账号不存在时为 0）</summary>
        public int UserId { get; set; }

        /// <summary>登录标识（用户名/手机号/邮箱等输入值）</summary>
        public string? UserName { get; set; }

        /// <summary>登录方式：1 密码 2 短信 3 三方授权 4 令牌刷新</summary>
        public int LoginType { get; set; }

        /// <summary>是否成功</summary>
        public bool IsSuccess { get; set; }

        /// <summary>失败原因</summary>
        public string? FailReason { get; set; }

        /// <summary>登录 IP</summary>
        public string? Ip { get; set; }

        /// <summary>登录设备（User-Agent）</summary>
        public string? UserAgent { get; set; }

        /// <summary>登录时间</summary>
        public DateTime LoginTime { get; set; }
    }

    /// <summary>登录方式枚举值</summary>
    public static class LoginTypes
    {
        /// <summary>用户名/邮箱/手机号 + 密码</summary>
        public const int Password = 1;

        /// <summary>短信验证码</summary>
        public const int Sms = 2;

        /// <summary>三方授权换令牌</summary>
        public const int OAuth = 3;

        /// <summary>刷新令牌</summary>
        public const int Refresh = 4;
    }
}
