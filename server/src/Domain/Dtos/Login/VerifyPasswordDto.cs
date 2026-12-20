using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Login
{
    /// <summary>
    /// 验证当前登录用户密码（锁屏解锁用，只校验不改密）
    /// </summary>
    public class VerifyPasswordDto
    {
        /// <summary>
        /// 登录密码
        /// </summary>
        [Display(Name = "登录密码")]
        [Required(ErrorMessage = "{0}不能为空")]
        [MinLength(6, ErrorMessage = "{0}至少{1}位字符")]
        public string? Password { get; set; }
    }
}