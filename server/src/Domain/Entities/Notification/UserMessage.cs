using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Domain.Enums.Notification;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Notification
{
    [Comment("站内信表")]
    [Index(nameof(UserId))]
    [Index(nameof(UserId), nameof(IsRead), nameof(CreatedTime), Name = "IX_UserMessage_UserId_IsRead_CreatedTime")]
    public class UserMessage : FullAuditableEntity<long>
    {
        [Display(Name = "接收人ID")]
        [Comment("接收人ID")]
        public int UserId { get; set; }

        [Display(Name = "发送人ID")]
        [Comment("发送人ID（0 表示系统自动通知）")]
        public int? SenderId { get; set; }

        [Display(Name = "触达渠道")]
        [Comment("实际触达渠道，逗号分隔（IN_APP,SSE,SMS）")]
        [MaxLength(100)]
        public string? SendChannels { get; set; }

        [Display(Name = "短信状态")]
        [Comment("短信发送状态")]
        public SmsSendStatus? SmsStatus { get; set; }

        [Display(Name = "短信重试次数")]
        [Comment("短信重试次数")]
        public int SmsRetryCount { get; set; }

        [Display(Name = "标题")]
        [Comment("标题")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "内容")]
        [Comment("内容")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "类型")]
        [Comment("类型")]
        public UserMessageType Type { get; set; }

        [Display(Name = "优先级")]
        [Comment("优先级")]
        public MessagePriority Priority { get; set; }

        [Display(Name = "是否已读")]
        [Comment("是否已读")]
        public bool IsRead { get; set; }

        [Display(Name = "阅读时间")]
        [Comment("阅读时间")]
        public DateTime? ReadTime { get; set; }

        [Display(Name = "业务类型")]
        [Comment("业务类型")]
        [MaxLength(50)]
        public string? BizType { get; set; }

        [Display(Name = "业务ID")]
        [Comment("业务ID")]
        [MaxLength(50)]
        public string? BizId { get; set; }
    }
}
