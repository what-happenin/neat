using System.ComponentModel;
using Core.Attributes;

namespace Domain.Enums.System
{
    /// <summary>
    /// 收款类型枚举 - 决定订单走哪条收款通道
    /// </summary>
    public enum PaymentType : byte
    {
        /// <summary>
        /// 线下收款（转账/现金等人工确认）
        /// </summary>
        [Description("线下")]
        [EnumMeta(TagType = "info")]
        Offline = 0,

        /// <summary>
        /// 余额扣款
        /// </summary>
        [Description("余额")]
        [EnumMeta(TagType = "info")]
        Balance = 1,

        /// <summary>
        /// 微信支付
        /// </summary>
        [Description("微信")]
        [EnumMeta(TagType = "success")]
        WeChat = 2,

        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        [EnumMeta(TagType = "success")]
        Alipay = 3
    }
}
