using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Config
{
    /// <summary>
    /// 邮件服务配置 (SysConfig表 Type='Email')
    /// </summary>
    public class EmailConfig
    {
        /// <summary>
        /// STMP服务器
        /// </summary>
        [Display(Name = "SMTP服务器")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(255, ErrorMessage = "{0}不能超过255字符")]
        public string? EmailSmtp { get; set; }

        /// <summary>
        /// 是否启用SSL加密连接
        /// </summary>
        [Display(Name = "SSL加密连接")]
        public byte EmailSSL { get; set; }

        /// <summary>
        /// SMTP端口
        /// </summary>
        [Display(Name = "SMTP端口")]
        [Required(ErrorMessage = "{0}不可为空")]
        [Range(1, 65535, ErrorMessage = "{0}必须在1-65535之间")]
        public int? EmailPort { get; set; }

        /// <summary>
        /// 发件人地址
        /// </summary>
        [Display(Name = "发件人地址")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不能超过128字符")]
        public string? EmailFrom { get; set; }

        /// <summary>
        /// 邮箱账号
        /// </summary>
        [Display(Name = "邮箱账号")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不能超过128字符")]
        public string? EmailUserName { get; set; }

        /// <summary>
        /// 发件人昵称
        /// </summary>
        [Display(Name = "发件人昵称")]
        [MaxLength(64, ErrorMessage = "{0}不能超过64字符")]
        public string? EmailNickname { get; set; }

        /// <summary>
        /// 是否已配置密码 (从环境变量检测)
        /// </summary>
        public bool HasPassword { get; set; }

        // 密码字段已移除，改为从环境变量获取
    }
}