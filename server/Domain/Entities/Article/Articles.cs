using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.Learning;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章主表")]
    [Index(nameof(SiteId))]
    [Index(nameof(ChannelId))]
    [Index(nameof(CallIndex))]
    [Index(nameof(SortId))]
    [Index(nameof(Status))]
    [Index(nameof(IsComment))]
    [Index(nameof(Click))]
    public class Articles
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Display(Name = "所属站点")]
        [Comment("所属站点ID")]
        public int SiteId { get; set; }

        [Display(Name = "所属频道")]
        [Comment("所属频道ID")]
        [ForeignKey("SiteChannel")]
        public int ChannelId { get; set; }

        [Display(Name = "调用标识")]
        [Comment("调用标识")]
        [StringLength(128)]
        public string? CallIndex { get; set; }

        [Display(Name = "标题")]
        [Comment("标题")]
        [Required]
        [StringLength(512)]
        public string? Title { get; set; }

        [Display(Name = "来源")]
        [Comment("来源")]
        [StringLength(128)]
        public string? Source { get; set; }

        [Display(Name = "作者")]
        [Comment("作者")]
        [StringLength(128)]
        public string? Author { get; set; }

        [Display(Name = "外部链接")]
        [Comment("外部链接")]
        [StringLength(512)]
        public string? LinkUrl { get; set; }

        [Display(Name = "图片地址")]
        [Comment("图片地址")]
        [StringLength(512)]
        public string? ImgUrl { get; set; }

        [Display(Name = "视频地址")]
        [Comment("视频地址")]
        [StringLength(512)]
        public string? VideoUrl { get; set; }

        [Display(Name = "SEO标题")]
        [Comment("SEO标题")]
        [StringLength(255)]
        public string? SeoTitle { get; set; }

        [Display(Name = "SEO关健字")]
        [Comment("SEO关健字")]
        [StringLength(512)]
        public string? SeoKeyword { get; set; }

        [Display(Name = "SEO描述")]
        [Comment("SEO描述")]
        [StringLength(512)]
        public string? SeoDescription { get; set; }

        [Display(Name = "内容摘要")]
        [Comment("内容摘要")]
        [StringLength(255)]
        public string? Zhaiyao { get; set; }

        [Display(Name = "内容")]
        [Comment("内容")]
        [Column(TypeName = "text")]
        public string? Content { get; set; }

        [Display(Name = "排序数字")]
        [Comment("排序数字")]
        public int SortId { get; set; } = 99;

        [Display(Name = "浏览总数")]
        [Comment("浏览总数")]
        public int Click { get; set; } = 0;

        [Display(Name = "状态")]
        [Comment("状态(0正常1待审2已删)")]
        [Range(0, 9)]
        public byte Status { get; set; } = 0;

        [Display(Name = "是否评论")]
        [Comment("是否评论(0禁止1允许)")]
        [Range(0, 9)]
        public byte IsComment { get; set; } = 0;

        [Display(Name = "评论总数")]
        [Comment("评论总数")]
        public int CommentCount { get; set; } = 0;

        [Display(Name = "点赞总数")]
        [Comment("点赞总数")]
        public int LikeCount { get; set; } = 0;

        [Display(Name = "创建人")]
        [Comment("创建人")]
        [StringLength(30)]
        public string? AddBy { get; set; }

        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;

        [Display(Name = "更新人")]
        [Comment("更新人")]
        [StringLength(30)]
        public string? UpdateBy { get; set; }

        [Display(Name = "更新时间")]
        [Comment("更新时间")]
        public DateTime? UpdateTime { get; set; }



        /// <summary>
        /// 扩展字段列表
        /// </summary>
        public ICollection<ArticleFieldValues> ArticleFields { get; set; } = new List<ArticleFieldValues>();

        /// <summary>
        /// 会员组权权限列表
        /// </summary>
        public ICollection<ArticleGroups> ArticleGroups { get; set; } = new List<ArticleGroups>();

        /// <summary>
        /// 类别关联列表
        /// </summary>
        public ICollection<ArticleCategoryRelations> CategoryRelations { get; set; } = new List<ArticleCategoryRelations>();

        /// <summary>
        /// 标签关联列表
        /// </summary>
        public ICollection<ArticleLabelRelations> LabelRelations { get; set; } = new List<ArticleLabelRelations>();

        /// <summary>
        /// 相册列表
        /// </summary>
        public ICollection<ArticleAlbums> ArticleAlbums { get; set; } = new List<ArticleAlbums>();

        /// <summary>
        /// 附件列表
        /// </summary>
        public ICollection<ArticleAttachs> ArticleAttachs { get; set; } = new List<ArticleAttachs>();

        /// <summary>
        /// 评论列表
        /// </summary>
        public ICollection<ArticleComments> ArticleComments { get; set; } = new List<ArticleComments>();

        /// <summary>
        /// 频道信息
        /// </summary>
        public SiteChannels? SiteChannel { get; set; }
    }
}
