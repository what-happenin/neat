using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enums
{
    /// <summary>
    /// 用户角色类型枚举
    /// </summary>
    [Obsolete("已经废弃，使用标准名称来判断。不硬编码角色类型。和前端耦合")]
    public enum RoleType
    {
        /// <summary>
        /// 普通用户
        /// </summary>
        Member = 0,
        /// <summary>
        /// 系统管理员
        /// </summary>
        Admin = 1,
        /// <summary>
        /// 超级管理员
        /// </summary>
        SuperAdmin = 2
    }
}
