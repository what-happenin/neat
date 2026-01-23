using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.Learning;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Learning
{
    /// <summary>
    /// 作业 - 基于模板创建的具体作业任务
    /// </summary>
    [Table("Work", Schema = "learning")]
    [Comment("作业")]
    public class Work : FullAuditableEntity
    {
        /// <summary>
        /// 所属课程ID
        /// </summary>
        [Display(Name = "课程ID")]
        public long CourseId { get; set; }

        /// <summary>
        /// 所属章节ID（可选）
        /// </summary>
        [Display(Name = "章节ID")]
        public long? ChapterId { get; set; }

        /// <summary>
        /// 作业模板ID
        /// </summary>
        [Display(Name = "作业模板ID")]
        public long TemplateId { get; set; }

        /// <summary>
        /// 作业标题
        /// </summary>
        [Display(Name = "作业标题")]
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 作业描述
        /// </summary>
        [Display(Name = "作业描述")]
        [Column(TypeName = "nvarchar(max)")]
        public string? Description { get; set; }

        /// <summary>
        /// 作业要求（详细说明）
        /// </summary>
        [Display(Name = "作业要求")]
        [Column(TypeName = "nvarchar(max)")]
        public string? Requirements { get; set; }

        /// <summary>
        /// 作业类型
        /// </summary>
        [Display(Name = "作业类型")]
        public WorkType WorkType { get; set; } = WorkType.Individual;

        /// <summary>
        /// 总分
        /// </summary>
        [Display(Name = "总分")]
        public decimal TotalScore { get; set; } = 100;

        /// <summary>
        /// 及格分数
        /// </summary>
        [Display(Name = "及格分数")]
        public decimal PassScore { get; set; } = 60;

        /// <summary>
        /// 开始时间
        /// </summary>
        [Display(Name = "开始时间")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 截止时间
        /// </summary>
        [Display(Name = "截止时间")]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否允许延期提交
        /// </summary>
        [Display(Name = "允许延期")]
        public bool AllowLateSubmission { get; set; } = false;

        /// <summary>
        /// 延期截止时间
        /// </summary>
        [Display(Name = "延期截止时间")]
        public DateTime? LateEndTime { get; set; }

        /// <summary>
        /// 延期扣分比例（0-1之间）
        /// </summary>
        [Display(Name = "延期扣分比例")]
        public decimal LatePenaltyRate { get; set; } = 0.1m;

        /// <summary>
        /// 最大提交次数（0表示无限制）
        /// </summary>
        [Display(Name = "最大提交次数")]
        public int MaxSubmissions { get; set; } = 1;

        /// <summary>
        /// 是否自动评分
        /// </summary>
        [Display(Name = "自动评分")]
        public bool AutoGrading { get; set; } = false;

        /// <summary>
        /// 是否发布成绩
        /// </summary>
        [Display(Name = "发布成绩")]
        public bool PublishGrades { get; set; } = false;

        /// <summary>
        /// 作业状态
        /// </summary>
        [Display(Name = "作业状态")]
        public WorkStatus Status { get; set; } = WorkStatus.Draft;

        /// <summary>
        /// 难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;

        /// <summary>
        /// 预计完成时长(分钟)
        /// </summary>
        [Display(Name = "预计完成时长")]
        public int EstimatedMinutes { get; set; } = 0;

        /// <summary>
        /// 附件信息（JSON格式存储参考资料等）
        /// </summary>
        [Display(Name = "附件信息")]
        [Column(TypeName = "nvarchar(max)")]
        public string? Attachments { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;

        // --- 导航属性 ---

        /// <summary>
        /// 所属课程
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// 所属章节
        /// </summary>
        [ForeignKey(nameof(ChapterId))]
        public virtual Chapter? Chapter { get; set; }

        /// <summary>
        /// 作业模板
        /// </summary>
        [ForeignKey(nameof(TemplateId))]
        public virtual WorkTemplate? Template { get; set; }

        /// <summary>
        /// 作业提交记录集合
        /// </summary>
        public virtual ICollection<WorkSubmit> Submissions { get; set; } = new List<WorkSubmit>();
    }
}
