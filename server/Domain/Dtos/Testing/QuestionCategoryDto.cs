using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Dtos;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// 题目分类（编辑）请求DTO
    /// 继承通用 CategoryReqDto，保持与课程分类一致风格
    /// </summary>
    public class QuestionCategoryReqDto : CategoryReqDto
    {
        /// <summary>
        /// 所属题库ID
        /// </summary>
        [Required]
        [Display(Name = "所属题库")]
        public long QuestionBankId { get; set; }

        /// <summary>
        /// 所属课程ID（可空）
        /// </summary>
        [Display(Name = "所属课程")]
        public long? CourseId { get; set; }
    }

    /// <summary>
    /// 题目分类（显示）
    /// </summary>
    public class QuestionCategoryDto : QuestionCategoryReqDto
    {
        [Display(Name = "分类ID")]
        public long Id { get; set; }

        [Display(Name = "分类层级")]
        public int Level { get; set; }

        [Display(Name = "分类路径")]
        public string Path { get; set; } = string.Empty;

        [Display(Name = "题目数量")]
        public int QuestionCount { get; set; }

        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        public List<QuestionCategoryDto> Children { get; set; } = new();
    }

    /// <summary>
    /// 题目分类（客户端精简）
    /// </summary>
    public class QuestionCategoryClientDto
    {
        [Display(Name = "分类ID")]
        public long Id { get; set; }

        [Display(Name = "父分类")]
        public long? ParentId { get; set; }

        [Display(Name = "分类名称")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "分类编码")]
        public string? Code { get; set; }

        [Display(Name = "分类图标")]
        public string? Icon { get; set; }

        public List<QuestionCategoryClientDto> Children { get; set; } = new();
    }

    /// <summary>
    /// 题目分类查询参数
    /// </summary>
    public class QuestionCategoryParameter : BaseParameter
    {
        public long? ParentId { get; set; }
        public bool? IsActive { get; set; }
        public long? QuestionBankId { get; set; }
        public long? CourseId { get; set; }
        public bool IncludeNone { get; set; } = false;
        public int Limit { get; set; } = 100;
    }
}

