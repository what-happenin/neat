namespace Common.Infrastructure.Sms
{
    /// <summary>
    /// 短信发送上下文
    /// </summary>
    public class SmsSenderContext
    {
        /// <summary>
        /// 短信提供商标识
        /// </summary>
        public string ProviderName { get; set; } = "Aliyun";
        /// <summary>
        /// 访问密钥ID
        /// </summary>
        public string AccessKey { get; set; } = string.Empty;
        /// <summary>
        /// 访问密钥Secret
        /// </summary>  
        public string SecretKey { get; set; } = string.Empty;
        /// <summary>
        /// 应用ID
        /// </summary>  
        public string? AppId { get; set; }
        /// <summary>
        /// 签名名称
        /// </summary>  
        public string SignName { get; set; } = string.Empty;
        /// <summary>
        /// 认证方案名称 (仅用于号码认证服务/Dypns)
        /// <para>如果不填则为“默认方案”。</para>
        /// </summary>
        public string? SchemeName { get; set; }
        /// <summary>
        /// 手机号列表，多个手机号用逗号分隔
        /// </summary>  
        public string PhoneNumbers { get; set; } = string.Empty;
        /// <summary>
        /// 短信模板ID
        /// </summary>  
        public string TemplateId { get; set; } = string.Empty;
        /// <summary>
        /// 短信模板参数，JSON格式
        /// </summary>  
        public string TemplateParams { get; set; } = string.Empty;
    }
}
