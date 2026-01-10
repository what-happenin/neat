using System.ComponentModel.DataAnnotations;

namespace Model.Enums.System
{
    /// <summary>
    /// 组织类型枚举
    /// </summary>
    public enum OrgType
    {
        /// <summary>
        /// 学校 (包含校区/分校)
        /// </summary>
        [Display(Name = "学校")]
        School = 1,

        /// <summary>
        /// 班级 (最小教学单元)
        /// </summary>
        [Display(Name = "班级")]
        Class = 2
    }
}

