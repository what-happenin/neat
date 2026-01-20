using System;
using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Manager
{
    /// <summary>
    /// 管理员查询参数
    /// </summary>
    public class ManagerParameter : BaseParameter
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// 归属组织ID
        /// </summary>
        public long? OrgId { get; set; }

        /// <summary>
        /// 创建时间起
        /// </summary>
        public DateTime? CreateTimeStart { get; set; }

        /// <summary>
        /// 创建时间止
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }

        /// <summary>
        /// 登录时间起
        /// </summary>
        public DateTime? LoginTimeStart { get; set; }

        /// <summary>
        /// 登录时间止
        /// </summary>
        public DateTime? LoginTimeEnd { get; set; }

        /// <summary>
        /// 是否锁定
        /// </summary>
        public bool? IsLocked { get; set; }

        /// <summary>
        /// 导出限制条数
        /// </summary>
        public int Limit { get; set; } = 50000;
    }
}
