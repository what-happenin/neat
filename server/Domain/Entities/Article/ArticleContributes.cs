using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.Learning;
using Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Article
{
    [Comment("文章投稿")]
    [Index(nameof(SiteId))]
    [Index(nameof(ChannelId))]
    [Index(nameof(UserId))]
    [Index(nameof(Status))]
    public class ArticleContributes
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

        [Display(Name = "投稿用户")]
        [Comment("投稿用户ID")]
        public int UserId { get; set; }

        [Display(Name = "用户名")]
        [Comment("用户名")]
        [StringLength(128)]
        public string? UserName { get; set; }

        [Display(Name = "文章标题")]
        [Comment("文章标题")]
        [StringLength(512)]
        public string? Title { get; set; }

        [Display(Name = "文章来源")]
        [Comment("文章来源")]
        [StringLength(128)]
        public string? Source { get; set; }

        [Display(Name = "文章作者")]
        [Comment("文章作者")]
        [StringLength(128)]
        public string? Author { get; set; }

        [Display(Name = "图片地址")]
        [Comment("图片地址")]
        [StringLength(512)]
        public string? ImgUrl { get; set; }

        [Display(Name = "扩展字段集合")]
        [Comment("扩展字段集合")]
        public string? FieldMeta { get; set; }

        [Display(Name = "相册扩展字段值")]
        [Comment("相册扩展字段值")]
        public string? AlbumMeta { get; set; }

        [Display(Name = "附件扩展字段值")]
        [Comment("附件扩展字段值")]
        public string? AttachMeta { get; set; }

        [Display(Name = "内容摘要")]
        [Comment("内容摘要")]
        [StringLength(255)]
        public string? Zhaiyao { get; set; }

        [Display(Name = "文章内容")]
        [Comment("文章内容")]
        [Column(TypeName = "text")]
        public string? Content { get; set; }

        [Display(Name = "状态")]
        [Comment("状态(0待审1通过2返回)")]
        public byte Status { get; set; } = 0;

        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime AddTime { get; set; } = DateTime.Now;

        [Display(Name = "更新人")]
        [Comment("更新人")]
        [StringLength(128)]
        public string? UpdateBy { get; set; }

        [Display(Name = "更新时间")]
        [Comment("更新时间")]
        public DateTime? UpdateTime { get; set; }


        /// <summary>
        /// 频道信息
        /// </summary>
        [ForeignKey("ChannelId")]
        public SiteChannels? Channel { get; set; }
    }
}
