using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Learning
{
    /// <summary>
    /// 课程分类
    /// </summary>
    [Comment("课程分类表")]
    [Index(nameof(ParentId), Name = "IX_CourseCategory_ParentId")]
    [Index(nameof(IsActive), nameof(SortOrder), Name = "IX_CourseCategory_IsActive_SortOrder")]
    public class CourseCategory : CategoryEntity<long>
    {
        /// <summary>
        /// 分类颜色 - 用于前端显示
        /// </summary>
        [Display(Name = "分类颜色")]
        [Comment("分类颜色")]
        [StringLength(20)]
        public string? Color { get; set; }

        /// <summary>
        /// 是否显示在导航中
        /// </summary>
        [Display(Name = "显示在导航")]
        [Comment("是否显示在导航中")]
        public bool ShowInNav { get; set; } = true;

        /// <summary>
        /// 课程数量 - 冗余字段，提高查询性能
        /// </summary>
        [Display(Name = "课程数量")]
        [Comment("分类下的课程数量")]
        public int CourseCount { get; set; } = 0;

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        [Comment("分类备注")]
        [StringLength(1000)]
        public string? Remark { get; set; }

        // 导航属性
        /// <summary>
        /// 父分类
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual CourseCategory? Parent { get; set; }

        /// <summary>
        /// 子分类集合
        /// </summary>
        public virtual ICollection<CourseCategory> Children { get; set; } = new List<CourseCategory>();

        /// <summary>
        /// 该分类下的课程集合
        /// </summary>
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
