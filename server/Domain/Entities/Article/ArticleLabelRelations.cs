using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章标签关联")]
    [Index(nameof(ArticleId))]
    [Index(nameof(LabelId))]
    public class ArticleLabelRelations
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "所属文章")]
        [Comment("所属文章ID")]
        public long ArticleId { get; set; }

        [Display(Name = "所属标签")]
        [Comment("所属标签ID")]
        public int LabelId { get; set; }

        /// <summary>
        /// 文章信息
        /// </summary>
        [ForeignKey("ArticleId")]
        public Articles? Article { get; set; }

        /// <summary>
        /// 标签信息
        /// </summary>
        [ForeignKey("LabelId")]
        public ArticleLabels? Label { get; set; }
    }
}
