using System;
using System.ComponentModel.DataAnnotations;
using Domain.Enums.Testing;
using Domain.Dtos;
using Domain.Entities.Testing;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// 试卷题目（编辑）请求DTO
    /// </summary>
    public class TestPaperQuestionReqDto
    {
        // 基本信息
        [Required]
        [Display(Name = "题目编号")]
        public int QuestionNumber { get; set; }

        [Display(Name = "来源类型")]
        public QuestionSourceType SourceType { get; set; } = QuestionSourceType.QuestionBank;

        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "排序序号")]
        public int SortOrder { get; set; } = 0;

        // 分数配置
        [Required]
        [Display(Name = "题目分值")]
        public decimal Score { get; set; } = 0;

        [Display(Name = "允许部分得分")]
        public bool AllowPartialScore { get; set; } = false;

        [Display(Name = "最低得分")]
        public decimal? MinScore { get; set; }

        // 显示配置
        [Display(Name = "显示方式")]
        public QuestionDisplayMode DisplayMode { get; set; } = QuestionDisplayMode.Normal;

        [Display(Name = "显示分值")]
        public bool ShowScore { get; set; } = true;

        [Display(Name = "是否必答")]
        public bool IsRequired { get; set; } = true;

        [Display(Name = "允许跳过")]
        public bool AllowSkip { get; set; } = false;

        // 备注信息
        [StringLength(500)]
        [Display(Name = "备注信息")]
        public string? Remarks { get; set; }

        [StringLength(500)]
        [Display(Name = "出题说明")]
        public string? Instructions { get; set; }

        // 关联关系
        [Required]
        [Display(Name = "关联试卷")]
        public long TestPaperId { get; set; }

        [Required]
        [Display(Name = "关联大题")]
        public long? SectionId { get; set; }

        [Display(Name = "关联题目")]
        public long? QuestionId { get; set; }

        [Display(Name = "题目分类")]
        public long QuestionCategoryId { get; set; }
    }

    /// <summary>
    /// 试卷题目（显示）
    /// </summary>
    public class TestPaperQuestionDto : TestPaperQuestionReqDto
    {
        public long Id { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 试卷题目 查询参数
    /// </summary>
    public class TestPaperQuestionParameter : BaseParameter
    {
        public long? TestPaperId { get; set; }
        public long? SectionId { get; set; }
        public long? QuestionId { get; set; }
        public long? QuestionCategoryId { get; set; }
        public QuestionSourceType? SourceType { get; set; }
        public QuestionDisplayMode? DisplayMode { get; set; }
        public bool? IsActive { get; set; }
        public int Limit { get; set; } = 1000;
    }
}

