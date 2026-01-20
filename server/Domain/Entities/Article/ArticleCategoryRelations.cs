using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章类别关联")]
    [Index(nameof(ArticleId))]
    [Index(nameof(CategoryId))]
    public class ArticleCategoryRelations
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Display(Name = "所属文章")]
        [Comment("所属文章ID")]
        public long ArticleId { get; set; }

        [Display(Name = "所属分类")]
        [Comment("所属分类ID")]
        public int CategoryId { get; set; }


        /// <summary>
        /// 文章信息
        /// </summary>
        [ForeignKey("ArticleId")]
        public Articles? Article { get; set; }

        /// <summary>
        /// 类别信息
        /// </summary>
        [ForeignKey("CategoryId")]
        public ArticleCategorys? Category { get; set; }
    }
}
