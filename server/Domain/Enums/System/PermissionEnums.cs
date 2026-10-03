using System.ComponentModel;
using Core.Attributes;

namespace Domain.Enums.System
{
    /// <summary>
    /// 数据范围枚举 - 角色可访问的数据边界
    /// </summary>
    public enum DataScopeType : byte
    {
        /// <summary>
        /// 无权限
        /// </summary>
        [Description("无权限")]
        [EnumMeta(TagType = "info")]
        None = 0,

        /// <summary>
        /// 仅本人数据
        /// </summary>
        [Description("仅本人数据")]
        [EnumMeta(TagType = "warning")]
        OwnData = 10,

        /// <summary>
        /// 本组织数据
        /// </summary>
        [Description("本组织数据")]
        [EnumMeta(TagType = "warning")]
        OwnOrg = 20,

        /// <summary>
        /// 全部数据
        /// </summary>
        [Description("全部数据")]
        [EnumMeta(TagType = "danger")]
        All = 100,

        /// <summary>
        /// 自定义条件
        /// </summary>
        [Description("自定义条件")]
        [EnumMeta(TagType = "info")]
        Custom = 200
    }

    /// <summary>
    /// 操作权限枚举 - 可位或组合
    /// </summary>
    [Flags]
    public enum OperationType : byte
    {
        /// <summary>
        /// 无操作权限
        /// </summary>
        [Description("无")]
        [EnumMeta(TagType = "info")]
        None = 0,

        /// <summary>
        /// 读取
        /// </summary>
        [Description("读取")]
        [EnumMeta(TagType = "info")]
        Read = 1 << 0,

        /// <summary>
        /// 新增
        /// </summary>
        [Description("新增")]
        [EnumMeta(TagType = "success")]
        Create = 1 << 1,

        /// <summary>
        /// 更新
        /// </summary>
        [Description("更新")]
        [EnumMeta(TagType = "warning")]
        Update = 1 << 2,

        /// <summary>
        /// 删除
        /// </summary>
        [Description("删除")]
        [EnumMeta(TagType = "danger")]
        Delete = 1 << 3,

        /// <summary>
        /// 导出
        /// </summary>
        [Description("导出")]
        [EnumMeta(TagType = "info")]
        Export = 1 << 4,

        /// <summary>
        /// 导入
        /// </summary>
        [Description("导入")]
        [EnumMeta(TagType = "info")]
        Import = 1 << 5
    }
}
