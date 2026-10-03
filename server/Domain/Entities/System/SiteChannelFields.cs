using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 频道扩展字段 - 频道内容的附加字段定义
    /// </summary>
    [Comment("频道扩展字段")]
    [Index(nameof(ChannelId))]
    [Index(nameof(Name))]
    public class SiteChannelFields : AuditableEntity<int>
    {
        /// <summary>
        /// 所属频道ID
        /// </summary>
        [Display(Name = "所属频道")]
        [Comment("所属频道ID")]
        public int ChannelId { get; set; }

        /// <summary>
        /// 字段名
        /// </summary>
        [Display(Name = "字段名")]
        [Comment("字段名")]
        [StringLength(128)]
        public string? Name { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Comment("标题")]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 控件类型
        /// </summary>
        [Display(Name = "控件类型")]
        [Comment("控件类型")]
        [StringLength(128)]
        public string? ControlType { get; set; }

        /// <summary>
        /// 选项列表
        /// </summary>
        [Display(Name = "选项列表")]
        [Comment("选项列表")]
        public string? ItemOption { get; set; }

        /// <summary>
        /// 默认值
        /// </summary>
        [Display(Name = "默认值")]
        [Comment("默认值")]
        [StringLength(512)]
        public string? DefaultValue { get; set; }

        /// <summary>
        /// 是否密码框
        /// </summary>
        [Display(Name = "是否密码框")]
        [Comment("是否密码框")]
        public bool IsPassword { get; set; } = false;

        /// <summary>
        /// 是否必填
        /// </summary>
        [Display(Name = "是否必填")]
        [Comment("是否必填")]
        public bool IsRequired { get; set; } = false;

        /// <summary>
        /// 编辑器类型
        /// </summary>
        [Display(Name = "编辑器")]
        [Comment("编辑器类型")]
        public ChannelEditorType EditorType { get; set; } = ChannelEditorType.Standard;

        /// <summary>
        /// 验证提示信息
        /// </summary>
        [Display(Name = "验证提示信息")]
        [Comment("验证提示信息")]
        [StringLength(255)]
        public string? ValidTipMsg { get; set; }

        /// <summary>
        /// 验证失败提示信息
        /// </summary>
        [Display(Name = "验证失败提示信息")]
        [Comment("验证失败提示信息")]
        [StringLength(255)]
        public string? ValidErrorMsg { get; set; }

        /// <summary>
        /// 验证正则表达式
        /// </summary>
        [Display(Name = "验证正则表达式")]
        [Comment("验证正则表达式")]
        [StringLength(255)]
        public string? ValidPattern { get; set; }

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序值")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 频道信息
        /// </summary>
        [ForeignKey("ChannelId")]
        public SiteChannels? Channel { get; set; }
    }
}
