using System;
using System.ComponentModel.DataAnnotations;
using Domain.Enums.Testing;
using Domain.Dtos;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// 测验（编辑）请求DTO
    /// 与课程/课程分类保持一致的命名规范：ReqDto + Dto + Parameter
    /// </summary>
    public class QuizReqDto
    {
        [Required, StringLength(200)]
        [Display(Name = "测验名称")]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "测验编码")]
        public string Code { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "测验描述")]
        public string? Description { get; set; }

        [Display(Name = "测验类型")]
        public QuizType Type { get; set; } = QuizType.Exam;

        [Display(Name = "练习类型")]
        public PracticeType? PracticeType { get; set; }

        [Display(Name = "内容类型")]
        public QuizContentType ContentType { get; set; } = QuizContentType.Theoretical;

        [Display(Name = "测验状态")]
        public QuizStatus Status { get; set; } = QuizStatus.Published;

        [StringLength(512)]
        [Display(Name = "封面图片")]
        public string? CoverUrl { get; set; }

        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        // 时间设置
        [Required]
        [Display(Name = "开始时间")]
        public DateTime? StartTime { get; set; }

        [Required]
        [Display(Name = "结束时间")]
        public DateTime? EndTime { get; set; }

        [Required]
        [Display(Name = "时长(分钟)")]
        public int Duration { get; set; }

        [Display(Name = "随到随考")]
        public bool IsFlexibleTime { get; set; } = false;

        [Display(Name = "仅考试当天可见")]
        public bool OnlyVisibleOnExamDay { get; set; } = false;

        [Display(Name = "限制评卷时间")]
        public bool IsJudgeTimeRestricted { get; set; } = false;

        [Display(Name = "评卷开始时间")]
        public DateTime? JudgeStartTime { get; set; }

        [Display(Name = "评卷结束时间")]
        public DateTime? JudgeEndTime { get; set; }

        [Display(Name = "包含全校老师评卷")]
        public bool IncludeAllTeachers { get; set; } = false;

        // 分数设置
        [Display(Name = "及格分数")]
        public decimal PassScore { get; set; } = 60;

        [Display(Name = "提交后显示成绩")]
        public bool ShowScoreAfterSubmit { get; set; } = true;

        [Display(Name = "允许查看错题")]
        public bool AllowViewWrongAnswers { get; set; } = false;

        // 考试控制
        [Display(Name = "最大考试次数")]
        public int MaxAttempts { get; set; } = 1;

        [Display(Name = "每人题目不同")]
        public bool IsDifferentForEach { get; set; } = false;

        [Display(Name = "打乱题目顺序")]
        public bool ShuffleQuestions { get; set; } = false;

        [Display(Name = "打乱选项顺序")]
        public bool ShuffleOptions { get; set; } = false;

        [Display(Name = "监控切屏")]
        public bool MonitorWindowBlur { get; set; } = false;

        [Display(Name = "显示帮助")]
        public bool ShowHelp { get; set; } = false;

        [Display(Name = "允许查看答案")]
        public bool AllowViewAnswer { get; set; } = false;

        [Display(Name = "允许查看解析")]
        public bool AllowViewExplanation { get; set; } = false;

        [StringLength(2000)]
        [Display(Name = "考试说明")]
        public string? Instructions { get; set; }

        // 中场休息
        [Display(Name = "中场休息")]
        public bool HasHalftime { get; set; } = false;

        [Display(Name = "中场休息开始")]
        public DateTime? HalftimeStartTime { get; set; }

        [Display(Name = "中场休息结束")]
        public DateTime? HalftimeEndTime { get; set; }

        // 自动评分
        [Display(Name = "启用自动实操评分")]
        public bool EnableAutoOperationScore { get; set; } = false;

        // 关联
        [Display(Name = "关联课程ID")]
        public long? CourseId { get; set; }

        [Required]
        [Display(Name = "关联试卷ID")]
        public long TestPaperId { get; set; }
    }

    /// <summary>
    /// 测验显示DTO
    /// </summary>
    public class QuizDto : QuizReqDto
    {
        public long Id { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 测验查询参数
    /// </summary>
    public class QuizParameter : BaseParameter
    {
        public bool? IsActive { get; set; }
        public QuizType? Type { get; set; }
        public PracticeType? PracticeType { get; set; }
        public QuizContentType? ContentType { get; set; }
        public long? CourseId { get; set; }
        public long? TestPaperId { get; set; }

        // public new QuizStatus? Status { get; set; } = QuizStatus.Published;
        public int Limit { get; set; } = 1000;
    }
}
