namespace Common.Options
{
    /// <summary>
    /// 阿里云配置选项
    /// </summary>
    public class AliyunOptions
    {
        public const string SectionName = "Aliyun";
        
        /// <summary>
        /// 全局 AccessKey ID
        /// </summary>
        public string AccessKeyId { get; set; }
        
        /// <summary>
        /// 全局 AccessKey Secret
        /// </summary>
        public string AccessKeySecret { get; set; }

        /// <summary>
        /// 对象存储(OSS)配置
        /// </summary>
        public AliyunOssOptions Oss { get; set; } = new();

        /// <summary>
        /// 短信服务配置
        /// </summary>
        public AliyunSmsOptions Sms { get; set; } = new();
    }

    /// <summary>
    /// 阿里云 OSS 配置
    /// </summary>
    public class AliyunOssOptions
    {
        /// <summary>
        /// 地域节点 (Endpoint)
        /// </summary>
        public string Endpoint { get; set; }

        /// <summary>
        /// 存储桶名称 (Bucket)
        /// </summary>
        public string Bucket { get; set; }

        /// <summary>
        /// 访问域名 (CDN/Custom Domain)
        /// </summary>
        public string PublicDomain { get; set; }

        /// <summary>
        /// OSS 专用 AccessKey ID (可选，未设置则使用全局)
        /// </summary>
        public string AccessKeyId { get; set; }

        /// <summary>
        /// OSS 专用 AccessKey Secret (可选，未设置则使用全局)
        /// </summary>
        public string AccessKeySecret { get; set; }
    }

    /// <summary>
    /// 阿里云短信配置
    /// </summary>
    public class AliyunSmsOptions
    {
        /// <summary>
        /// 短信签名
        /// </summary>
        public string SignName { get; set; }

        /// <summary>
        /// 模板代码
        /// </summary>
        public string TemplateCode { get; set; }

        /// <summary>
        /// 方案名称
        /// </summary>
        public string SchemeName { get; set; }
    }
}
