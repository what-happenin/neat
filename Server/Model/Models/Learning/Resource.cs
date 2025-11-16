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
        /// 任务ID
        /// </summary>
        [Display(Name = "任务ID")]
        public long CourseId { get; set; }

        /// <summary>
        /// 资源名称
        /// </summary>
        [Display(Name = "资源名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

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

        // 导航属性
        /// <summary>
        /// 所属课程
        /// </summary>
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; } = null!;
    }

}