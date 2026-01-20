using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Config
{
    /// <summary>
    /// 短信服务配置 (SysConfig表 Type='Sms')
    /// </summary>
    public class SmsConfig
    {
        /// <summary>
        /// 短信服务商
        /// 1.阿里云 2.腾讯云
        /// </summary>
        public byte SmsProvider { get; set; } = 1;

        /// <summary>
        /// 短信签名
        /// </summary>
        public string? SmsSignTxt { get; set; }

        /// <summary>
        /// 是否已配置密钥 (从环境变量检测)
        /// </summary>
        public bool HasSecret { get; set; }

        // 敏感字段(SecretId, SecretKey, AppId)已移除，改为从环境变量获取
    }
}
