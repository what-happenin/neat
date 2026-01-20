using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Apply
{
    /// <summary>
    /// 留言反馈
    /// </summary>
    [Table("Feedback", Schema = "app")]
    [Index(nameof(SiteId))]
    [Comment("留言反馈")]
    public class Feedbacks
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 所属站点
        /// </summary>
        [Display(Name = "所属站点")]
        [Comment("所属站点ID")]
        public int SiteId { get; set; }

        /// <summary>
        /// 留言内容
        /// </summary>
        [Display(Name = "留言内容")]
        [Comment("留言内容")]   
        public string? Content { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        [Comment("创建人")]
        [StringLength(30)]
        public string? AddBy { get; set; }

        /// <summary>
        /// 留言时间
        /// </summary>
        [Display(Name = "留言时间")]
        [Comment("留言时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 回复内容
        /// </summary>
        [Display(Name = "回复内容")]
        [Comment("回复内容")]
        public string? ReplyContent { get; set; }

        /// <summary>
        /// 回复人
        /// </summary>
        [Display(Name = "回复人")]
        [Comment("回复人")]
        [StringLength(30)]
        public string? ReplyBy { get; set; }

        /// <summary>
        /// 回复时间
        /// </summary>
        [Display(Name = "回复时间")]
        [Comment("回复时间")]
        public DateTime? ReplyTime { get; set; }

        /// <summary>
        /// 状态(0未审核1正常)
        /// </summary>
        [Display(Name = "状态")]
        [Comment("状态(0未审核1正常)")]
        public byte Status { get; set; } = 0;
    }
}
