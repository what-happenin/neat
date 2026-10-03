using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 站点列表 - 一个站点就是一个独立的前台门户配置单元
    /// </summary>
    [Comment("站点列表")]
    [Index(nameof(Name))]
    [Index(nameof(Status))]
    [Index(nameof(IsDefault))]
    public class Sites : AuditableEntity<int>
    {
        /// <summary>
        /// 站点英文名 - 站点 URL 路由标识
        /// </summary>
        [Display(Name = "站点英文名")]
        [Comment("站点英文名")]
        [Required]
        [StringLength(128)]
        public string? Name { get; set; }

        /// <summary>
        /// 模板目录名
        /// </summary>
        [Display(Name = "模板目录名")]
        [Comment("模板目录名")]
        [Required]
        [StringLength(128)]
        public string? DirPath { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Comment("标题")]
        [Required]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 网站LOGO
        /// </summary>
        [Display(Name = "网站LOGO")]
        [Comment("网站LOGO")]
        [StringLength(512)]
        public string? Logo { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        [Display(Name = "单位名称")]
        [Comment("单位名称")]
        [StringLength(128)]
        public string? Company { get; set; }

        /// <summary>
        /// 单位地址
        /// </summary>
        [Display(Name = "单位地址")]
        [Comment("单位地址")]
        [StringLength(512)]
        public string? Address { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        [Comment("联系电话")]
        [StringLength(20)]
        public string? Tel { get; set; }

        /// <summary>
        /// 传真号码
        /// </summary>
        [Display(Name = "传真号码")]
        [Comment("传真号码")]
        [StringLength(20)]
        public string? Fax { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>
        [Display(Name = "电子邮箱")]
        [Comment("电子邮箱")]
        [StringLength(30)]
        public string? Email { get; set; }

        /// <summary>
        /// 备案号
        /// </summary>
        [Display(Name = "备案号")]
        [Comment("备案号")]
        [StringLength(30)]
        public string? IcpRecord { get; set; }

        /// <summary>
        /// 版权信息
        /// </summary>
        [Display(Name = "版权信息")]
        [Comment("版权信息")]
        [StringLength(512)]
        public string? Copyright { get; set; }

        /// <summary>
        /// SEO标题
        /// </summary>
        [Display(Name = "SEO标题")]
        [Comment("SEO标题")]
        [StringLength(512)]
        public string? SeoTitle { get; set; }

        /// <summary>
        /// SEO关健字
        /// </summary>
        [Display(Name = "SEO关健字")]
        [Comment("SEO关健字")]
        [StringLength(512)]
        public string? SeoKeyword { get; set; }

        /// <summary>
        /// SEO描述
        /// </summary>
        [Display(Name = "SEO描述")]
        [Comment("SEO描述")]
        [StringLength(512)]
        public string? SeoDescription { get; set; }

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序值")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 是否默认站点
        /// </summary>
        [Display(Name = "默认站点")]
        [Comment("是否默认站点")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 启用状态
        /// </summary>
        [Display(Name = "状态")]
        [Comment("启用状态")]
        public EnableStatus Status { get; set; } = EnableStatus.Enabled;

        /// <summary>
        /// 域名列表
        /// </summary>
        public ICollection<SiteDomains> Domains { get; set; } = new List<SiteDomains>();
    }
}
