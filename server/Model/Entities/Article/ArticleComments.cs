using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model.Entities.Learning;
using Model.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Model.Entities.Article
{
    [Comment("文章评论")]
    [Index(nameof(SiteId))]
    [Index(nameof(ChannelId))]
    [Index(nameof(ArticleId))]
    [Index(nameof(ParentId))]
    [Index(nameof(UserId))]
    [Index(nameof(Status))]
    [Index(nameof(IsDelete))]
    public class ArticleComments
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "所属站点")]
        [Comment("所属站点ID")]
        public int SiteId { get; set; }

        [Display(Name = "所属频道")]
        [Comment("所属频道ID")]
        public int ChannelId { get; set; }

        [Display(Name = "所属文章")]
        [Comment("所属文章ID")]
        public long ArticleId { get; set; }

        [Display(Name = "首层主键")]
        [Comment("首层主键ID")]
        public int RootId { get; set; }

        [Display(Name = "所属父类")]
        [Comment("所属父类ID")]
        public int ParentId { get; set; }

        [Display(Name = "评论用户")]
        [Comment("评论用户ID")]
        public int UserId { get; set; } = 0;

        [Display(Name = "用户名")]
        [Comment("用户名")]
        [StringLength(128)]
        public string? UserName { get; set; }

        [Display(Name = "用户IP")]
        [Comment("用户IP")]
        [StringLength(128)]
        public string? UserIp { get; set; }

        [Display(Name = "被评论人")]
        [Comment("被评论人ID")]
        public int AtUserId { get; set; } = 0;

        [Display(Name = "被评论人用户名")]
        [Comment("被评论人用户名")]
        [StringLength(128)]
        public string? AtUserName { get; set; }

        [Display(Name = "评论内容")]
        [Comment("评论内容")]
        [StringLength(512)]
        public string? Content { get; set; }

        [Display(Name = "点赞数量")]
        [Comment("点赞数量")]
        public int LikeCount { get; set; } = 0;

        [Display(Name = "状态")]
        [Comment("状态(0正常1隐藏)")]
        public byte Status { get; set; } = 0;

        [Display(Name = "是否已删除")]
        [Comment("是否已删除(0否1是)")]
        public byte IsDelete { get; set; } = 0;

        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;


        /// <summary>
        /// 评论点赞列表
        /// </summary>
        public ICollection<ArticleCommentLikes>? CommentLikes { get; set; }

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
