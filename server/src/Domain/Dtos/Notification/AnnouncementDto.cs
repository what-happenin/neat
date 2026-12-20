using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;
using Domain.Enums.Notification;

namespace Domain.Dtos.Notification
{
    /// <summary>
    /// 系统公告（显示）DTO
    /// </summary>
    public class AnnouncementDto : BaseAuditableDto<long>
    {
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
        /// 发布范围
        /// </summary>
        [Display(Name = "发布范围")]
        public AnnouncementScope Scope { get; set; }

        /// <summary>
        /// 范围值
        /// </summary>
        [Display(Name = "范围值")]
        public string? ScopeValue { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Display(Name = "状态")]
        public AnnouncementStatus Status { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        [Display(Name = "发布时间")]
        public DateTime? PubTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [Display(Name = "过期时间")]
        public DateTime? ExpireTime { get; set; }
    }

    /// <summary>
    /// 公告跑马灯展示 DTO
    /// </summary>
    public class AnnouncementMarqueeDto
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 摘要
        /// </summary>
        public string Summary { get; set; } = string.Empty;

        /// <summary>
        /// 完整正文
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime? PubTime { get; set; }
    }

    /// <summary>
    /// 系统公告（新增/修改）DTO
    /// </summary>
    public class AnnouncementReqDto
    {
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
        /// 发布范围
        /// </summary>
        [Display(Name = "发布范围")]
        public AnnouncementScope Scope { get; set; }

        /// <summary>
        /// 范围值
        /// </summary>
        [Display(Name = "范围值")]
        [StringLength(500, ErrorMessage = "范围值长度不能超过500个字符")]
        public string? ScopeValue { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Display(Name = "状态")]
        public AnnouncementStatus Status { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        [Display(Name = "发布时间")]
        public DateTime? PubTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [Display(Name = "过期时间")]
        public DateTime? ExpireTime { get; set; }
    }

    /// <summary>
    /// 系统公告查询参数
    /// </summary>
    public class AnnouncementParameter : BaseParameter
    {
        /// <summary>
        /// 公告状态（避免与基类 BaseParameter.Status 同名，消除 Swagger 反射歧义）
        /// </summary>
        public AnnouncementStatus? AnnouncementStatus { get; set; }
        public AnnouncementScope? Scope { get; set; }
        public string? Title { get; set; }

        /// <summary>
        /// 限制条数
        /// </summary>
        public int Limit { get; set; } = 1000;
    }
}
