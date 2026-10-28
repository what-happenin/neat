using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Config
{
    /// <summary>
    /// 安全策略配置（Config 表 Type='SecurityPolicy'）
    /// <para>密码复杂度 / 登录锁定 / 会话数等纯业务安全策略，运营可在后台修改、保存后立即生效。</para>
    /// <para>JWT 密钥等启动必需密钥项不入库（安全红线），仍由 appsettings / 环境变量提供。</para>
    /// </summary>
    public class SecurityPolicyConfig
    {
        /// <summary>
        /// 密码复杂度档位（NONE / LOW / MEDIUM / HIGH）
        /// </summary>
        [Display(Name = "密码复杂度")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string PasswordComplexityLevel { get; set; } = "MEDIUM";

        /// <summary>
        /// 登录失败最大次数（超过则锁定，0 视为不启用锁定）
        /// </summary>
        [Display(Name = "登录失败次数")]
        [Required(ErrorMessage = "{0}不可为空")]
        public int MaxFailedAttempts { get; set; } = 5;

        /// <summary>
        /// 锁定时长（分钟）
        /// </summary>
        [Display(Name = "锁定分钟")]
        [Required(ErrorMessage = "{0}不可为空")]
        public int LockMinutes { get; set; } = 15;

        /// <summary>
        /// 同一账号最大会话数（超出的旧会话被吊销）
        /// </summary>
        [Display(Name = "最大会话数")]
        [Required(ErrorMessage = "{0}不可为空")]
        public int MaxSessions { get; set; } = 20;

        /// <summary>
        /// 全局默认密码（管理员新建/重置账号时的初始密码；仅管理员可见）
        /// </summary>
        [Display(Name = "默认密码")]
        public string? DefaultPassword { get; set; }

        /// <summary>
        /// 是否强制首次登录修改初始密码（新建/重置的账号标记强制改密）
        /// </summary>
        [Display(Name = "强制首次改密")]
        public bool EnableForcePasswordChange { get; set; } = true;
    }
}