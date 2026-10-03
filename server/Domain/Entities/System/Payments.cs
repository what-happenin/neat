using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 支付方式
    /// </summary>
    [Comment("支付方式")]
    [Index(nameof(Type))]
    [Index(nameof(Status))]
    [Index(nameof(SortOrder))]
    public class Payments : AuditableEntity<int>
    {
        /// <summary>
        /// 支付名称
        /// </summary>
        [Display(Name = "支付名称")]
        [Comment("支付名称")]
        [Required]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 显示图片
        /// </summary>
        [Display(Name = "显示图片")]
        [Comment("显示图片")]
        [StringLength(512)]
        public string? ImgUrl { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        [Display(Name = "备注说明")]
        [Comment("备注说明")]
        [StringLength(512)]
        public string? Remark { get; set; }

        /// <summary>
        /// 收款类型
        /// </summary>
        [Display(Name = "收款类型")]
        [Comment("收款类型")]
        public PaymentType Type { get; set; } = PaymentType.Offline;

        /// <summary>
        /// 支付接口页面
        /// </summary>
        [Display(Name = "支付接口页面")]
        [Comment("支付接口页面")]
        [StringLength(512)]
        public string? PayUrl { get; set; }

        /// <summary>
        /// 支付通知页面
        /// </summary>
        [Display(Name = "支付通知页面")]
        [Comment("支付通知页面")]
        [StringLength(512)]
        public string? NotifyUrl { get; set; }

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序值")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 启用状态
        /// </summary>
        [Display(Name = "状态")]
        [Comment("启用状态")]
        public EnableStatus Status { get; set; } = EnableStatus.Enabled;
    }
}
