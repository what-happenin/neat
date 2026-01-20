using System;
using System.ComponentModel.DataAnnotations;
using Domain.Enums.Testing;
using Domain.Dtos;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// 答卷明细（编辑）请求DTO
    /// </summary>
    public class AnswerSheetItemReqDto
    {
        // 关联信息
        [Required]
        [Display(Name = "答卷")]
        public long AnswerSheetId { get; set; }

        [Required]
        [Display(Name = "试卷")]
        public long TestPaperId { get; set; }

        [Required]
        [Display(Name = "试卷题目")]
        public long TestPaperQuestionId { get; set; }

        [Required]
        [Display(Name = "题目")]
        public long QuestionId { get; set; }

        // 答题内容
        [Display(Name = "用户答案")]
        public string? MemberAnswer { get; set; }

        [Display(Name = "答案类型")]
        public AnswerType AnswerType { get; set; } = AnswerType.Text;

        [Display(Name = "是否正确")]
        public bool? IsCorrect { get; set; }

        // 评分信息
        [Display(Name = "客观题得分")]
        public decimal? ObjectiveScore { get; set; }

        [Display(Name = "实操题得分")]
        public decimal? OperationScore { get; set; }

        [Display(Name = "实操题自动评分")]
        public decimal? OperationAutoScore { get; set; }

        [Display(Name = "实操题人工评分")]
        public decimal? OperationManualScore { get; set; }

        [Display(Name = "题目总得分")]
        public decimal? TotalScore { get; set; }

        [Display(Name = "评分状态")]
        public ScoreStatus ScoreStatus { get; set; } = ScoreStatus.Pending;

        // 实操相关
        [StringLength(100)]
        [Display(Name = "实操任务ID")]
        public string? OperationTaskId { get; set; }

        [Display(Name = "实操结果数据")]
        public string? OperationResultData { get; set; }

        [Display(Name = "上次同步时间")]
        public DateTime? LastSyncAt { get; set; }

        [StringLength(500)]
        [Display(Name = "同步结果")]
        public string? SyncMessage { get; set; }

        [Display(Name = "同步状态")]
        public SyncStatus SyncStatus { get; set; } = SyncStatus.Success;
    }

    /// <summary>
    /// 答卷明细（显示）
    /// </summary>
    public class AnswerSheetItemDto : AnswerSheetItemReqDto
    {
        public long Id { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 答卷明细 查询参数
    /// </summary>
    public class AnswerSheetItemParameter : BaseParameter
    {
        public long? AnswerSheetId { get; set; }
        public long? TestPaperId { get; set; }
        public long? TestPaperQuestionId { get; set; }
        public long? QuestionId { get; set; }
        public AnswerType? AnswerType { get; set; }
        public ScoreStatus? ScoreStatus { get; set; }
        public bool? IsCorrect { get; set; }
        public DateTime? LastSyncAtFrom { get; set; }
        public DateTime? LastSyncAtTo { get; set; }
        public int Limit { get; set; }
    }
}

