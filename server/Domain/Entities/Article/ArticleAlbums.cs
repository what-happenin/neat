using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章相册")]
    [Index(nameof(ArticleId))]
    [Index(nameof(SortId))]
    public class ArticleAlbums
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Display(Name = "所属文章")]
        [Comment("所属文章ID")]
        public long ArticleId { get; set; }

        [Display(Name = "缩略图")]
        [Comment("缩略图")]
        [StringLength(512)]
        public string? ThumbPath { get; set; }

        [Display(Name = "原图")]
        [Comment("原图")]
        [StringLength(512)]
        public string? OriginalPath { get; set; }

        [Display(Name = "图片描述")]
        [Comment("图片描述")]
        [StringLength(512)]
        public string? Remark { get; set; }

        [Display(Name = "排序数字")]
        [Comment("排序数字")]
        public int SortId { get; set; } = 99;

        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 文章信息
        /// </summary>
        [ForeignKey("ArticleId")]
        public Articles? Article { get; set; }

    }
}
