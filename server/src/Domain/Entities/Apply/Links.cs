using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Apply
{
    /// <summary>
    /// 友情链接
    /// </summary>
    [Table("Links", Schema = "app")]
    [Comment("友情链接")]
    public class Links
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 站点ID
        /// </summary>
        [Display(Name = "站点ID")]
        [Comment("站点ID")]
        public int SiteId { get; set; }

        /// <summary>
        /// 网站标题
        /// </summary>
        [Display(Name = "网站标题")]
        [Comment("网站标题")]
        [StringLength(128)]
        public string? Title { get; set; } = string.Empty;

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        [Comment("联系电话")]
        [StringLength(30)]
        public string? TelPhone { get; set; } = string.Empty;

        /// <summary>
        /// 网址
        /// </summary>
        [Display(Name = "网址")]
        [Comment("网址")]
        [StringLength(512)]
        public string? SiteUrl { get; set; } = string.Empty;

        /// <summary>
        /// 网站LOGO
        /// </summary>
        [Display(Name = "网站LOGO")]
        [Comment("网站LOGO")]
        [StringLength(512)]
        public string? LogoUrl { get; set; }

        /// <summary>
        /// 排序数字
        /// </summary>
        [Display(Name = "排序数字")]
        [Comment("排序数字")]
        public int SortId { get; set; } = 99;

        /// <summary>
        /// 是否推荐(0不推荐1推荐)
        /// </summary>
        [Display(Name = "是否推荐")]
        [Comment("是否推荐(0不推荐1推荐)")]
        public byte IsRecom { get; set; } = 0;

        /// <summary>
        /// 状态(0未审核1正常)
        /// </summary>
        [Display(Name = "状态")]
        [Comment("状态(0未审核1正常)")]
        public byte Status { get; set; } = 0;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;
    }
}
