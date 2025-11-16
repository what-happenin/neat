using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.QuestionLibrary.Enums;

namespace Model.Models.QuestionLibrary
{
    /// <summary>
    /// 题目实体
    /// </summary>
    public class Question : AuditableEntity
    {
        /// <summary>
        /// 题目类型
        /// </summary>
        [Display(Name = "题目类型")]
        [Required]
        public QuestionType Type { get; set; }

        /// <summary>
        /// 题目标题
        /// </summary>
        [Display(Name = "题目标题")]
        [Required]
        [StringLength(1000)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 题目内容/描述
        /// </summary>
        [Display(Name = "题目内容")]
        [StringLength(4000)]
        public string? Content { get; set; }

        /// <summary>
        /// 选项内容（JSON格式存储）
        /// </summary>
        [Display(Name = "选项内容")]
        [Column(TypeName = "text")]
        public string? Options { get; set; }

        /// <summary>
        /// 正确答案
        /// </summary>
        [Display(Name = "正确答案")]
        [Required]
        [StringLength(500)]
        public string Answer { get; set; } = string.Empty;

        /// <summary>
        /// 答案解析
        /// </summary>
        [Display(Name = "答案解析")]
        [Column(TypeName = "text")]
        public string? Explanation { get; set; }

        /// <summary>
        /// 题目难度
        /// </summary>
        [Display(Name = "题目难度")]
        [Required]
        public QuestionDifficulty Difficulty { get; set; }

        /// <summary>
        /// 题目分值
        /// </summary>
        [Display(Name = "题目分值")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal? Score { get; set; } = 0;

        /// <summary>
        /// 所属题库ID
        /// </summary>
        [Display(Name = "所属题库")]
        [Required]
        public long QuestionBankId { get; set; }

        /// <summary>
        /// 题目分类ID
        /// </summary>
        [Display(Name = "题目分类")]
        public long? CategoryId { get; set; }

        /// <summary>
        /// 科目ID
        /// </summary>
        [Display(Name = "所属科目")]
        [Required]
        public long CourseId { get; set; }

        /// <summary>
        /// 是否在练习中显示
        /// </summary>
        [Display(Name = "练习中显示")]
        public bool IsVisible { get; set; } = true;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 题目标签（多个标签用逗号分隔）
        /// </summary>
        [Display(Name = "题目标签")]
        [StringLength(500)]
        public string? Tags { get; set; }

        /// <summary>
        /// 使用次数统计
        /// </summary>
        [Display(Name = "使用次数")]
        public int UsageCount { get; set; } = 0;

        /// <summary>
        /// 正确率统计
        /// </summary>
        [Display(Name = "正确率")]
        [Column(TypeName = "decimal(5,4)")]
        public decimal CorrectRate { get; set; } = 0;

        // --- 导航属性 ---

        /// <summary>
        /// 所属题库（导航属性）
        /// </summary>
        [ForeignKey(nameof(QuestionBankId))]
        public virtual QuestionBank? QuestionBank { get; set; }

        /// <summary>
        /// 所属分类（导航属性）
        /// </summary>
        [ForeignKey(nameof(CategoryId))]
        public virtual QuestionCategory? Category { get; set; }

        /// <summary>
        /// 所属科目（导航属性）
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }
    }
}
