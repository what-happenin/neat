using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Domain.Abstractions.Entities;
using Domain.Enums.System;

namespace Domain.Entities.Identity
{
    /// <summary>
    /// 组织架构表
    /// </summary>
    [Table("Org")]
    [Comment("组织架构表")]
    [Index(nameof(Type))]
    [Index(nameof(Code))]
    public class OrgUnit : CategoryEntity<long>
    {
        // 注意：继承自 CategoryEntity<long>，已包含以下核心字段：
        // Id (long): 主键
        // Name (string): 组织名称
        // Code (string): 组织编码 (唯一标识)
        // ParentId (long?): 父节点ID
        // Path (string): 路径 (如: /1/5/12/) - 替代 Ancestors，标准化树形查询
        // Level (int): 层级
        // SortOrder (int): 排序
        // IsActive (bool): 状态
        // Description (string): 描述
        // Icon, Cover: 图标/封面 (可选用于校徽/班徽)

        /// <summary>
        /// 组织类型
        /// </summary>
        [Comment("组织类型")]
        public OrgType Type { get; set; }

        /// <summary>
        /// 负责人 (冗余字段，便于显示)
        /// 复杂场景可关联 SysUserOrg 表
        /// </summary>
        [StringLength(50)]
        [Comment("负责人姓名")]
        public string? Leader { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(20)]
        [Comment("联系电话")]
        public string? Phone { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        [StringLength(200)]
        [Comment("详细地址")]
        public string? Address { get; set; }
    }
}

