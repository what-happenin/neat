using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Auth
{
    /// <summary>
    /// 公开注册入参：仅用户名 + 密码
    /// </summary>
    public class UserRegisterDto
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [Required]
        [MaxLength(128)]
        public string UserName { get; set; } = default;

        /// <summary>
        /// 登录密码
        /// </summary>
        /// <remarks>
        /// 复杂度不做硬编码：由 IdentityUserService.AddAsync 统一走 IPasswordComplexityValidator 校验，
        /// 档位读取动态安全策略配置 SecurityPolicyConfig.PasswordComplexityLevel（NONE/LOW/MEDIUM/HIGH，默认 MEDIUM），
        /// 后台「系统设置-账号设置-安全策略」可改、保存后立即生效。
        /// </remarks>
        [Required]
        [DataType(DataType.Password)]
        [MaxLength(128, ErrorMessage = "密码长度不能超过128位")]
        public string Password { get; set; } = default;
    }

    /// <summary>
    /// 公开注册返回结果（只暴露必要标识，避免向匿名调用方泄露内部账号字段）
    /// </summary>
    public class UserRegisterResultDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string? UserName { get; set; }
    }
}
