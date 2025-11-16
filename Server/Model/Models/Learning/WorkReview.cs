using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 作业评审记录 - 老师对作业的评分和反馈
    /// </summary>
    public class WorkReview : FullAuditableEntity
    {
        /// <summary>
        /// 作业提交ID
        /// </summary>
        [Display(Name = "作业提交ID")]
        public long SubmissionId { get; set; }

        /// <summary>
        /// 评审教师ID
        /// </summary>
        [Display(Name = "教师ID")]
        public long TeacherId { get; set; }

        /// <summary>
        /// 评分详情（JSON格式存储各项得分）
        /// </summary>
        [Display(Name = "评分详情")]
        [Column(TypeName = "nvarchar(max)")]
        public string? ScoreDetails { get; set; }

        /// <summary>
        /// 总得分
        /// </summary>
        [Display(Name = "总得分")]
        public decimal TotalScore { get; set; }

        /// <summary>
        /// 评审意见
        /// </summary>
        [Display(Name = "评审意见")]
        [Column(TypeName = "nvarchar(max)")]
        public string? Comments { get; set; }

        /// <summary>
        /// 评审状态
        /// </summary>
        [Display(Name = "评审状态")]
        public ReviewStatus Status { get; set; } = ReviewStatus.InProgress;

        /// <summary>
        /// 是否通过
        /// </summary>
        [Display(Name = "是否通过")]
        public bool IsPassed { get; set; } = false;

        /// <summary>
        /// 评审时间
        /// </summary>
        [Display(Name = "评审时间")]
        public DateTime ReviewTime { get; set; }

        /// <summary>
        /// 是否最终评审
        /// </summary>
        [Display(Name = "最终评审")]
        public bool IsFinalReview { get; set; } = true;

        /// <summary>
        /// 评审轮次
        /// </summary>
        [Display(Name = "评审轮次")]
        public int ReviewRound { get; set; } = 1;

        /// <summary>
        /// 评审用时（分钟）
        /// </summary>
        [Display(Name = "评审用时")]
        public int? ReviewMinutes { get; set; }

        // --- 导航属性 ---

        /// <summary>
        /// 作业提交记录
        /// </summary>
        [ForeignKey(nameof(SubmissionId))]
        public virtual WorkSubmit? Submission { get; set; }
    }
}