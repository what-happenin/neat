using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;

namespace Domain.Entities.System
{
    /// <summary>
    /// 通用文件资产存证
    /// </summary>
    [Comment("通用文件资产")] 
    [Index(nameof(OwnerUserId), Name = "IX_FileAsset_OwnerUserId")]
    [Index(nameof(Sha256), Name = "IX_FileAsset_Sha256")]
    public class FileAsset : FullAuditableEntity
    {
        [Comment("所有者用户ID（冗余以便查询）")] 
        [Obsolete("统一改为使用FullAuditableEntity 中的 CreateId")]
        public int OwnerUserId { get; set; }

        [Required]
        [MaxLength(32)]
        [Comment("存储提供者(Local/Oss等)")] 
        public string StorageProvider { get; set; } = "Local";

        [Required]
        [MaxLength(1024)]
        [Comment("文件路径（相对/绝对）")] 
        public string Path { get; set; } = string.Empty;

        [MaxLength(128)]
        [Comment("文件哈希（SHA256）")] 
        public string? Sha256 { get; set; }

        [Comment("字节大小")] 
        public long Size { get; set; }

        [MaxLength(128)]
        [Comment("内容类型")] 
        public string? ContentType { get; set; }

        [MaxLength(256)]
        [Comment("原始文件名")]
        public string? OriginalName { get; set; }

        [MaxLength(32)]
        [Comment("文件扩展名")]
        public string? FileExtension { get; set; }

        [Comment("扩展元数据（JSON）")] 
        public string? MetaJson { get; set; }
    }
}

