using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Domain.Enums.Notification;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Notification
{
    [Comment("系统公告表")]
    public class Announcement : FullAuditableEntity<long>
    {
        [Display(Name = "标题")]
        [Comment("标题")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "内容")]
        [Comment("内容")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "发布范围")]
        [Comment("发布范围")]
        public AnnouncementScope Scope { get; set; }

        [Display(Name = "范围值")]
        [Comment("范围值")]
        [MaxLength(500)]
        public string? ScopeValue { get; set; }

        [Display(Name = "状态")]
        [Comment("状态")]
        public AnnouncementStatus Status { get; set; }

        [Display(Name = "发布时间")]
        [Comment("发布时间")]
        public DateTime? PubTime { get; set; }

        [Display(Name = "过期时间")]
        [Comment("过期时间")]
        public DateTime? ExpireTime { get; set; }
    }
}
