namespace Common.Options
{
    /// <summary>
    /// 身份认证设置选项
    /// </summary>
    public class IdentitySettingsOptions
    {
        public const string SectionName = "IdentitySettings";

        /// <summary>
        /// 是否强制更改密码
        /// </summary>
        public bool EnableForcePasswordChange { get; set; }

        /// <summary>
        /// 密码策略设置
        /// </summary>
        public PasswordOptions Password { get; set; } = new();

        /// <summary>
        /// 登录锁定设置
        /// </summary>
        public LockoutOptions Lockout { get; set; } = new();

        /// <summary>
        /// JWT 令牌设置
        /// </summary>
        public JwtOptions Jwt { get; set; } = new();
    }

    /// <summary>
    /// 密码策略选项
    /// </summary>
    public class PasswordOptions
    {
        /// <summary>
        /// 密码最小长度
        /// </summary>
        public int RequiredLength { get; set; }

        /// <summary>
        /// 是否需要包含数字
        /// </summary>
        public bool RequireDigit { get; set; }

        /// <summary>
        /// 是否需要包含小写字母
        /// </summary>
        public bool RequireLowercase { get; set; }

        /// <summary>
        /// 是否需要包含大写字母
        /// </summary>
        public bool RequireUppercase { get; set; }

        /// <summary>
        /// 是否需要包含非字母数字字符(特殊字符)
        /// </summary>
        public bool RequireNonAlphanumeric { get; set; }

        /// <summary>
        /// 需要的唯一字符数
        /// </summary>
        public int RequiredUniqueChars { get; set; }
    }

    /// <summary>
    /// 登录锁定选项
    /// </summary>
    public class LockoutOptions
    {
        /// <summary>
        /// 默认锁定时间跨度(分钟)
        /// </summary>
        public int DefaultLockoutTimeSpan { get; set; }

        /// <summary>
        /// 最大失败尝试次数
        /// </summary>
        public int MaxFailedAccessAttempts { get; set; }

        /// <summary>
        /// 新用户是否启用锁定
        /// </summary>
        public bool AllowedForNewUsers { get; set; }
    }

    /// <summary>
    /// JWT 令牌选项
    /// </summary>
    public class JwtOptions
    {
        /// <summary>
        /// 密钥
        /// </summary>
        public string SecretKey { get; set; }

        /// <summary>
        /// 发行者
        /// </summary>
        public string Issuer { get; set; }

        /// <summary>
        /// 接收者(受众)
        /// </summary>
        public string Audience { get; set; }

        /// <summary>
        /// 访问令牌过期时间(分钟)
        /// </summary>
        public int AccessTokenExpiresMinutes { get; set; }

        /// <summary>
        /// 刷新令牌过期时间(天)
        /// </summary>
        public int RefreshTokenExpiresDays { get; set; }
    }
}
