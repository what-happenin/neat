using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Learning;

namespace Domain.Entities.System
{
    /// <summary>
    /// 系统通知模板
    /// </summary>
    [Comment("系统通知模板")]
    [Index(nameof(Type))]
    [Index(nameof(CallIndex))]
    [Index(nameof(IsSystem))]
    public class NotifyTemplates
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 模板类型1邮件2短信3微信
        /// </summary>
        [Display(Name = "模板类型")]
        [Comment("模板类型")]
        [Range(0, 9)]
        public byte Type { get; set; } = 0;

        /// <summary>
        /// 调用名称
        /// </summary>
        [Display(Name = "调用名称")]
        [Comment("调用名称")]
        [StringLength(128)]
        public string? CallIndex { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [Display(Name = "标题")]
        [Comment("标题")]
        [StringLength(512)]
        public string? Title { get; set; }

        /// <summary>
        /// 模板标识
        /// </summary>
        [Display(Name = "模板标识")]
        [Comment("模板标识")]
        [StringLength(128)]
        public string? TemplateId { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Display(Name = "内容")]
        [Comment("内容")]
        public string? Content { get; set; }

        /// <summary>
        /// 系统默认0否1是
        /// </summary>
        [Display(Name = "系统默认")]
        [Comment("系统默认")]
        public byte IsSystem { get; set; } = 0;

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        [Comment("更新时间")]
        public DateTime? UpdateTime { get; set; }
    }
}
