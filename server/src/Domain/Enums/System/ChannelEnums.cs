using System.ComponentModel;
using Core.Attributes;

namespace Domain.Enums.System
{
    /// <summary>
    /// 频道扩展字段的编辑器类型
    /// </summary>
    public enum ChannelEditorType : byte
    {
        /// <summary>
        /// 标准型编辑器（完整富文本工具条）
        /// </summary>
        [Description("标准型")]
        [EnumMeta(TagType = "info")]
        Standard = 0,

        /// <summary>
        /// 简洁型编辑器（精简工具条）
        /// </summary>
        [Description("简洁型")]
        [EnumMeta(TagType = "info")]
        Simple = 1
    }
}
