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
    /// 公开注册接口的返回结果（只暴露必要标识，避免向匿名调用方泄露内部账号字段）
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
}
