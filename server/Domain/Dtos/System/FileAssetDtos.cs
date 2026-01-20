using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 创建文件资产请求
    /// </summary>
    public class CreateFileAssetDto
    {
        /// <summary>
        /// 文件路径（相对/绝对）
        /// </summary>
        [Required]
        [MaxLength(1024)]
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 存储提供者(Local/Oss等)
        /// </summary>
        [MaxLength(32)]
        public string? StorageProvider { get; set; }

        /// <summary>
        /// 文件哈希（SHA256）
        /// </summary>
        [MaxLength(128)]
        public string? Sha256 { get; set; }

        /// <summary>
        /// 字节大小
        /// </summary>
        public long Size { get; set; }

        /// <summary>
        /// 内容类型
        /// </summary>
        [MaxLength(128)]
        public string? ContentType { get; set; }

        /// <summary>
        /// 扩展元数据（JSON）
        /// </summary>
        public string? MetaJson { get; set; }
    }

    /// <summary>
    /// 文件资产返回
    /// </summary>
    public class FileAssetDto
    {
        public long Id { get; set; }
        public string Path { get; set; } = string.Empty;
        public long Size { get; set; }
        public string? ContentType { get; set; }
        public string? OriginalName { get; set; }
        public string? FileExtension { get; set; }
        public string? StorageProvider { get; set; }
        public string? Sha256 { get; set; }
        public DateTime CreatedTime { get; set; }
    }

    public class FileAssetParameter : BaseParameter
    {
        public string? StorageProvider { get; set; }
        public string? Sha256 { get; set; }
    }
}
