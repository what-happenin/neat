using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;
using Domain.Enums.Notification;

namespace Domain.Dtos.Notification
{
    /// <summary>
    /// 站内信（显示）DTO
    /// </summary>
    public class UserMessageDto : BaseAuditableDto<long>
    {
        /// <summary>
        /// 接收人ID
        /// </summary>
        [Display(Name = "接收人ID")]
        public int UserId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 内容
        /// </summary>
        [Display(Name = "内容")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 类型
        /// </summary>
        [Display(Name = "类型")]
        public UserMessageType Type { get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        [Display(Name = "优先级")]
        public MessagePriority Priority { get; set; }

        /// <summary>
        /// 是否已读
        /// </summary>
        [Display(Name = "是否已读")]
        public bool IsRead { get; set; }

        /// <summary>
        /// 阅读时间
        /// </summary>
        [Display(Name = "阅读时间")]
        public DateTime? ReadTime { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        [Display(Name = "业务类型")]
        public string? BizType { get; set; }

        /// <summary>
        /// 业务ID
        /// </summary>
        [Display(Name = "业务ID")]
        public string? BizId { get; set; }
    }

    /// <summary>
    /// 站内信（新增/修改）DTO
    /// </summary>
    public class UserMessageReqDto
    {
        /// <summary>
        /// 接收人ID
        /// </summary>
        [Display(Name = "接收人ID")]
        [Required(ErrorMessage = "接收人不可为空")]
        public int UserId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Required(ErrorMessage = "标题不可为空")]
        [StringLength(200, ErrorMessage = "标题长度不能超过200个字符")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 内容
        /// </summary>
        [Display(Name = "内容")]
        [Required(ErrorMessage = "内容不可为空")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 类型
        /// </summary>
        [Display(Name = "类型")]
        public UserMessageType Type { get; set; } = UserMessageType.Notification;

        /// <summary>
        /// 优先级
        /// </summary>
        [Display(Name = "优先级")]
        public MessagePriority Priority { get; set; } = MessagePriority.Normal;

        /// <summary>
        /// 业务类型
        /// </summary>
        [Display(Name = "业务类型")]
        [StringLength(50, ErrorMessage = "业务类型长度不能超过50个字符")]
        public string? BizType { get; set; }

        /// <summary>
        /// 业务ID
        /// </summary>
        [Display(Name = "业务ID")]
        [StringLength(50, ErrorMessage = "业务ID长度不能超过50个字符")]
        public string? BizId { get; set; }
    }

    /// <summary>
    /// 站内信查询参数
    /// </summary>
    public class UserMessageParameter : BaseParameter
    {
        public int? UserId { get; set; }
        public UserMessageType? Type { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 限制条数
        /// </summary>
        public int Limit { get; set; } = 1000;
    }
}
