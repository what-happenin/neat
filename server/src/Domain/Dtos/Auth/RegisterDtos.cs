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
        [Required]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "密码长度不能少于8位")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$", ErrorMessage = "密码需包含大写、小写、数字和符号，且长度≥8")]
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
