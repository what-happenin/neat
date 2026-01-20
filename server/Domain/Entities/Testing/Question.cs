using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;
using Domain.Enums.Testing;
using Domain.Entities.Learning;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 题目实体
    /// </summary>
    [Table("Question", Schema = "testing")]
    [Comment("题目表")]
    [Index(nameof(QuestionBankId))]
    [Index(nameof(CategoryId))]
    [Index(nameof(CourseId))]
    public class Question : FullAuditableEntity
    {
        /// <summary>
        /// 题目类型
        /// </summary>
        [Display(Name = "题目类型")]
        [Comment("题目类型")]
        [Required]
        public QuestionType Type { get; set; }

        /// <summary>
        /// 题目标题
        /// </summary>
        [Display(Name = "题目标题")]
        [Comment("题目标题")]
        [StringLength(1000)]
        public string? Title { get; set; }

        /// <summary>
        /// 题目内容/描述
        /// </summary>
        [Display(Name = "题目内容")]
        [Comment("题目内容")]
        [StringLength(4000)]
        [Required]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 选项内容（JSON格式存储）
        /// </summary>
        [Display(Name = "选项内容")]
        [Comment("选项内容（JSON）")]
        [Column(TypeName = "text")]
        public string? Options { get; set; }

        /// <summary>
        /// 正确答案
        /// </summary>
        [Display(Name = "正确答案")]
        [Comment("正确答案")]
        [StringLength(500)]
        public string? Answer { get; set; }

        /// <summary>
        /// 答案解析
        /// </summary>
        [Display(Name = "答案解析")]
        [Comment("答案解析")]
        [Column(TypeName = "text")]
        public string? Explanation { get; set; }

        /// <summary>
        /// 题目难度
        /// </summary>
        [Display(Name = "题目难度")]
        [Comment("题目难度")]
        public QuestionDifficulty? Difficulty { get; set; }

        /// <summary>
        /// 题目分值
        /// </summary>
        [Display(Name = "题目分值")]
        [Comment("题目分值")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal? Score { get; set; } = 0;

        /// <summary>
        /// 题库ID
        /// </summary>
        [Display(Name = "所属题库")]
        [Comment("所属题库ID")]
        [Required]
        public long QuestionBankId { get; set; }

        /// <summary>
        /// 题目分类ID
        /// </summary>
        [Display(Name = "题目分类")]
        [Comment("题目分类ID")]
        [Required]
        public long CategoryId { get; set; }

        /// <summary>
        /// 课程ID（可空，兼容历史）
        /// </summary>
        [Display(Name = "所属课程")]
        [Comment("所属课程ID")]
        public long? CourseId { get; set; }

        /// <summary>
        /// 是否显示
        /// </summary>
        [Display(Name = "是否显示")]
        [Comment("是否显示")]
        public bool IsVisible { get; set; } = true;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 题目标签（多个标签用逗号分隔）
        /// </summary>
        [Display(Name = "题目标签")]
        [StringLength(500)]
        [Comment("题目标签")]
        public string? Tags { get; set; }

        /// <summary>
        /// 使用次数统计
        /// </summary>
        [Display(Name = "使用次数")]
        [Comment("使用次数")]
        public int UsageCount { get; set; } = 0;

        /// <summary>
        /// 正确率统计
        /// </summary>
        [Display(Name = "正确率")]
        [Column(TypeName = "decimal(5,4)")]
        [Comment("正确率")]
        public decimal CorrectRate { get; set; } = 0;
        
    }
}
