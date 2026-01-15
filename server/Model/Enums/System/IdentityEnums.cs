using System.ComponentModel;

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
        Normal = 0,

        /// <summary>
        /// 待验证
        /// </summary>
        [Description("待验证")]
        PendingVerification = 1,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        PendingReview = 2,

        /// <summary>
        /// 已锁定或异常
        /// </summary>
        [Description("锁定")]
        Locked = 3
    }
}

