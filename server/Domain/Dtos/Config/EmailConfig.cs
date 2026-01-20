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
        public string? EmailSmtp { get; set; }

        /// <summary>
        /// 是否启用SSL加密连接
        /// </summary>
        public byte EmailSSL { get; set; }

        /// <summary>
        /// SMTP端口
        /// </summary>
        public int? EmailPort { get; set; }

        /// <summary>
        /// 发件人地址
        /// </summary>
        public string? EmailFrom { get; set; }

        /// <summary>
        /// 邮箱账号
        /// </summary>
        public string? EmailUserName { get; set; }

        /// <summary>
        /// 发件人昵称
        /// </summary>
        public string? EmailNickname { get; set; }

        /// <summary>
        /// 是否已配置密码 (从环境变量检测)
        /// </summary>
        public bool HasPassword { get; set; }

        // 密码字段已移除，改为从环境变量获取
    }
}
