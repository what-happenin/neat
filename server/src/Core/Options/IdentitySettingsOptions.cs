namespace Core.Options
{
    /// <summary>
    /// 身份认证设置选项
    /// </summary>
    /// <remarks>
    /// 仅承载启动期驱动（JWT 签发/校验）的静态配置。
    /// 密码复杂度 / 登录锁定 / 强制首次改密 / 默认注册角色均已迁移至数据库动态配置（SecurityPolicyConfig / AccountRegisterConfig），不再在此保留。
    /// </remarks>
    public class IdentitySettingsOptions
    {
        public const string SectionName = "IdentitySettings";

        /// <summary>
        /// JWT 令牌设置
        /// </summary>
        public JwtOptions Jwt { get; set; } = new();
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
