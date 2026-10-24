using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Notification
{
    /// <summary>
    /// 公告已读记录 DTO
    /// </summary>
    public class AnnouncementReadDto : BaseDto<long>
    {
        [Display(Name = "公告ID")]
        public long AnnouncementId { get; set; }

        [Display(Name = "用户ID")]
        public int UserId { get; set; }

        [Display(Name = "阅读时间")]
        public DateTime ReadTime { get; set; }
    }
}
