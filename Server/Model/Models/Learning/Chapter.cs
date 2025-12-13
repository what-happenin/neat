using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 课程章节
    /// </summary>
    public class Chapter : CategoryEntity<long>
    {
        /// <summary>
        /// 所属课程ID
        /// </summary>
        [Display(Name = "课程ID")]
        public long CourseId { get; set; }

        /// <summary>
        /// 是否为目录章节（纯结构性章节，不包含具体内容）
        /// </summary>
        [Display(Name = "是否为目录")]
        public bool IsDirectory { get; set; } = false;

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
        public DifficultyLevel? DifficultyLevel { get; set; }

        // 导航属性
        /// <summary>
        /// 父分类
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual Chapter? Parent { get; set; }

        /// <summary>
        /// 子章节
        /// </summary>
        public ICollection<Chapter> Children { get; set; } = new List<Chapter>();

        /// <summary>
        /// 章节内容
        /// </summary>
        public ICollection<Content> Contents { get; set; } = new List<Content>();
        
    }
}
