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
    public class Chapter : FullAuditableEntity
    {
        /// <summary>
        /// 所属课程ID
        /// </summary>
        [Display(Name = "课程ID")]
        public long CourseId { get; set; }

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
        /// 章节层级 - 1=章, 2=节, 3=知识点
        /// </summary>
        [Display(Name = "章节层级")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 章节路径 - 用于快速查询子章节，格式：/guid1/guid2/
        /// </summary>
        [Display(Name = "章节路径")]
        [StringLength(500)]
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 是否为目录章节（纯结构性章节，不包含具体内容）
        /// </summary>
        [Display(Name = "是否为目录")]
        public bool IsDirectory { get; set; } = false;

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

        // --- 导航属性 ---

        /// <summary>
        /// 所属课程
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course Course { get; set; } = new Course();

        /// <summary>
        /// 父章节
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual Chapter? Parent { get; set; }

        /// <summary>
        /// 子章节集合
        /// </summary>
        public virtual ICollection<Chapter> Children { get; set; } = new List<Chapter>();

        /// <summary>
        /// 章节内容集合
        /// </summary>
        public virtual ICollection<Content> Contents { get; set; } = new List<Content>();

        /// <summary>
        /// 章节知识库集合（一个章节可以有多个知识库）
        /// </summary>
        public virtual ICollection<Knowledge> Knowledges { get; set; } = new List<Knowledge>();
    }
}
