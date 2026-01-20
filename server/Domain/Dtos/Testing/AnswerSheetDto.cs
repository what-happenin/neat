using System;
using System.ComponentModel.DataAnnotations;
using Domain.Enums.Testing;
using Domain.Dtos;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// 答卷（编辑）请求DTO
    /// </summary>
    public class AnswerSheetReqDto
    {
        [Required]
        [Display(Name = "测验")]
        public long QuizId { get; set; }

        [Required]
        [Display(Name = "会员/学员")]
        public int MemberId { get; set; }

        // 答卷状态
        [Display(Name = "是否已交卷")]
        public bool IsSubmitted { get; set; } = false;

        [Display(Name = "交卷时间")]
        public DateTime? SubmittedAt { get; set; }

        [Display(Name = "是否及格")]
        public bool? IsPassed { get; set; }

        [Display(Name = "答卷状态")]
        public ExamPaperStatus Status { get; set; } = ExamPaperStatus.InProgress;

        // 设备信息
        [StringLength(50)]
        [Display(Name = "客户端IP")]
        public string? ClientIpAddress { get; set; }

        [Display(Name = "设备类型")]
        public DeviceType DeviceType { get; set; } = DeviceType.Computer;

        [StringLength(500)]
        [Display(Name = "会员代理信息")]
        public string? MemberAgent { get; set; }

        // 时间统计
        [Display(Name = "测验总时长(秒)")]
        public int QuizDurationSeconds { get; set; } = 0;

        [Display(Name = "实际答题时长(秒)")]
        public int ActualDurationSeconds { get; set; } = 0;

        [Display(Name = "开始答题时间")]
        public DateTime? StartedAt { get; set; }

        [Display(Name = "最后活动时间")]
        public DateTime? LastActivityAt { get; set; }

        // 行为监控
        [Display(Name = "切屏次数")]
        public int WindowBlurCount { get; set; } = 0;

        [Display(Name = "复制次数")]
        public int CopyCount { get; set; } = 0;

        [Display(Name = "粘贴次数")]
        public int PasteCount { get; set; } = 0;

        [StringLength(2000)]
        [Display(Name = "异常行为记录")]
        public string? AbnormalBehaviors { get; set; }

        // 评分信息
        [Display(Name = "客观题得分")]
        public decimal? ObjectiveScore { get; set; }

        [Display(Name = "客观题评分时间")]
        public DateTime? ObjectiveScoredAt { get; set; }

        [Display(Name = "主观题得分")]
        public decimal? SubjectiveScore { get; set; }

        [Display(Name = "主观题评分时间")]
        public DateTime? SubjectiveScoredAt { get; set; }

        [Display(Name = "实操题自动评分")]
        public decimal? OperationAutoScore { get; set; }

        [Display(Name = "实操题自动评分时间")]
        public DateTime? OperationAutoScoredAt { get; set; }

        [Display(Name = "实操题人工评分")]
        public decimal? OperationManualScore { get; set; }

        [Display(Name = "实操题人工评分时间")]
        public DateTime? OperationManualScoredAt { get; set; }

        [Display(Name = "总成绩")]
        public decimal? TotalScore { get; set; }

        [Display(Name = "最终评分时间")]
        public DateTime? FinalScoredAt { get; set; }
    }

    /// <summary>
    /// 答卷（显示）
    /// </summary>
    public class AnswerSheetDto : AnswerSheetReqDto
    {
        public long Id { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 答卷查询参数
    /// </summary>
    public class AnswerSheetParameter : BaseParameter
    {
        public long? QuizId { get; set; }

        public long? TestPaperId { get; set; }
        public int? MemberId { get; set; }
        public bool? IsSubmitted { get; set; }
        // public new ExamPaperStatus? Status { get; set; }
        public DeviceType? DeviceType { get; set; }
        public DateTime? StartedAtFrom { get; set; }
        public DateTime? StartedAtTo { get; set; }
        public DateTime? SubmittedAtFrom { get; set; }
        public DateTime? SubmittedAtTo { get; set; }

        public int Limit { get; set; }
    }
}

