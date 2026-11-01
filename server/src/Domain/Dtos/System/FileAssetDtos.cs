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

        /// <summary>
        /// 原始相对路径/对象键（仅供排查展示，入库态）
        /// </summary>
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 完整可访问 URL（本地=请求 Host 基址，OSS=公网域名），优先用于加载/复制/下载
        /// </summary>
        public string? Url { get; set; }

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

        /// <summary>
        /// 上传时间范围起（默认不限制）
        /// </summary>
        public DateTime? CreatedFrom { get; set; }

        /// <summary>
        /// 上传时间范围止（默认不限制）
        /// </summary>
        public DateTime? CreatedTo { get; set; }

        /// <summary>
        /// 文件扩展名（逗号分隔，大小写不敏感；支持多值过滤，如 png,jpg 或 zip,rar）
        /// </summary>
        public string? FileExtension { get; set; }

        /// <summary>
        /// 大小下限（字节）
        /// </summary>
        public long? SizeFrom { get; set; }

        /// <summary>
        /// 大小上限（字节）
        /// </summary>
        public long? SizeTo { get; set; }
    }
}
