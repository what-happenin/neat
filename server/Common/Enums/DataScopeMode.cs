using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Common.Enums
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
        /// 1. 全部数据 (超管专用)
        /// </summary>
        [Display(Name = "全部数据")]
        All = 1,

        /// <summary>
        /// 2. 本部门及以下数据
        /// </summary>
        [Display(Name = "本部门及以下数据")]
        OrgAndChild = 2,

        /// <summary>
        /// 3. 本部门数据
        /// </summary>
        [Display(Name = "本部门数据")]
        OrgOnly = 3,

        /// <summary>
        /// 4. 仅本人数据
        /// </summary>
        [Display(Name = "仅本人数据")]
        Self = 4,

        /// <summary>
        /// 5. 自定义数据
        /// </summary>
        [Display(Name = "自定义数据")]
        Custom = 5
    }
}

