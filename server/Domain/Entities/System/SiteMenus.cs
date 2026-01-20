using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;

namespace Domain.Entities.System
{
    /// <summary>
    /// 站点菜单
    /// </summary>
    [Table("SiteMenus")]
    [Comment("站点菜单")]
    public class SiteMenus : CategoryEntity<long>
    {
        /// <summary>
        /// 菜单副标题
        /// </summary>
        [Display(Name = "副标题")]
        [Comment("副标题")]
        [StringLength(512)]
        public string? SubTitle { get; set; }

        /// <summary>
        /// 图标地址
        /// </summary>
        [Display(Name = "图标地址")]
        [Comment("图标地址")]
        [StringLength(512)]
        public string? IconUrl { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        [Display(Name = "链接地址")]
        [Comment("链接地址")]
        [StringLength(512)]
        public string? LinkUrl { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        [Display(Name = "备注说明")]
        [Comment("备注说明")]
        [StringLength(512)]
        public string? Remark { get; set; }
    }
}
