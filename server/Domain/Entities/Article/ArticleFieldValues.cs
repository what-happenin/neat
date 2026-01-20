using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章扩展字段值")]
    [Index(nameof(ArticleId))]
    [Index(nameof(FieldId))]
    public class ArticleFieldValues
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "所属文章")]
        [Comment("所属文章ID")]
        public long ArticleId { get; set; }

        [Display(Name = "所属字段")]
        [Comment("所属字段ID")]
        public int FieldId { get; set; }

        [Display(Name = "字段名")]
        [Comment("字段名")]
        [StringLength(128)]
        public string? FieldName { get; set; }

        [Display(Name = "字段值")]
        [Comment("字段值")]
        public string? FieldValue { get; set; }


        /// <summary>
        /// 文章信息
        /// </summary>
        [ForeignKey("ArticleId")]
        public Articles? Article { get; set; }
    }
}
