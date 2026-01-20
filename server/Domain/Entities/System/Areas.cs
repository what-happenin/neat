using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 全国省市区
    /// </summary>
    [Comment("全国省市区")]
    [Index(nameof(ParentId))]
    [Index(nameof(SortId))]
    public class Areas
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        [Display(Name = "父级ID")]
        [Comment("父级ID")]
        public int ParentId { get; set; } = 0;

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Comment("标题")]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 排序数字
        /// </summary>
        [Display(Name = "排序数字")]
        [Comment("排序数字")]
        public int SortId { get; set; } = 99;
    }
}
