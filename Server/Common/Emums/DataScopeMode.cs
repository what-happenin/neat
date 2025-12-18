namespace Common.Emums
{
    /// <summary>
    /// 数据范围模式枚举
    /// </summary>
    /// <remarks>
    /// 定义不同级别的数据访问范围，用于未来扩展组织级数据权限控制
    /// </remarks>
    public enum DataScopeMode
    {
        /// <summary>
        /// 仅自己的数据（V1 默认模式）
        /// </summary>
        /// <remarks>
        /// 用户只能访问 CreateId = 当前用户ID 的数据
        /// </remarks>
        OnlySelf = 0,

        /// <summary>
        /// 本组织数据（预留）
        /// </summary>
        /// <remarks>
        /// 用户可访问所属组织内的所有数据
        /// 需要配合 OrgId 字段使用
        /// </remarks>
        Org = 1,

        /// <summary>
        /// 本组织及下级组织数据（预留）
        /// </summary>
        /// <remarks>
        /// 用户可访问所属组织及其所有子组织的数据
        /// 需要配合组织树结构使用
        /// </remarks>
        OrgAndSub = 2,

        /// <summary>
        /// 全部数据（超管专用）
        /// </summary>
        /// <remarks>
        /// 不应用任何数据范围过滤，通常仅用于超级管理员
        /// </remarks>
        All = 9
    }
}

