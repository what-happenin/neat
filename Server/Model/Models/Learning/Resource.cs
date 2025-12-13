using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 课程资源
    /// </summary>
    public class Resource : FullAuditableEntity
    {
        /// <summary>
        /// 资源名称
        /// </summary>
        [Display(Name = "资源名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 资源内容
        /// </summary>
        [Display(Name = "资源内容")]
        [Column(TypeName = "nvarchar(max)")]
        public string? Content { get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        [Display(Name = "资源类型")]
        public ResourceType ResourceType { get; set; } = ResourceType.Document;

        /// <summary>
        /// 资源URL
        /// </summary>
        [Display(Name = "资源URL")]
        [StringLength(500)]
        public string? Url { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        [Display(Name = "文件路径")]
        [StringLength(500)]
        public string? FilePath { get; set; }

        /// <summary>
        /// 文件大小(字节)
        /// </summary>
        [Display(Name = "文件大小")]
        public long FileSize { get; set; } = 0;

        /// <summary>
        /// 浏览量
        /// </summary>
        public int PageView { get; set; } = 0;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]

        public int SortOrder { get; set; } = 0;
        
        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 课程关联集合（仅用于导航，数据库可不创建外键约束）
        /// </summary>
        public ICollection<CourseResourceMap> CourseRelations { get; set; } = new List<CourseResourceMap>();
    }

}