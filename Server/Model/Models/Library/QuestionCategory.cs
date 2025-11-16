using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.QuestionLibrary.Enums;

namespace Model.Models.QuestionLibrary
{
    /// <summary>
    /// 题目分类
    /// </summary>
    public class QuestionCategory : AuditableEntity
    {
        /// <summary>
        /// 分类名称
        /// </summary>
        [Display(Name = "分类名称")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分类描述
        /// </summary>
        [Display(Name = "分类描述")]
        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 父级分类ID（支持多级分类）
        /// </summary>
        [Display(Name = "父级分类")]
        public long? ParentId { get; set; }

        /// <summary>
        /// 所属题库ID
        /// </summary>
        [Display(Name = "所属题库")]
        [Required]
        public long QuestionBankId { get; set; }

        /// <summary>
        /// 课程Id
        /// </summary>
        [Display(Name = "所属课程")]
        [Required]
        public long CourseId { get; set; }

        /// <summary>
        /// 分类级别（1-一级分类，2-二级分类，以此类推）
        /// </summary>
        [Display(Name = "分类级别")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 分类路径（如：1,2,3）
        /// </summary>
        [Display(Name = "分类路径")]
        [StringLength(200)]
        public string? Path { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 分类图标
        /// </summary>
        [Display(Name = "分类图标")]
        [StringLength(100)]
        public string? Icon { get; set; }

        /// <summary>
        /// 题目数量（统计字段）
        /// </summary>
        [Display(Name = "题目数量")]
        public int QuestionCount { get; set; } = 0;

        // --- 导航属性 ---

        /// <summary>
        /// 所属题库（导航属性）
        /// </summary>
        [ForeignKey(nameof(QuestionBankId))]
        public virtual QuestionBank? QuestionBank { get; set; }

        /// <summary>
        /// 所属科目（导航属性）
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// 父分类（导航属性）
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual QuestionCategory? Parent { get; set; }

        /// <summary>
        /// 子分类列表（导航属性）
        /// </summary>
        [InverseProperty(nameof(Parent))]
        public virtual ICollection<QuestionCategory> Children { get; set; } = new List<QuestionCategory>();

        /// <summary>
        /// 该分类下的题目列表（导航属性）
        /// </summary>
        [InverseProperty(nameof(Question.Category))]
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
