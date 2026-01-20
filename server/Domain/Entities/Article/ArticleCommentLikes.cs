using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("评论点赞")]
    [Index(nameof(CommentId))]
    [Index(nameof(UserId))]
    public class ArticleCommentLikes
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "所属评论")]
        [Comment("所属评论ID")]
        public int CommentId { get; set; }

        [Display(Name = "所属用户")]
        [Comment("所属用户ID")]
        public int UserId { get; set; }

        [Display(Name = "点赞时间")]
        [Comment("点赞时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 评论信息
        /// </summary>
        [ForeignKey("CommentId")]
        public ArticleComments? Comment { get; set; }
    }
}
