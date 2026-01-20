using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章标签")]
    [Index(nameof(SortId))]
    [Index(nameof(Status))]
    public class ArticleLabels
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "标签标题")]
        [Comment("标签标题")]
        [StringLength(128)]
        public string? Title { get; set; }

        [Display(Name = "排序数字")]
        [Comment("排序数字")]
        public int SortId { get; set; } = 99;

        [Display(Name = "状态")]
        [Comment("状态(0正常1禁用)")]
        [Range(0, 9)]
        public byte Status { get; set; } = 0;

        [Display(Name = "创建人")]
        [Comment("创建人")]
        [StringLength(30)]
        public string? AddBy { get; set; }

        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 标签关联列表
        /// </summary>
        public ICollection<ArticleLabelRelations>? LabelRelations { get; set; }
    }
}
