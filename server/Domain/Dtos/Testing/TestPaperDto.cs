using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Domain.Enums.Testing;
using Domain.Dtos;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// 试卷编辑请求DTO（与课程/分类命名风格保持一致：ReqDto + Dto + Parameter）
    /// </summary>
    public class TestPaperReqDto
    {
        [Display(Name = "试卷名称")]
        [Required, StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "试卷编码")]
        [Required, StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "试卷描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "试卷类型")]
        public TestPaperType Type { get; set; } = TestPaperType.Fixed;

        [Display(Name = "试卷状态")]
        public TestPaperStatus Status { get; set; } = TestPaperStatus.Draft;

        [Display(Name = "难度级别")]
        public TestPaperDifficulty Difficulty { get; set; } = TestPaperDifficulty.Medium;

        [Display(Name = "适用范围")]
        public TestPaperScope Scope { get; set; } = TestPaperScope.Public;

        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "是否已组卷")]
        public bool IsComposed { get; set; } = false;

        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        [Display(Name = "总分")]
        public decimal TotalScore { get; set; } = 100;

        [Display(Name = "及格分数")]
        public decimal PassScore { get; set; } = 60;

        [Display(Name = "题目总数")]
        public int QuestionCount { get; set; } = 0;

        [Display(Name = "标签")]
        [StringLength(500)]
        public string? Tags { get; set; }

        [Display(Name = "关联题库ID")]
        public long? QuestionBankId { get; set; }
    }

    /// <summary>
    /// 试卷显示DTO（继承 ReqDto，补充只读字段）
    /// </summary>
    public class TestPaperDto : TestPaperReqDto
    {
        public long Id { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        [Display(Name = "最后修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 试卷查询参数
    /// </summary>
    public class TestPaperParameter : BaseParameter
    {
        public bool? IsActive { get; set; }
        public TestPaperType? Type { get; set; }
        public TestPaperDifficulty? Difficulty { get; set; }
        public long? QuestionBankId { get; set; }

        // /// <summary>
        // /// 试卷状态
        // /// </summary>
        // [Display(Name = "试卷状态")]
        // public new TestPaperStatus? Status { get; set; }

        public int Limit { get; set; } = 1000;
    }
}

