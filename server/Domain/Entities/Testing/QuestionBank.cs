using Domain.Abstractions.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Testing
{
    /// <summary>
    /// 题库
    /// </summary>
    [Table("QuestionBank", Schema = "testing")]
    [Comment("题库表")]
    [Index(nameof(CourseId))]
    public class QuestionBank : AuditableEntity
    {
        /// <summary>
        /// 题库名称
        /// </summary>
        [Display(Name = "题库名称")]
        [Comment("题库名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 题库描述
        /// </summary>
        [Display(Name = "题库描述")]
        [Comment("题库描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 课程Id
        /// </summary>
        [Display(Name = "所属课程")]
        [Comment("所属课程ID")]
        public long? CourseId { get; set; }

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
        /// 题库封面图片
        /// </summary>
        [Display(Name = "封面图片")]
        [StringLength(512)]
        [Comment("题库封面图片")]
        public string? Cover { get; set; }

        /// <summary>
        /// 题库标签（JSON格式）
        /// </summary>
        [Display(Name = "题库标签")]
        [StringLength(500)]
        [Comment("题库标签")]
        public string? Tags { get; set; }

        /// <summary>
        /// 题目总数（统计字段）
        /// </summary>
        [Display(Name = "题目总数")]
        [Comment("题目总数")]
        public int QuestionCount { get; set; } = 0;
        
    }
}
