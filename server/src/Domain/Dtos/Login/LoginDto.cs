using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Login
{
    /// <summary>
    /// 用户登录
    /// <para>
    /// 有意不继承 <see cref="VerifyCode"/>：账号密码登录的图形验证码是否必填
    /// 由「登录设置-图形验证码开关」（LoginPageConfig.CaptchaEnabled）在服务层决定，
    /// 因此 CodeKey/CodeValue 不加 [Required]，避免关闭开关后 DTO 校验拦截空值。
    /// 开关开启时服务层仍会执行图形验证码校验（AuthenticationWorkflowService.LoginAsync）。
    /// </para>
    /// </summary>
    public class LoginDto
    {
        /// <summary>
        /// 用户名/手机/邮箱
        /// </summary>
        [Display(Name = "用户名/手机/邮箱")]
        [MinLength(3, ErrorMessage = "{0}至少{1}位字符")]
        [MaxLength(128, ErrorMessage = "{0}最多{2}位字符")]
        public string? UserName { get; set; }

        /// <summary>
        /// 账户密码
        /// </summary>
        [Display(Name = "账户密码")]
        [MinLength(6, ErrorMessage = "{0}至少{1}位字符")]
        [MaxLength(128, ErrorMessage = "{0}最多{1}位字符")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        /// <summary>
        /// 验证码密钥（图形验证码开关关闭时可空，服务层按开关决定是否校验）
        /// </summary>
        [Display(Name = "验证密钥")]
        public string? CodeKey { get; set; }

        /// <summary>
        /// 验证码（图形验证码开关关闭时可空，服务层按开关决定是否校验）
        /// </summary>
        [Display(Name = "验证码")]
        public string? CodeValue { get; set; }
    }
}