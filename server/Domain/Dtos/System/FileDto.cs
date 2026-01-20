using System;
using Domain.Entities.System;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 文件上传返回的实体（扩展：带资产信息）
    /// </summary>
    public class FileDto
    {
        /// <summary>
        /// 文件名
        /// </summary>
        public string? FileName { get; set; }
        /// <summary>
        /// 文件路径 文件可访问URL（由后端按当前Provider拼接或签名，供前端直接展示）
        /// </summary>
        public string? FilePath { get; set; }
        /// <summary>
        /// 缩略图路径
        /// </summary>
        public List<string>? ThumbPath { get; set; }
        /// <summary>
        /// 文件大小
        /// </summary>
        public long FileSize { get; set; }
        /// <summary>
        /// 文件扩展名
        /// </summary>
        public string? FileExt { get; set; }

        // ===== 资产扩展字段 =====
        /// <summary>
        /// 文件内容哈希（SHA-256，十六进制小写）
        /// </summary>
        public string? Sha256 { get; set; }
        /// <summary>
        /// 内容类型（MIME）
        /// </summary>
        public string? ContentType { get; set; }
        /// <summary>
        /// 存储提供者（如 Local / Oss）
        /// </summary>
        public string? StorageProvider { get; set; }
        /// <summary>
        /// 资产ID（上传即登记 FileAsset 后返回）
        /// </summary>
        public long? AssetId { get; set; }
        
        /// <summary>
        /// 原始文件名
        /// </summary>
        public string? OriginalName { get; set; }
    }
}
