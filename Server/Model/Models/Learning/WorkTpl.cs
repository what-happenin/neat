using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 作业模板 - 支持拖拽表单设计
    /// </summary>
    public class WorkTemplate : FullAuditableEntity
    {
        /// <summary>
        /// 模板名称
        /// </summary>
        [Display(Name = "模板名称")]
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 模板描述
        /// </summary>
        [Display(Name = "模板描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 表单配置（JSON格式存储拖拽表单的完整配置）
        /// </summary>
        [Display(Name = "表单配置")]
        [Column(TypeName = "nvarchar(max)")]
        public string FormConfig { get; set; } = string.Empty;

        /// <summary>
        /// 表单字段配置（JSON格式存储字段定义）
        /// </summary>
        [Display(Name = "表单字段")]
        [Column(TypeName = "nvarchar(max)")]
        public string FormFields { get; set; } = string.Empty;

        /// <summary>
        /// 评分规则配置（JSON格式存储评分标准）
        /// </summary>
        [Display(Name = "评分规则")]
        [Column(TypeName = "nvarchar(max)")]
        public string? ScoringRules { get; set; }

        /// <summary>
        /// 模板类型
        /// </summary>
        [Display(Name = "模板类型")]
        public WorkType TemplateType { get; set; } = WorkType.Individual;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 是否为系统模板
        /// </summary>
        [Display(Name = "系统模板")]
        public bool IsSystemTemplate { get; set; } = false;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;

        // --- 导航属性 ---

        /// <summary>
        /// 使用此模板的作业集合
        /// </summary>
        public virtual ICollection<Work> Works { get; set; } = new List<Work>();
    }
}
