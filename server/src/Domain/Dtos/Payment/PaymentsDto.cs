using System.ComponentModel.DataAnnotations;
using Domain.Enums.System;

namespace Domain.Dtos.Payment
{
    /// <summary>
    /// 支付方式(显示)
    /// </summary>
    public class PaymentsDto : PaymentsEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Display(Name = "创建人")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }
    }

    /// <summary>
    /// 支付方式(编辑)
    /// </summary>
    public class PaymentsEditDto
    {
        /// <summary>
        /// 支付名称
        /// </summary>
        [Display(Name = "支付名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        [StringLength(128)]
        public string? Title { get; set; }

        /// <summary>
        /// 显示图片
        /// </summary>
        [Display(Name = "显示图片")]
        [StringLength(512)]
        public string? ImgUrl { get; set; }

        /// <summary>
        /// 备注说明
        /// </summary>
        [Display(Name = "备注说明")]
        [StringLength(512)]
        public string? Remark { get; set; }

        /// <summary>
        /// 收款类型
        /// </summary>
        [Display(Name = "收款类型")]
        [Required(ErrorMessage = "{0}不可为空")]
        public PaymentType Type { get; set; } = PaymentType.Offline;

        /// <summary>
        /// 支付接口页面
        /// </summary>
        [Display(Name = "支付接口页面")]
        [StringLength(512)]
        public string? PayUrl { get; set; }

        /// <summary>
        /// 支付通知页面
        /// </summary>
        [Display(Name = "支付通知页面")]
        [StringLength(512)]
        public string? NotifyUrl { get; set; }

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 99;

        /// <summary>
        /// 启用状态
        /// </summary>
        [Display(Name = "状态")]
        [Required(ErrorMessage = "{0}不可为空")]
        public EnableStatus Status { get; set; } = EnableStatus.Enabled;
    }
}
