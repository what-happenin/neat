using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;

namespace Model.Models.Testing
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
        public long? CourseId { get; set; }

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
       
    }
}
