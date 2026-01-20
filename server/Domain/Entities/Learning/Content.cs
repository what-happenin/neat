using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;
using Domain.Enums.Learning;

namespace Domain.Entities.Learning
{
    /// <summary>
    /// 章节内容
    /// </summary>
    public class Content : AuditableEntity, IBusinessSnowflakeId
    {
        /// <summary>
        /// 业务唯一标识 (雪花ID)
        /// </summary>
        [Display(Name = "业务ID")]
        [Comment("业务唯一ID (Snowflake)")]
        public long SnowId { get; set; }

        /// <summary>
        /// 所属章节ID
        /// </summary>
        [Display(Name = "章节ID")]
        public long ChapterId { get; set; }

        /// <summary>
        /// 冗余：所属课程ID（由服务层根据章节自动同步，便于查询与编辑）
        /// </summary>
        [Display(Name = "课程ID")]
        public long? CourseId { get; set; }

        /// <summary>
        /// 内容类型
        /// </summary>
        [Display(Name = "内容类型")]
        public ContentType ContentType { get; set; }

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
        public string? ContentData { get; set; }

        /// <summary>
        /// 附件信息（保存视频地址）
        /// </summary>
        [Display(Name = "附件信息")]
        [Column(TypeName = "nvarchar(500)")]
        public string? Attachment { get; set; }


        /// <summary>
        /// 视频资源路径（保存视频地址）
        /// </summary>
        [Display(Name = "视频资源")]
        [Column(TypeName = "nvarchar(500)")]
        public string? Video { get; set; }

        /// <summary>
        /// 外部资源URL（视频链接、文档链接等）
        /// </summary>
        [Display(Name = "资源链接")]
        [StringLength(500)]
        public string? ResourceUrl { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否可选
        /// </summary>
        [Display(Name = "是否可选")]
        public bool IsOptional { get; set; } = false;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 预计完成时长(分钟)
        /// </summary>
        [Display(Name = "预计完成时长")]
        public int EstimatedMinutes { get; set; } = 0;

        /// <summary>
        /// 难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        public DifficultyLevel? DifficultyLevel { get; set; }

        /// <summary>
        /// 完成条件（JSON格式存储完成规则）
        /// </summary>
        [Display(Name = "完成条件")]
        [Column(TypeName = "nvarchar(max)")]
        public string? CompletionCriteria { get; set; }

        // --- 实训任务相关属性 ---

        /// <summary>
        /// 总分（适用于实训任务、测验等）
        /// </summary>
        [Display(Name = "总分")]
        public decimal? TotalScore { get; set; }

        /// <summary>
        /// 及格分数
        /// </summary>
        [Display(Name = "及格分数")]
        public decimal? PassScore { get; set; }

        /// <summary>
        /// 得分点配置（JSON格式存储得分点详情）
        /// </summary>
        [Display(Name = "得分点配置")]
        [Column(TypeName = "nvarchar(max)")]
        public string? ScorePoints { get; set; }

        /// <summary>
        /// 关联的内容ID（用于管理具体内容）
        /// </summary>
        [Display(Name = "关联内容ID")]
        public long? ContentId { get; set; }

        /// <summary>
        /// 任务类型（实训、练习、考试等）
        /// </summary>
        [Display(Name = "任务类型")]
        public TaskType? TaskType { get; set; }

        // 导航属性

        /// <summary>
        /// 章节    
        /// </summary>
        public Chapter? Chapter { get; set; }
        
    }
}
