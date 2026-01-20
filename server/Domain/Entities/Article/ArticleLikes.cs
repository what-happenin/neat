using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章点赞")]
    [Index(nameof(ArticleId))]
    [Index(nameof(UserId))]
    public class ArticleLikes
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "所属文章")]
        [Comment("所属文章ID")]
        public long ArticleId { get; set; }

        [Display(Name = "所属用户")]
        [Comment("所属用户ID")]
        public int? UserId { get; set; }

        [Display(Name = "点赞时间")]
        [Comment("点赞时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 文章信息
        /// </summary>
        [ForeignKey("ArticleId")]
        public Articles? Article { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}
