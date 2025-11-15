using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Model.Abstractions.Entities;
using Model.Models.Learning.Enums;

namespace Model.Models.Learning
{
    /// <summary>
    /// 知识库
    /// </summary>
    public class Repository : FullAuditableEntity
    {
        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 内容
        /// </summary>
        [Display(Name = "内容")]
        public string? Content { get; set; }

        /// <summary>
        /// 内容类型
        /// </summary>
        [Display(Name = "内容类型")]
        public ContentType ContentType { get; set; } = ContentType.Knowledge;

        /// <summary>
        /// 标签
        /// </summary>
        [Display(Name = "标签")]
        public List<string>? Tags { get; set; }

        /// <summary>
        /// 关键词
        /// </summary>
        [Display(Name = "关键词")]
        public List<string>? Keywords { get; set; }

        /// <summary>
        /// 访问级别
        /// </summary>
        [Display(Name = "访问级别")]
        public AccessLevel AccessLevel { get; set; } = AccessLevel.Public;

        /// <summary>
        /// 状态
        /// </summary>
        [Display(Name = "状态")]
        public RepositoryStatus Status { get; set; } = RepositoryStatus.Draft;

        /// <summary>
        /// 浏览次数
        /// </summary>
        [Display(Name = "浏览次数")]
        public int ViewCount { get; set; } = 0;

        /// <summary>
        /// 点赞次数
        /// </summary>
        [Display(Name = "点赞次数")]
        public int LikeCount { get; set; } = 0;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序号")]
        public int SortOrder { get; set; } = 0;
    }

    /// <summary>
    /// 访问级别枚举
    /// </summary>
    public enum AccessLevel
    {
        [Display(Name = "公开")]
        Public = 1,
        [Display(Name = "内部")]
        Internal = 2,
        [Display(Name = "私有")]
        Private = 3
    }

    /// <summary>
    /// 知识库状态枚举
    /// </summary>
    public enum RepositoryStatus
    {
        [Display(Name = "草稿")]
        Draft = 0,
        [Display(Name = "已发布")]
        Published = 1,
        [Display(Name = "已归档")]
        Archived = 2
    }
}