using System;
using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;
using Domain.Enums.Notification;

namespace Domain.Dtos.Notification
{
    /// <summary>
    /// 消息模板
    /// </summary>
    public class NotifyTemplateDto
    {
        public int Id { get; set; }

        /// <summary>
        /// 模板类型
        /// </summary>
        public NotifyTemplateType Type { get; set; }

        /// <summary>
        /// 调用标识
        /// </summary>
        public string CallIndex { get; set; } = string.Empty;

        /// <summary>
        /// 模板标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 模板内容
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 是否系统默认
        /// </summary>
        public int IsSystem { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; } = string.Empty;

        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 消息模板请求参数
    /// </summary>
    public class NotifyTemplateReqDto
    {
        /// <summary>
        /// 模板类型
        /// </summary>
        [Display(Name = "模板类型")]
        [Required(ErrorMessage = "{0}不可为空")]
        public NotifyTemplateType Type { get; set; }

        /// <summary>
        /// 调用标识
        /// </summary>
        [Display(Name = "调用标识")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(128, ErrorMessage = "{0}不可超出{1}字符")]
        public string CallIndex { get; set; } = string.Empty;

        /// <summary>
        /// 模板标题
        /// </summary>
        [Display(Name = "模板标题")]
        [Required(ErrorMessage = "{0}不可为空")]
        [MaxLength(256, ErrorMessage = "{0}不可超出{1}字符")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 模板内容
        /// </summary>
        [Display(Name = "模板内容")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 是否系统默认
        /// </summary>
        [Display(Name = "是否系统默认")]
        public int IsSystem { get; set; } = 0;

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        [MaxLength(512, ErrorMessage = "{0}不可超出{1}字符")]
        public string Remark { get; set; } = string.Empty;
    }

    /// <summary>
    /// 消息模板查询参数
    /// </summary>
    public class NotifyTemplateParameter : BaseParameter
    {
        public NotifyTemplateType? Type { get; set; }
        public string? Title { get; set; }
        public string? CallIndex { get; set; }
        public int? IsSystem { get; set; }
        
        /// <summary>
        /// 限制条数
        /// </summary>
        public int Limit { get; set; } = 1000;
    }
}
