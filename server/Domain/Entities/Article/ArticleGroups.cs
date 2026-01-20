using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Domain.Entities.Member;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章会员组权限")]
    [Index(nameof(ArticleId))]
    [Index(nameof(GroupId))]
    public class ArticleGroups
    {
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Display(Name = "所属文章")]
        [Comment("所属文章ID")]
        public long ArticleId { get; set; }

        [Display(Name = "所属会员组")]
        [Comment("所属会员组ID")]
        public int GroupId { get; set; }


        /// <summary>
        /// 文章信息
        /// </summary>
        [ForeignKey("ArticleId")]
        public Articles? Article { get; set; }

        /// <summary>
        /// 会员组信息
        /// </summary>
        [ForeignKey("GroupId")]
        public MemberGroups? MemberGroup { get; set; }
    }
}
