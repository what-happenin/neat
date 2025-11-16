using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;

namespace Model.Models.Learning
{
    /// <summary>
    /// 课程分类
    /// </summary>
    public class CourseCategory : FullAuditableEntity
    {
        /// <summary>
        /// 分类名称
        /// </summary>
        [Display(Name = "分类名称")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分类编码 - 唯一标识
        /// </summary>
        [Display(Name = "分类编码")]
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 分类描述
        /// </summary>
        [Display(Name = "分类描述")]
        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 父分类ID - 支持多级分类
        /// </summary>
        [Display(Name = "父分类")]
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 分类层级 - 从1开始
        /// </summary>
        [Display(Name = "分类层级")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 分类路径 - 用于快速查询子分类，格式：/1/2/3/
        /// </summary>
        [Display(Name = "分类路径")]
        [StringLength(500)]
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 分类图标
        /// </summary>
        [Display(Name = "分类图标")]
        [StringLength(100)]
        public string? Icon { get; set; }

        /// <summary>
        /// 分类封面图片
        /// </summary>
        [Display(Name = "分类封面")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 分类颜色 - 用于前端显示
        /// </summary>
        [Display(Name = "分类颜色")]
        [StringLength(20)]
        public string? Color { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool Enable { get; set; } = true;

        /// <summary>
        /// 是否显示在导航中
        /// </summary>
        [Display(Name = "显示在导航")]
        public bool ShowInNav { get; set; } = true;

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 课程数量 - 冗余字段，提高查询性能
        /// </summary>
        [Display(Name = "课程数量")]
        public int CourseCount { get; set; } = 0;

        /// <summary>
        /// 扩展属性 - JSON格式存储额外信息
        /// </summary>
        [Display(Name = "扩展属性")]
        [Column(TypeName = "text")]
        public string? ExtendedProperties { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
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