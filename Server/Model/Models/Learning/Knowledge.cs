using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 知识库（兼容现有系统的特殊实体）
    /// </summary>
    public class Knowledge : FullAuditableEntity
    {
        /// <summary>
        /// 所属章节ID（知识库只能关联一个章节）
        /// </summary>
        [Display(Name = "章节ID")]
        public long ChapterId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Display(Name = "内容")]
        [Column(TypeName = "nvarchar(max)")]
        public string? Content { get; set; }

        /// <summary>
        /// 内容类型
        /// </summary>
        [Display(Name = "内容类型")]
        public ContentType ContentType { get; set; } = ContentType.Document;

        /// <summary>
        /// 附件信息（保存视频地址）
        /// </summary>
        [Display(Name = "附件信息")]
        [Column(TypeName = "nvarchar(500)")]
        public string? Attachments { get; set; }


        /// <summary>
        /// 视频资源路径集合（保存视频地址）
        /// </summary>
        [Display(Name = "视频资源")]
        [Column(TypeName = "nvarchar(500)")]
        public string? Videos { get; set; }
        

        /// <summary>
        /// 浏览次数
        /// </summary>
        [Display(Name = "浏览次数")]
        public int ViewCount { get; set; } = 0;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;

        // --- 导航属性 ---

        /// <summary>
        /// 所属章节
        /// </summary>
        [ForeignKey(nameof(ChapterId))]
        public virtual Chapter? Chapter { get; set; }

        /// <summary>
        /// 关联的章节内容集合（一个知识库可以被多个Content引用）
        /// </summary>
        public virtual ICollection<Content> Contents { get; set; } = new List<Content>();
    }
}