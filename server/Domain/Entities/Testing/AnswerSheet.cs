using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.Testing;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Member;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 考试答卷
    /// </summary>
    public class AnswerSheet : AuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 主试卷ID（固定题目时为0，随机题目或打乱顺序时录入主试卷的ID）
        /// </summary>
        [Display(Name = "主试卷")]
        [Obsolete("已废弃，请使用TestPaperId代替")]
        public long MainTestPaperId { get; set; } = 0;

        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "试卷")]
        [Comment("关联试卷Id")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 测验Id
        /// </summary>
        [Display(Name = "测验")]
        [Comment("关联测验Id")]
        [Required]
        public long QuizId { get; set; }

        /// <summary>
        /// 会员Id
        /// </summary>
        [Display(Name = "会员")]
        [Comment("关联会员Id")]
        [Required]
        public int MemberId { get; set; }
        
        #endregion

        #region 答卷状态
        /// <summary>
        /// 是否已交卷
        /// </summary>
        [Display(Name = "是否已交卷")]
        [Comment("是否已交卷")]
        public bool IsSubmitted { get; set; } = false;

        /// <summary>
        /// 交卷时间
        /// </summary>
        [Display(Name = "交卷时间")]
        [Comment("交卷时间")]
        public DateTime? SubmittedAt { get; set; }

        /// <summary>
        /// 是否及格
        /// </summary>
        [Display(Name = "是否及格")]
        [Comment("是否及格")]
        public bool? IsPassed { get; set; }

        /// <summary>
        /// 答卷状态
        /// </summary>
        [Display(Name = "答卷状态")]
        [Comment("答卷状态")]
        public ExamPaperStatus Status { get; set; } = ExamPaperStatus.InProgress;
        #endregion

        #region 设备信息
        /// <summary>
        /// 客户端IP地址
        /// </summary>
        [Display(Name = "客户端IP")]
        [StringLength(50)]
        [Comment("客户端IP地址")]
        public string? ClientIpAddress { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Display(Name = "设备类型")]
        [Comment("设备类型")]
        public DeviceType DeviceType { get; set; } = DeviceType.Computer;

        /// <summary>
        /// 会员代理信息
        /// </summary>
        [Display(Name = "会员代理信息")]
        [StringLength(500)]
        [Comment("会员代理信息")]
        public string? MemberAgent { get; set; }
        #endregion

        #region 时间统计
        /// <summary>
        /// 考试总时长（秒）
        /// </summary>
        [Display(Name = "测验总时长")]
        [Comment("测验总时长")]
        public int QuizDurationSeconds { get; set; } = 0;

        /// <summary>
        /// 实际答题时长（秒）
        /// </summary>
        [Display(Name = "实际答题时长")]
        [Comment("实际答题时长")]
        public int ActualDurationSeconds { get; set; } = 0;

        /// <summary>
        /// 开始答题时间
        /// </summary>
        [Display(Name = "开始答题时间")]
        [Comment("开始答题时间")]
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// 最后活动时间
        /// </summary>
        [Display(Name = "最后活动时间")]
        [Comment("最后活动时间")]
        public DateTime? LastActivityAt { get; set; }
        #endregion

        #region 行为监控
        /// <summary>
        /// 切屏次数
        /// </summary>
        [Display(Name = "切屏次数")]
        [Comment("切屏次数")]
        public int WindowBlurCount { get; set; } = 0;

        /// <summary>
        /// 复制次数
        /// </summary>
        [Display(Name = "复制次数")]
        [Comment("复制次数")]
        public int CopyCount { get; set; } = 0;

        /// <summary>
        /// 粘贴次数
        /// </summary>
        [Display(Name = "粘贴次数")]
        [Comment("粘贴次数")]
        public int PasteCount { get; set; } = 0;

        /// <summary>
        /// 异常行为记录（JSON格式）
        /// </summary>
        [Display(Name = "异常行为记录")]
        [StringLength(2000)]
        [Comment("异常行为记录")]
        public string? AbnormalBehaviors { get; set; }
        #endregion

        #region 评分信息
        /// <summary>
        /// 客观题得分
        /// </summary>
        [Display(Name = "客观题得分")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("客观题得分")]
        public decimal? ObjectiveScore { get; set; }

        /// <summary>
        /// 客观题评分时间
        /// </summary>
        [Display(Name = "客观题评分时间")]
        [Comment("客观题评分时间")]
        public DateTime? ObjectiveScoredAt { get; set; }

        /// <summary>
        /// 主观题得分
        /// </summary>
        [Display(Name = "主观题人工评分分")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("主观题得分")]
        public decimal? SubjectiveScore { get; set; }

        /// <summary>
        /// 主观题评分时间
        /// </summary>
        [Display(Name = "主观题人工评分时间")]
        [Comment("主观题人工评分时间")]
        public DateTime? SubjectiveScoredAt { get; set; }

        /// <summary>
        /// 实操题自动评分
        /// </summary>
        [Display(Name = "实操题自动评分")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("实操题自动评分")]
        public decimal? OperationAutoScore { get; set; }

        /// <summary>
        /// 实操题自动评分时间
        /// </summary>
        [Display(Name = "实操题自动评分时间")]
        [Comment("实操题自动评分时间")]
        public DateTime? OperationAutoScoredAt { get; set; }

        /// <summary>
        /// 实操题人工评分
        /// </summary>
        [Display(Name = "实操题人工评分")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("实操题人工评分")]
        public decimal? OperationManualScore { get; set; }

        /// <summary>
        /// 实操题人工评分时间
        /// </summary>
        [Display(Name = "实操题人工评分时间")]
        [Comment("实操题人工评分时间")]
        public DateTime? OperationManualScoredAt { get; set; }

        /// <summary>
        /// 总成绩
        /// </summary>
        [Display(Name = "总成绩")]
        [Column(TypeName = "decimal(18,2)")]
        [Comment("总成绩")]
        public decimal? TotalScore { get; set; }

        /// <summary>
        /// 最终评分时间
        /// </summary>
        [Display(Name = "最终评分时间")]
        [Comment("最终评分时间")]
        public DateTime? FinalScoredAt { get; set; }
        #endregion
        

        #region 导航属性
        /// <summary>
        /// 关联的考试
        /// </summary>
        [ForeignKey(nameof(QuizId))]
        public virtual Quiz Quiz { get; set; } = null!;

        /// <summary>
        /// 关联的学员
        /// </summary>
        [ForeignKey(nameof(MemberId))]
        public virtual Members Member { get; set; } = null!;
        #endregion

        #region 计算属性
        /// <summary>
        /// 是否已开始答题
        /// </summary>
        [NotMapped]
        public bool IsStarted => StartedAt.HasValue;

        /// <summary>
        /// 是否已完成评分
        /// </summary>
        [NotMapped]
        public bool IsScored => TotalScore.HasValue;

        /// <summary>
        /// 答题进度百分比
        /// </summary>
        [NotMapped]
        public decimal ProgressPercentage => QuizDurationSeconds > 0 
            ? Math.Min(100, Math.Round((decimal)ActualDurationSeconds / QuizDurationSeconds * 100, 2))
            : 0;
        #endregion
    }
}
