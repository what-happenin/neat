namespace Domain.Dtos.Config
{
    /// <summary>
    /// 账号安全策略（密码 / 锁定 / 会话）—— 存 DB（`SysConfig`，键 SecurityPolicy），后台可改。
    /// </summary>
    /// <remarks>
    /// 由 `ConfigService.GetAsync&lt;SecurityPolicyConfig&gt;()` 读取；无 DB 记录时用属性默认值。
    /// Identity 框架选项（IOptions 单例）在启动期读取本配置，**改动需重启生效**。
    /// </remarks>
    public class SecurityPolicyConfig
    {
        // —— 密码策略 ——

        /// <summary>密码最小长度（默认 8）</summary>
        public int PasswordRequiredLength { get; set; } = 8;

        /// <summary>是否需要大写字母</summary>
        public bool PasswordRequireUppercase { get; set; } = true;

        /// <summary>是否需要小写字母</summary>
        public bool PasswordRequireLowercase { get; set; } = true;

        /// <summary>是否需要非字母数字字符</summary>
        public bool PasswordRequireNonAlphanumeric { get; set; } = true;

        /// <summary>密码复杂度档位（NONE / LOW / MEDIUM / HIGH，默认 MEDIUM）</summary>
        public string PasswordComplexityLevel { get; set; } = "MEDIUM";

        // —— 锁定策略（防爆破，与 Identity 内置锁定同源）——

        /// <summary>连续登录失败锁定阈值（默认 5 次）</summary>
        public int LockoutMaxFailedAccessAttempts { get; set; } = 5;

        /// <summary>锁定时长（分钟，默认 15）</summary>
        public int LockoutDefaultLockoutMinutes { get; set; } = 15;

        /// <summary>新用户是否启用锁定</summary>
        public bool LockoutAllowedForNewUsers { get; set; } = true;

        // —— 会话 ——

        /// <summary>单用户最大保留会话数（默认 20）</summary>
        public int MaxSessions { get; set; } = 20;
    }
}
