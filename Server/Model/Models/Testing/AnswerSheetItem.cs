using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Testing.Enums;

namespace Model.Models.Testing
{
    /// <summary>
    /// 答卷明细
    /// </summary>
    public class AnswerSheetItem : FullAuditableEntity
    {
        #region 关联信息
        /// <summary>
        /// 答卷ID
        /// </summary>
        [Display(Name = "答卷")]
        [Required]
        public long AnswerSheetId { get; set; }

        /// <summary>
        /// 试卷ID
        /// </summary>
        [Display(Name = "试卷")]
        [Required]
        public long TestPaperId { get; set; }

        /// <summary>
        /// 试卷题目ID
        /// </summary>
        [Display(Name = "试卷题目")]
        [Required]
        public long TestPaperQuestionId { get; set; }

        /// <summary>
        /// 题目ID
        /// </summary>
        [Display(Name = "题目")]
        [Required]
        public long QuestionId { get; set; }
        #endregion

        #region 答题内容
        /// <summary>
        /// 学员答案
        /// </summary>
        [Display(Name = "学员答案")]
        public string? StudentAnswer { get; set; }

        /// <summary>
        /// 答案类型
        /// </summary>
        [Display(Name = "答案类型")]
        public AnswerType AnswerType { get; set; } = AnswerType.Text;

        /// <summary>
        /// 是否正确
        /// </summary>
        [Display(Name = "是否正确")]
        public bool? IsCorrect { get; set; }

        /// <summary>
        /// 答题时长（秒）
        /// </summary>
        [Display(Name = "答题时长")]
        public int AnswerDurationSeconds { get; set; } = 0;

        /// <summary>
        /// 答题开始时间
        /// </summary>
        [Display(Name = "答题开始时间")]
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// 答题完成时间
        /// </summary>
        [Display(Name = "答题完成时间")]
        public DateTime? CompletedAt { get; set; }
        #endregion

        #region 评分信息
        /// <summary>
        /// 客观题得分
        /// </summary>
        [Display(Name = "客观题得分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ObjectiveScore { get; set; }

        /// <summary>
        /// 主观题得分
        /// </summary>
        [Display(Name = "主观题得分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? SubjectiveScore { get; set; }

        /// <summary>
        /// 实操题自动评分
        /// </summary>
        [Display(Name = "实操题自动评分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OperationAutoScore { get; set; }

        /// <summary>
        /// 实操题人工评分
        /// </summary>
        [Display(Name = "实操题人工评分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OperationManualScore { get; set; }

        /// <summary>
        /// 题目总得分
        /// </summary>
        [Display(Name = "题目总得分")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalScore { get; set; }

        /// <summary>
        /// 评分状态
        /// </summary>
        [Display(Name = "评分状态")]
        public ScoreStatus ScoreStatus { get; set; } = ScoreStatus.Pending;
        #endregion

        #region 实操相关
        /// <summary>
        /// 实操任务ID
        /// </summary>
        [Display(Name = "实操任务ID")]
        [StringLength(100)]
        public string? OperationTaskId { get; set; }

        /// <summary>
        /// 实操结果数据（JSON格式）
        /// </summary>
        [Display(Name = "实操结果数据")]
        public string? OperationResultData { get; set; }

        /// <summary>
        /// 上次同步时间
        /// </summary>
        [Display(Name = "上次同步时间")]
        public DateTime? LastSyncAt { get; set; }

        /// <summary>
        /// 同步结果消息
        /// </summary>
        [Display(Name = "同步结果")]
        [StringLength(500)]
        public string? SyncMessage { get; set; }

        /// <summary>
        /// 同步状态
        /// </summary>
        [Display(Name = "同步状态")]
        public SyncStatus SyncStatus { get; set; } = SyncStatus.Success;
        #endregion

        #region 扩展信息
        /// <summary>
        /// 答题轨迹（JSON格式）
        /// </summary>
        [Display(Name = "答题轨迹")]
        public string? AnswerTrace { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        [Display(Name = "备注信息")]
        [StringLength(500)]
        public string? Remarks { get; set; }
        #endregion

        #region 导航属性
        /// <summary>
        /// 关联的答卷
        /// </summary>
        [ForeignKey(nameof(AnswerSheetId))]
        public virtual AnswerSheet AnswerSheet { get; set; } = null!;

        /// <summary>
        /// 关联的试卷题目
        /// </summary>
        [ForeignKey(nameof(TestPaperQuestionId))]
        public virtual TestPaperQuestion TestPaperQuestion { get; set; } = null!;
        #endregion

        #region 计算属性
        /// <summary>
        /// 是否已答题
        /// </summary>
        [NotMapped]
        public bool IsAnswered => !string.IsNullOrEmpty(StudentAnswer);

        /// <summary>
        /// 是否已评分
        /// </summary>
        [NotMapped]
        public bool IsScored => TotalScore.HasValue;

        /// <summary>
        /// 答题效率（分/秒）
        /// </summary>
        [NotMapped]
        public decimal? AnswerEfficiency => AnswerDurationSeconds > 0 && TotalScore.HasValue 
            ? Math.Round(TotalScore.Value / AnswerDurationSeconds, 4) 
            : null;
        #endregion
    }
}
