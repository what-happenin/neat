namespace Domain.Dtos.System
{
    /// <summary>
    /// OSS上传回调参数
    /// </summary>
    public class OssCallbackDto
    {
        /// <summary>
        /// 对象键 (Key)
        /// </summary>
        public string ObjectKey { get; set; } = string.Empty;

        /// <summary>
        /// 原始文件名
        /// </summary>
        public string OriginalName { get; set; } = string.Empty;

        /// <summary>
        /// 文件大小
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// 内容类型
        /// </summary>
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// 文件哈希 (SHA256, 可选)
        /// </summary>
        public string? Sha256 { get; set; }
    }
}
