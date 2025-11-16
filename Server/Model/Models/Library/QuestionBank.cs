using Model.Abstractions.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Models.QuestionLibrary
{
    /// <summary>
    /// 题库
    /// </summary>
    public class QuestionBank : AuditableEntity
    {
        /// <summary>
        /// 题库名称
        /// </summary>
        [Display(Name = "题库名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 题库描述
        /// </summary>
        [Display(Name = "题库描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 课程Id
        /// </summary>
        [Display(Name = "所属课程")]
        [Required]
        public long CourseId { get; set; }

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
        /// 题库封面图片
        /// </summary>
        [Display(Name = "封面图片")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 题库标签（JSON格式）
        /// </summary>
        [Display(Name = "题库标签")]
        [StringLength(500)]
        public string? Tags { get; set; }

        /// <summary>
        /// 题目总数（统计字段）
        /// </summary>
        [Display(Name = "题目总数")]
        public int QuestionCount { get; set; } = 0;

        // --- 导航属性 ---

        /// <summary>
        /// 所属科目（导航属性）
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// 题库中的题目列表（导航属性）
        /// </summary>
        [InverseProperty(nameof(Question.QuestionBank))]
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

        /// <summary>
        /// 题库分类列表（导航属性）
        /// </summary>
        [InverseProperty(nameof(QuestionCategory.QuestionBank))]
        public virtual ICollection<QuestionCategory> Categories { get; set; } = new List<QuestionCategory>();
    }
}
