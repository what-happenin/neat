using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Manager
{
    /// <summary>
    /// 管理员（教师）简化注册 DTO：仅用户名+密码
    /// </summary>
    public class ManagerRegisterDto
    {
        [Required]
        [MaxLength(128)]
        public string UserName { get; set; } = default!;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "密码长度不能少于8位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$", ErrorMessage = "密码需包含大写、小写、数字和符号，且长度≥8")]
        public string Password { get; set; } = default!;
    }

    /// <summary>
    /// 通过邮箱发起找回密码
    /// </summary>
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;
    }

    /// <summary>
    /// 通过邮箱Token重置密码
    /// </summary>
    public class ResetPasswordByEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string Token { get; set; } = default!;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "密码长度不能少于8位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$", ErrorMessage = "密码需包含大写、小写、数字和符号，且长度≥8")]
        public string NewPassword { get; set; } = default!;
    }
}

