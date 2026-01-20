using System.ComponentModel.DataAnnotations;

namespace Domain.Enums.System
{
    /// <summary>
    /// 组织类型枚举
    /// </summary>
    public enum OrgType
    {
        /// <summary>
        /// 公司/集团
        /// </summary>
        [Display(Name = "公司")]
        Company = 10,

        /// <summary>
        /// 学校 (包含校区/分校)
        /// </summary>
        [Display(Name = "学校")]
        School = 100,

        /// <summary>
        /// 部门
        /// </summary>
        [Display(Name = "部门")]
        Department = 200,

        /// <summary>
        /// 班级 (最小教学单元)
        /// </summary>
        [Display(Name = "班级")]
        Class = 300
    }
}

