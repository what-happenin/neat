using System.ComponentModel;
using Core.Attributes;

namespace Domain.Enums.System
{
    /// <summary>
    /// 任务状态：
    /// - Pending：待处理（任务已创建但尚未开始执行）
    /// - Running：进行中（任务正在由后台处理器执行）
    /// - Succeeded：全部成功（所有 JobItem 成功或任务整体判定成功）
    /// - Failed：全部失败（无成功项或发生致命错误导致失败）
    /// - PartiallySucceeded：部分成功（存在成功与失败并存）
    /// - Canceled：已取消（由用户或系统取消，允许部分已处理的明细）
    /// </summary>
    public enum JobStatus
    {
        /// <summary>
        /// 待处理
        /// </summary>
        [Description("待处理")]
        [EnumMeta(TagType = "info")]
        Pending = 0,

        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        [EnumMeta(TagType = "primary")]
        Running = 1,

        /// <summary>
        /// 全部成功
        /// </summary>
        [Description("成功")]
        [EnumMeta(TagType = "success")]
        Succeeded = 2,

        /// <summary>
        /// 全部失败
        /// </summary>
        [Description("失败")]
        [EnumMeta(TagType = "danger")]
        Failed = 3,

        /// <summary>
        /// 部分成功
        /// </summary>
        [Description("部分成功")]
        [EnumMeta(TagType = "warning")]
        PartiallySucceeded = 4,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        [EnumMeta(TagType = "warning")]
        Canceled = 5
    }

    /// <summary>
    /// 任务明细状态：
    /// - Pending：待处理
    /// - Running：进行中
    /// - Succeeded：处理成功（满足最低合格标准）
    /// - Failed：处理失败（异常/不满足最低标准）
    /// - Skipped：跳过（业务策略跳过，如重复/无效）
    /// - Canceled：已取消（任务或明细被取消）
    /// </summary>
    public enum JobItemStatus
    {
        /// <summary>
        /// 待处理
        /// </summary>
        [Description("待处理")]
        [EnumMeta(TagType = "info")]
        Pending = 0,

        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        [EnumMeta(TagType = "primary")]
        Running = 1,

        /// <summary>
        /// 处理成功
        /// </summary>
        [Description("成功")]
        [EnumMeta(TagType = "success")]
        Succeeded = 2,

        /// <summary>
        /// 处理失败
        /// </summary>
        [Description("失败")]
        [EnumMeta(TagType = "danger")]
        Failed = 3,

        /// <summary>
        /// 跳过
        /// </summary>
        [Description("跳过")]
        [EnumMeta(TagType = "warning")]
        Skipped = 4,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        [EnumMeta(TagType = "warning")]
        Canceled = 5
    }
}
