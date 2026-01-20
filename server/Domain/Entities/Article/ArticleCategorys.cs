using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章类别")]
    [Index(nameof(SiteId))]
    [Index(nameof(ChannelId))]
    [Index(nameof(ParentId))]
    [Index(nameof(CallIndex))]
    [Index(nameof(SortId))]
    [Index(nameof(Status))]
    public class ArticleCategorys
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "所属站点")]
        [Comment("所属站点ID")]
        public int SiteId { get; set; }

        [Display(Name = "所属频道")]
        [Comment("所属频道ID")]
        public int ChannelId { get; set; }

        [Display(Name = "所属父类")]
        [Comment("所属父类ID")]
        public int ParentId { get; set; } = 0;

        [Display(Name = "调用标识")]
        [Comment("调用标识")]
        [StringLength(128)]
        public string? CallIndex { get; set; }

        [Display(Name = "标题")]
        [Comment("标题")]
        [StringLength(128)]
        public string? Title { get; set; }

        [Display(Name = "图片地址")]
        [Comment("图片地址")]
        [StringLength(512)]
        public string? ImgUrl { get; set; }

        [Display(Name = "外部链接")]
        [Comment("外部链接")]
        [StringLength(512)]
        public string? LinkUrl { get; set; }

        [Display(Name = "内容介绍")]
        [Comment("内容介绍")]
        [StringLength(1024)]
        public string? Content { get; set; }

        [Display(Name = "排序数字")]
        [Comment("排序数字")]
        public int SortId { get; set; } = 99;

        [Display(Name = "SEO标题")]
        [Comment("SEO标题")]
        [StringLength(256)]
        public string? SeoTitle { get; set; }

        [Display(Name = "SEO关健字")]
        [Comment("SEO关健字")]
        [StringLength(512)]
        public string? SeoKeyword { get; set; }

        [Display(Name = "SEO描述")]
        [Comment("SEO描述")]
        [StringLength(512)]
        public string? SeoDescription { get; set; }

        [Display(Name = "状态")]
        [Comment("状态(0正常1禁用)")]
        [Range(0, 9)]
        public byte Status { get; set; } = 0;

        [Display(Name = "创建人")]
        [Comment("创建人")]
        [StringLength(128)]
        public string? AddBy { get; set; }

        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 类别关联列表
        /// </summary>
        public ICollection<ArticleCategoryRelations>? CategoryRelations { get; set; }
    }
}
