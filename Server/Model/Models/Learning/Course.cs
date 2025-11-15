using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;  
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models
{
    /// <summary>
    /// 课程
    /// </summary>
    public class Course: FullAuditableEntity
    {

        /// <summary>
        /// 课程类型：1、公开课程  2、私有课程
        /// </summary>  
        [Display(Name = "课程类型")]
        public CourseType Type { get; set; } = CourseType.Public;

        /// <summary>
        /// 课程类型：1、公开课程  2、私有课程
        /// </summary>  
        [Display(Name = "课程难度级别")]
        public CourseLevel Level { get; set; } = CourseLevel.Beginner;

        /// <summary>
        /// 课程状态
        /// </summary>
        [Display(Name = "课程状态")]
        public CourseStatus Status { get; set; } = CourseStatus.Draft;

        /// <summary>
        /// 课程名称
        /// </summary>
        [Display(Name = "课程名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 课程描述
        /// </summary>
        [Display(Name = "课程描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        [Display(Name = "封面图片")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool Enable { get; set; }

        /// <summary>
        /// 顺序
        /// </summary>
        [Display(Name = "排序")]
        public int Sort { get; set; } = 0;
        
    }
}
