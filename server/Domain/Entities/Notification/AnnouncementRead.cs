using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Notification
{
    [Comment("公告已读记录表")]
    [Index(nameof(AnnouncementId), nameof(UserId), IsUnique = true)]
    public class AnnouncementRead : Entity<long>
    {
        [Display(Name = "公告ID")]
        [Comment("公告ID")]
        public long AnnouncementId { get; set; }

        [Display(Name = "用户ID")]
        [Comment("用户ID")]
        public int UserId { get; set; }

        [Display(Name = "阅读时间")]
        [Comment("阅读时间")]
        public DateTime ReadTime { get; set; }
    }
}
