using System.ComponentModel.DataAnnotations;

namespace Domain.Enums.System
{
    /// <summary>
    /// 数据范围枚举 - 角色可访问的数据边界
    /// </summary>
    public enum DataScopeType
    {
        /// <summary>
        /// 无权限
        /// </summary>
        [Display(Name = "无权限")]
        None = 0,

        /// <summary>
        /// 仅本人数据
        /// </summary>
        [Display(Name = "仅本人数据")]
        OwnData = 10,

        /// <summary>
        /// 本组织数据
        /// </summary>
        [Display(Name = "本组织数据")]
        OwnOrg = 20,

        /// <summary>
        /// 全部数据
        /// </summary>
        [Display(Name = "全部数据")]
        All = 100,

        /// <summary>
        /// 自定义条件
        /// </summary>
        [Display(Name = "自定义条件")]
        Custom = 200
    }

    /// <summary>
    /// 操作权限枚举 - 可位或组合
    /// </summary>
    [Flags]
    public enum OperationType
    {
        /// <summary>
        /// 无操作权限
        /// </summary>
        [Display(Name = "无")]
        None = 0,

        /// <summary>
        /// 读取
        /// </summary>
        [Display(Name = "读取")]
        Read = 1 << 0,

        /// <summary>
        /// 新增
        /// </summary>
        [Display(Name = "新增")]
        Create = 1 << 1,

        /// <summary>
        /// 更新
        /// </summary>
        [Display(Name = "更新")]
        Update = 1 << 2,

        /// <summary>
        /// 删除
        /// </summary>
        [Display(Name = "删除")]
        Delete = 1 << 3,

        /// <summary>
        /// 导出
        /// </summary>
        [Display(Name = "导出")]
        Export = 1 << 4,

        /// <summary>
        /// 导入
        /// </summary>
        [Display(Name = "导入")]
        Import = 1 << 5
    }
}
