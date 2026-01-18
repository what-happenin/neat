using System.ComponentModel;
using Common.Attributes;

namespace Model.Enums.System
{
    /// <summary>
    /// 用户账户状态枚举
    /// </summary>
    public enum UserAccountStatus : byte
    {
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        [EnumMeta(TagType = "success")]
        Normal = 0,

        /// <summary>
        /// 待验证
        /// </summary>
        [Description("待验证")]
        [EnumMeta(TagType = "warning")]
        PendingVerification = 1,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        [EnumMeta(TagType = "warning")]
        PendingReview = 2,

        /// <summary>
        /// 已锁定或异常或者禁用或黑名单
        /// </summary>
        [Description("禁用")]
        [EnumMeta(TagType = "danger")]
        Disable = 3
    }
}

