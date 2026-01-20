using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Apply
{
    /// <summary>
    /// 广告位
    /// </summary>
    [Table("Advert", Schema = "app")]
    [Index(nameof(SiteId))]
    [Comment("广告位")]
    public class Adverts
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
        /// 调用标识
        /// </summary>
        [Display(Name = "调用标识")]
        [Comment("调用标识")]
        [StringLength(128)]
        public string? CallIndex { get; set; }

        /// <summary>
        /// 广告位名称
        /// </summary>
        [Display(Name = "广告位名称")]
        [Comment("广告位名称")]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 排序数字
        /// </summary>
        [Display(Name = "排序数字")]
        [Comment("排序数字")]
        public int SortId { get; set; } = 99;

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        [Comment("创建人")]
        [StringLength(30)]
        public string? AddBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 广告内容列表
        /// </summary>
        public ICollection<AdvertBanners> Banners { get; set; } = new List<AdvertBanners>();
    }
}
