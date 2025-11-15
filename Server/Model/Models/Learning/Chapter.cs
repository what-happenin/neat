using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 章节
    /// </summary>
    public class Chapter : FullAuditableEntity
    {
        /// <summary>
        /// 课程Id
        /// </summary>
        [Display(Name = "课程ID")]
        public long? CourseId { get; set; }

        /// <summary>
        /// 分类Id
        /// </summary>
        [Display(Name = "分类ID")]
        public long? CategoryId { get; set; }

        /// <summary>
        /// 父章节ID
        /// </summary>
        [Display(Name = "父章节ID")]
        public long? ParentId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Display(Name = "名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [StringLength(1000)]
        public string? Description { get; set; }
        

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否必修
        /// </summary>
        [Display(Name = "是否必修")]
        public bool IsRequired { get; set; } = true;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 预计学习时长(分钟)
        /// </summary>
        [Display(Name = "预计学习时长")]
        public int EstimatedMinutes { get; set; } = 0;

        /// <summary>
        /// 难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        public DifficultyLevel DifficultyLevel { get; set; } = DifficultyLevel.Medium;

        // 导航属性
        /// <summary>
        /// 所属课程
        /// </summary>
        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// 父章节
        /// </summary>
        [ForeignKey("ParentId")]
        public virtual Chapter? Parent { get; set; }
       
    }
}
