using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 站点频道 - 站点下的内容栏目（新闻/图集/下载等），决定该类内容开启哪些能力
    /// </summary>
    [Comment("站点频道")]
    [Index(nameof(SiteId))]
    [Index(nameof(Name))]
    [Index(nameof(Status))]
    [Index(nameof(SortOrder))]
    public class SiteChannels : AuditableEntity<int>
    {
        /// <summary>
        /// 所属站点ID
        /// </summary>
        [Display(Name = "所属站点")]
        [Comment("所属站点ID")]
        public int SiteId { get; set; }

        /// <summary>
        /// 频道名称 - 频道 URL 路由标识
        /// </summary>
        [Display(Name = "频道名称")]
        [Comment("频道名称")]
        [StringLength(128)]
        public string? Name { get; set; }

        /// <summary>
        /// 频道标题
        /// </summary>
        [Display(Name = "频道标题")]
        [Comment("频道标题")]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 是否开启评论
        /// </summary>
        [Display(Name = "是否开启评论")]
        [Comment("是否开启评论")]
        public bool IsComment { get; set; } = false;

        /// <summary>
        /// 是否开启相册
        /// </summary>
        [Display(Name = "是否开启相册")]
        [Comment("是否开启相册")]
        public bool IsAlbum { get; set; } = false;

        /// <summary>
        /// 是否开启附件
        /// </summary>
        [Display(Name = "是否开启附件")]
        [Comment("是否开启附件")]
        public bool IsAttach { get; set; } = false;

        /// <summary>
        /// 是否允许投稿
        /// </summary>
        [Display(Name = "是否允许投稿")]
        [Comment("是否允许投稿")]
        public bool IsContribute { get; set; } = false;

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序值")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 启用状态
        /// </summary>
        [Display(Name = "状态")]
        [Comment("启用状态")]
        public EnableStatus Status { get; set; } = EnableStatus.Enabled;

        /// <summary>
        /// 字段列表
        /// </summary>
        public ICollection<SiteChannelFields> Fields { get; set; } = new List<SiteChannelFields>();

        /// <summary>
        /// 站点信息
        /// </summary>
        [ForeignKey("SiteId")]
        public Sites? Site { get; set; }
    }
}
