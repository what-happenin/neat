using System.ComponentModel;
using Core.Attributes;

namespace Domain.Enums.System
{
    /// <summary>
    /// 通用启用状态枚举 - 用于各类需启停的配置型实体
    /// </summary>
    public enum EnableStatus : byte
    {
        /// <summary>
        /// 启用 / 正常
        /// </summary>
        [Description("启用")]
        [EnumMeta(TagType = "success")]
        Enabled = 0,

        /// <summary>
        /// 关闭 / 禁用
        /// </summary>
        [Description("关闭")]
        [EnumMeta(TagType = "danger")]
        Disabled = 1
    }
}
