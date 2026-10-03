using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Entities.System;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.OAuth
{
    /// <summary>
    /// 第三方开放平台配置 - 站点接入某个开放平台（QQ/微信等）所需的凭据
    /// </summary>
    [Comment("第三方开放平台配置")]
    [Index(nameof(SiteId))]
    [Index(nameof(Provider))]
    [Index(nameof(Type))]
    [Index(nameof(Status))]
    public class OAuthProviders : AuditableEntity<int>
    {
        /// <summary>
        /// 所属站点ID
        /// </summary>
        [Display(Name = "所属站点")]
        [Comment("所属站点ID")]
        public int SiteId { get; set; }

        /// <summary>
        /// 平台标识
        /// qq|wechat
        /// </summary>
        [Display(Name = "平台标识")]
        [Comment("平台标识")]
        [StringLength(128)]
        public string? Provider { get; set; }

        /// <summary>
        /// 接口类型
        /// web(网站)|mp(小程序)|app
        /// </summary>
        [Display(Name = "接口类型")]
        [Comment("接口类型")]
        [StringLength(128)]
        public string? Type { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Comment("标题")]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 显示图标
        /// </summary>
        [Display(Name = "显示图标")]
        [Comment("显示图标")]
        [StringLength(512)]
        public string? ImgUrl { get; set; }

        /// <summary>
        /// 开放平台提供的AppId
        /// </summary>
        [Display(Name = "AppId")]
        [Comment("AppId")]
        [StringLength(512)]
        public string? ClientId { get; set; }

        /// <summary>
        /// 开放平台提供的AppKey
        /// </summary>
        [Display(Name = "AppKey")]
        [Comment("AppKey")]
        [StringLength(512)]
        public string? ClientSecret { get; set; }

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
        /// 站点信息
        /// </summary>
        [ForeignKey("SiteId")]
        public Sites? Site { get; set; }
    }
}
