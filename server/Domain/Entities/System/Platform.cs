using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 实训平台信息表
    /// </summary>
    [Comment("实训平台信息")]
    [Index(nameof(IsDefault))]
    [Index(nameof(IsActive))]
    [Index(nameof(SortOrder))]
    public class Platform : FullAuditableEntity
    {
        /// <summary>
        /// 平台名称
        /// </summary>
        [Display(Name = "平台名称")]
        [Comment("平台名称")]
        [Required]
        [StringLength(200)]
        public required string Name { get; set; }

        /// <summary>
        /// Logo图标路径
        /// </summary>
        [Display(Name = "Logo图标")]
        [Comment("Logo图标")]
        [StringLength(500)]
        public string? LogoPath { get; set; }

        /// <summary>
        /// 实训跳转地址类型
        /// </summary>
        [Display(Name = "跳转地址类型")]
        [Comment("跳转地址类型")]
        public UrlEnums UrlType { get; set; } = UrlEnums.Custom;

        /// <summary>
        /// 实训跳转链接（绝对域名）
        /// </summary>
        [Display(Name = "跳转链接")]
        [Comment("跳转链接")]
        [StringLength(1000)]
        public string? BaseUrl { get; set; }

        /// <summary>
        /// Token校验码
        /// </summary>
        [Display(Name = "Token校验码")]
        [Comment("Token校验码")]
        [StringLength(200)]
        public string? TokenSecret { get; set; }

        /// <summary>
        /// Token传值方式
        /// </summary>
        [Display(Name = "Token传值方式")]
        [Comment("Token传值方式")]
        public CookieTokenEnums TokenType { get; set; } = CookieTokenEnums.NewUrlToken;

        /// <summary>
        /// Cookie名称
        /// </summary>
        [Display(Name = "Cookie名称")]
        [Comment("Cookie名称")]
        [StringLength(100)]
        public string? CookieName { get; set; }

        /// <summary>
        /// Cookie域名
        /// </summary>
        [Display(Name = "Cookie域名")]
        [Comment("Cookie域名")]
        [StringLength(200)]
        public string? CookieDomain { get; set; }

        /// <summary>
        /// 是否默认平台（系统中有且仅有一个默认平台）
        /// </summary>
        [Display(Name = "是否默认")]
        [Comment("是否默认")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序序号
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否启用虚拟手机号
        /// </summary>
        [Display(Name = "启用虚拟手机号")]
        [Comment("启用虚拟手机号")]
        public bool EnableVirtualPhone { get; set; } = false;

        /// <summary>
        /// 平台描述
        /// </summary>
        [Display(Name = "平台描述")]
        [Comment("平台描述")]
        [StringLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 配置信息（JSON格式）
        /// </summary>
        [Display(Name = "配置信息")]
        public string? ConfigJson { get; set; }

        #region 导航属性

        /// <summary>
        /// 关联的平台地址列表
        /// </summary>
        public virtual ICollection<PlatformAddress> Addresses { get; set; } = new List<PlatformAddress>();

        #endregion
    }
}
