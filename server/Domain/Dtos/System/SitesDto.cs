using System.ComponentModel.DataAnnotations;
using Domain.Enums.System;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 站点(显示)
    /// </summary>
    public class SitesDto : SitesEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 站点(编辑)
    /// </summary>
    public class SitesEditDto
    {
        /// <summary>
        /// 站点名称
        /// </summary>
        [Display(Name = "站点名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string? Name { get; set; }

        /// <summary>
        /// 模板目录名
        /// </summary>
        [Display(Name = "模板目录名")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string? DirPath { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string? Title { get; set; }

        /// <summary>
        /// 网站LOGO
        /// </summary>
        [Display(Name = "网站LOGO")]
        [StringLength(512)]
        public string? Logo { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        [Display(Name = "单位名称")]
        [StringLength(128)]
        public string? Company { get; set; }

        /// <summary>
        /// 单位地址
        /// </summary>
        [Display(Name = "单位地址")]
        [StringLength(512)]
        public string? Address { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        [StringLength(30)]
        public string? Tel { get; set; }

        /// <summary>
        /// 传真号码
        /// </summary>
        [Display(Name = "传真号码")]
        [StringLength(20)]
        public string? Fax { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>
        [Display(Name = "电子邮箱")]
        [StringLength(30)]
        public string? Email { get; set; }

        /// <summary>
        /// 备案号
        /// </summary>
        [Display(Name = "备案号")]
        [StringLength(30)]
        public string? IcpRecord { get; set; }

        /// <summary>
        /// 版权信息
        /// </summary>
        [Display(Name = "版权信息")]
        [StringLength(1024)]
        public string? Copyright { get; set; }

        /// <summary>
        /// SEO标题
        /// </summary>
        [Display(Name = "SEO标题")]
        [StringLength(512)]
        public string? SeoTitle { get; set; }

        /// <summary>
        /// SEO关健字
        /// </summary>
        [Display(Name = "SEO关健字")]
        [StringLength(512)]
        public string? SeoKeyword { get; set; }

        /// <summary>
        /// SEO描述
        /// </summary>
        [Display(Name = "SEO描述")]
        [StringLength(512)]
        public string? SeoDescription { get; set; }

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 是否默认站点
        /// </summary>
        [Display(Name = "默认站点")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 启用状态
        /// </summary>
        [Display(Name = "状态")]
        public EnableStatus Status { get; set; } = EnableStatus.Enabled;

        /// <summary>
        /// 域名列表
        /// </summary>
        public ICollection<SiteDomainsDto>? Domains { get; set; }
    }
}
