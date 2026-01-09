using Common.Attributes;
using System.ComponentModel;

namespace Common.Enums
{
    /// <summary>
    /// 启用状态枚举
    /// </summary>
    public enum ActiveStatus
    {
        /// <summary>
        /// 禁用
        /// </summary>
        [Description("禁用")]
        [EnumMeta(TagType = "danger")]
        Disabled = 0,

        /// <summary>
        /// 启用
        /// </summary>
        [Description("启用")]
        [EnumMeta(TagType = "success")]
        Enabled = 1
    }

    /// <summary>
    /// 显示状态枚举
    /// </summary>
    public enum VisibleStatus
    {
        /// <summary>
        /// 隐藏
        /// </summary>
        [Description("隐藏")]
        [EnumMeta(TagType = "info")]
        Hidden = 0,

        /// <summary>
        /// 显示
        /// </summary>
        [Description("显示")]
        [EnumMeta(TagType = "success")]
        Visible = 1
    }
}
