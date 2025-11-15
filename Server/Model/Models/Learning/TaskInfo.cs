using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 任务信息
    /// </summary>
    public class TaskInfo : FullAuditableEntity
    {
        /// <summary>
        /// 章节ID
        /// </summary>
        [Display(Name = "章节ID")]
        public long? ChapterId { get; set; }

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
        /// 任务类型
        /// </summary>
        [Display(Name = "任务类型")]
        public TaskType TaskType { get; set; } = TaskType.Reading;

        /// <summary>
        /// 难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;

        /// <summary>
        /// 预计完成时间(分钟)
        /// </summary>
        [Display(Name = "预计完成时间")]
        public int EstimatedMinutes { get; set; } = 0;

        /// <summary>
        /// 任务说明
        /// </summary>
        [Display(Name = "任务说明")]
        public string? Instructions { get; set; }

        /// <summary>
        /// 完成要求
        /// </summary>
        [Display(Name = "完成要求")]
        public string? Requirements { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 是否必须完成
        /// </summary>
        [Display(Name = "是否必须完成")]
        public bool IsRequired { get; set; } = true;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 最大尝试次数
        /// </summary>
        [Display(Name = "最大尝试次数")]
        public int MaxAttempts { get; set; } = 0; // 0表示无限制

        /// <summary>
        /// 通过分数
        /// </summary>
        [Display(Name = "通过分数")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal PassScore { get; set; } = 60.00m;

        // 导航属性
        /// <summary>
        /// 所属章节
        /// </summary>
        [ForeignKey("ChapterId")]
        public virtual Chapter? Chapter { get; set; }

        /// <summary>
        /// 任务资源列表
        /// </summary>
        public virtual ICollection<TaskResource> Resources { get; set; } = new List<TaskResource>();
    }

    /// <summary>
    /// 任务资源
    /// </summary>
    public class TaskResource : FullAuditableEntity
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        [Display(Name = "任务ID")]
        public long TaskId { get; set; }

        /// <summary>
        /// 资源名称
        /// </summary>
        [Display(Name = "资源名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 资源类型
        /// </summary>
        [Display(Name = "资源类型")]
        public ResourceType ResourceType { get; set; } = ResourceType.Document;

        /// <summary>
        /// 资源URL
        /// </summary>
        [Display(Name = "资源URL")]
        [StringLength(500)]
        public string? Url { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        [Display(Name = "文件路径")]
        [StringLength(500)]
        public string? FilePath { get; set; }

        /// <summary>
        /// 文件大小(字节)
        /// </summary>
        [Display(Name = "文件大小")]
        public long FileSize { get; set; } = 0;

        /// <summary>
        /// 是否必需
        /// </summary>
        [Display(Name = "是否必需")]
        public bool IsRequired { get; set; } = false;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;

        // 导航属性
        /// <summary>
        /// 所属任务
        /// </summary>
        [ForeignKey("TaskId")]
        public virtual TaskInfo Task { get; set; } = null!;
    }
}