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
    public class Course : FullAuditableEntity
    {
        /// <summary>
        /// 课程名称
        /// </summary>
        [Display(Name = "课程名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 课程编码 - 唯一标识
        /// </summary>
        [Display(Name = "课程编码")]
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 课程描述
        /// </summary>
        [Display(Name = "课程描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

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
        /// 封面图片
        /// </summary>
        [Display(Name = "封面图片")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; }

        /// <summary>
        /// 顺序
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 课程价格
        /// </summary>
        [Display(Name = "课程价格")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; } = 0;

        /// <summary>
        /// 预计学习时长（小时）
        /// </summary>
        [Display(Name = "预计学习时长")]
        public int? EstimatedHours { get; set; } = 0;

        /// <summary>
        /// 最大学员数量
        /// </summary>
        [Display(Name = "最大学员数量")]
        public int? MaxStudents { get; set; }

        /// <summary>
        /// 当前学员数量
        /// </summary>
        [Display(Name = "当前学员数量")]
        public int CurrentStudents { get; set; } = 0;

        /// <summary>
        /// 课程开始时间
        /// </summary>
        [Display(Name = "课程开始时间")]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 课程结束时间
        /// </summary>
        [Display(Name = "课程结束时间")]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 课程标签（JSON格式）
        /// </summary>
        [Display(Name = "课程标签")]
        [StringLength(500)]
        public string? Tags { get; set; }

        /// <summary>
        /// 课程评分
        /// </summary>
        [Display(Name = "课程评分")]
        [Column(TypeName = "decimal(3,2)")]
        public decimal? Rating { get; set; } = 0;
        

        /// <summary>long
        /// 主讲师ID
        /// </summary>
        [Display(Name = "主讲师")]
        public long? InstructorId { get; set; }

        /// <summary>
        /// 课程分类ID
        /// </summary>
        [Display(Name = "课程分类")]
        public long? CategoryId { get; set; }
    }
}
