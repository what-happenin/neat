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
        /// 接收人显示名（由服务端联表补充）
        /// </summary>
        [Display(Name = "接收人")]
        public string? ReceiverName { get; set; }

        /// <summary>
        /// 发送人ID
        /// </summary>
        [Display(Name = "发送人ID")]
        public int? SenderId { get; set; }

        /// <summary>
        /// 发送人显示名（系统通知 / 用户姓名，由服务端联表补充）
        /// </summary>
        [Display(Name = "发送人")]
        public string? SenderName { get; set; }

        /// <summary>
        /// 实际触达渠道（逗号分隔）
        /// </summary>
        [Display(Name = "触达渠道")]
        public string? SendChannels { get; set; }

        /// <summary>
        /// 短信发送状态
        /// </summary>
        [Display(Name = "短信状态")]
        public SmsSendStatus? SmsStatus { get; set; }

        /// <summary>
        /// 短信重试次数
        /// </summary>
        [Display(Name = "短信重试次数")]
        public int SmsRetryCount { get; set; }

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
        /// 接收人 ID 列表（支持多选发送；管理端按人群发送、公告联动批量插均由上层组装）
        /// </summary>
        [Display(Name = "接收人")]
        [Required(ErrorMessage = "接收人不可为空")]
        [MinLength(1, ErrorMessage = "接收人不可为空")]
        public List<int> UserIds { get; set; } = [];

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
        /// 发送人ID（管理列表筛选用）
        /// </summary>
        public int? SenderId { get; set; }

        /// <summary>
        /// 触达渠道（管理列表筛选用，精确匹配逗号分隔串，如 "IN_APP,SSE"）
        /// </summary>
        public string? SendChannels { get; set; }

        /// <summary>
        /// 业务类型（BizType，管理列表筛选用）
        /// </summary>
        public string? BizType { get; set; }

        /// <summary>
        /// 限制条数
        /// </summary>
        public int Limit { get; set; } = 1000;
    }
}
