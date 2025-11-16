using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Testing.Enums;

namespace Model.Models.Testing
{
    /// <summary>
    /// 考试答卷
    /// </summary>
    public class AnswerSheet : FullAuditableEntity
    {
        #region 基本信息
        /// <summary>
        /// 答卷编号
        /// </summary>
        [Display(Name = "答卷编号")]
        [StringLength(50)]
        public string? PaperCode { get; set; }

        /// <summary>
        /// 主试卷ID（固定题目时为0，随机题目或打乱顺序时录入主试卷的ID）
        /// </summary>
        [Display(Name = "主试卷")]
        public long MainTestPaperId { get; set; } = 0;

        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "试卷")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 测验Id
        /// </summary>
        [Display(Name = "测验")]
        [Required]
        public long QuizId { get; set; }

        /// <summary>
        /// 学员ID
        /// </summary>
        [Display(Name = "学员")]
        [Required]
        public long StudentId { get; set; }
        
        #endregion

        #region 答卷状态
        /// <summary>
        /// 是否已交卷
        /// </summary>
        [Display(Name = "是否已交卷")]
        public bool IsSubmitted { get; set; } = false;

        /// <summary>
        /// 交卷时间
        /// </summary>
        [Display(Name = "交卷时间")]
        public DateTime? SubmittedAt { get; set; }

        /// <summary>
        /// 是否及格
        /// </summary>
        [Display(Name = "是否及格")]
        public bool? IsPassed { get; set; }

        /// <summary>
        /// 答卷状态
        /// </summary>
        [Display(Name = "答卷状态")]
        public ExamPaperStatus Status { get; set; } = ExamPaperStatus.InProgress;
        #endregion

        #region 设备信息
        /// <summary>
        /// 客户端IP地址
        /// </summary>
        [Display(Name = "客户端IP")]
        [StringLength(50)]
        public string? ClientIpAddress { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Display(Name = "设备类型")]
        public DeviceType DeviceType { get; set; } = DeviceType.Computer;

        /// <summary>
        /// 用户代理信息
        /// </summary>
        [Display(Name = "用户代理")]
        [StringLength(500)]
        public string? UserAgent { get; set; }
        #endregion

        #region 时间统计
        /// <summary>
        /// 考试总时长（分钟）
        /// </summary>
        [Display(Name = "考试总时长")]
        public int ExamDurationMinutes { get; set; } = 0;

        /// <summary>
        /// 实际答题时长（分钟）
        /// </summary>
        [Display(Name = "实际答题时长")]
        public int ActualDurationMinutes { get; set; } = 0;

        /// <summary>
        /// 开始答题时间
        /// </summary>
        [Display(Name = "开始答题时间")]
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// 最后活动时间
        /// </summary>
        [Display(Name = "最后活动时间")]
        public DateTime? LastActivityAt { get; set; }
        #endregion

        #region 行为监控
        /// <summary>
        /// 切屏次数
        /// </summary>
        [Display(Name = "切屏次数")]
        public int WindowBlurCount { get; set; } = 0;

        /// <summary>
        /// 复制次数
        /// </summary>
        [Display(Name = "复制次数")]
        public int CopyCount { get; set; } = 0;

        /// <summary>
        /// 粘贴次数
        /// </summary>
        [Display(Name = "粘贴次数")]
        public int PasteCount { get; set; } = 0;

        /// <summary>
        /// 异常行为记录（JSON格式）
        /// </summary>
        [Display(Name = "异常行为记录")]
        [StringLength(2000)]
        public string? AbnormalBehaviors { get; set; }
        #endregion

        #region 评分信息
        /// <summary>
        /// 客观题得分
        /// </summary>
        [Display(Name = "客观题得分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ObjectiveScore { get; set; }

        /// <summary>
        /// 客观题评分时间
        /// </summary>
        [Display(Name = "客观题评分时间")]
        public DateTime? ObjectiveScoredAt { get; set; }

        /// <summary>
        /// 主观题得分
        /// </summary>
        [Display(Name = "主观题人工评分分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? SubjectiveScore { get; set; }

        /// <summary>
        /// 主观题评分时间
        /// </summary>
        [Display(Name = "主观题人工评分时间")]
        public DateTime? SubjectiveScoredAt { get; set; }

        /// <summary>
        /// 实操题自动评分
        /// </summary>
        [Display(Name = "实操题自动评分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OperationAutoScore { get; set; }

        /// <summary>
        /// 实操题自动评分时间
        /// </summary>
        [Display(Name = "实操题自动评分时间")]
        public DateTime? OperationAutoScoredAt { get; set; }

        /// <summary>
        /// 实操题人工评分
        /// </summary>
        [Display(Name = "实操题人工评分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OperationManualScore { get; set; }

        /// <summary>
        /// 实操题人工评分时间
        /// </summary>
        [Display(Name = "实操题人工评分时间")]
        public DateTime? OperationManualScoredAt { get; set; }

        /// <summary>
        /// 总成绩
        /// </summary>
        [Display(Name = "总成绩")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalScore { get; set; }

        /// <summary>
        /// 最终评分时间
        /// </summary>
        [Display(Name = "最终评分时间")]
        public DateTime? FinalScoredAt { get; set; }
        #endregion

        #region 扩展信息
        /// <summary>
        /// 备注信息
        /// </summary>
        [Display(Name = "备注信息")]
        [StringLength(1000)]
        public string? Remarks { get; set; }

        /// <summary>
        /// 扩展数据（JSON格式）
        /// </summary>
        [Display(Name = "扩展数据")]
        [StringLength(2000)]
        public string? ExtendedData { get; set; }
        #endregion

        #region 导航属性
        /// <summary>
        /// 关联的考试
        /// </summary>
        [ForeignKey(nameof(QuizId))]
        public virtual Quiz Quiz { get; set; } = null!;

        /// <summary>
        /// 关联的试卷
        /// </summary>
        [ForeignKey(nameof(TestPaperId))]
        public virtual TestPaper TestPaper { get; set; } = null!;

        /// <summary>
        /// 关联的学员
        /// </summary>
        [ForeignKey(nameof(StudentId))]
        public virtual Members Student { get; set; } = null!;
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
        public decimal ProgressPercentage => ExamDurationMinutes > 0 
            ? Math.Min(100, Math.Round((decimal)ActualDurationMinutes / ExamDurationMinutes * 100, 2))
            : 0;
        #endregion
    }
}
