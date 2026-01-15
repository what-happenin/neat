using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Model.Abstractions.Entities;

namespace Model.Entities.System
{
    [Table("SysApp", Schema = "system")]
    [Comment("三方应用配置")]
    [Index(nameof(AppKey), IsUnique = true)]
    [Index(nameof(IsActive))]
    [Index(nameof(SortOrder))]
    public class SysApp : AuditableEntity
    {
        [Display(Name = "应用名称")]
        [Comment("应用名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "应用Key")]
        [Comment("应用Key")]
        [Required]
        [StringLength(100)]
        public string AppKey { get; set; } = string.Empty;

        [Display(Name = "应用密钥")]
        [Comment("应用密钥（加密或哈希存储）")]
        [Required]
        [StringLength(512)]
        public string AppSecret { get; set; } = string.Empty;

        [Display(Name = "权限范围")]
        [Comment("权限范围Scopes，JSON或空格分隔")]
        [StringLength(500)]
        public string? Permissions { get; set; }

        [Display(Name = "拥有者用户ID")]
        [Comment("拥有者用户ID")]
        public int? OwnerUserId { get; set; }

        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "每分钟限流次数")]
        [Comment("每分钟限流次数，null表示使用全局默认值")]
        public int? RateLimitPerMinute { get; set; }

        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        [Display(Name = "备注")]
        [Comment("备注")]
        [StringLength(500)]
        public string? Remark { get; set; }
    }
}

