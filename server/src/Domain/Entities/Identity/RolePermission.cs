using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Abstractions.Entities;
using Domain.Enums.System;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.Identity
{
    /// <summary>
    /// 角色数据权限配置
    /// </summary>
    /// <remarks>
    /// 【预留】数据权限 v2：当前无任何 Service/Controller/中间件读写方，不要依赖它做数据过滤。
    /// 现有行级过滤依据 <c>ApplicationUser.DataScope</c>，与此实体无关。实现需立项（字段级/自定义条件数据权限）。
    /// </remarks>
    [Comment("角色数据权限配置")]
    [Index(nameof(RoleId))]
    [Index(nameof(EntityName))]
    public class RolePermission : AuditableEntity<int>
    {
        /// <summary>
        /// 角色ID
        /// </summary>
        [Display(Name = "角色ID")]
        [Comment("角色ID")]
        public int RoleId { get; set; }

        /// <summary>
        /// 实体名称(表名或业务对象名)
        /// </summary>
        [Display(Name = "实体名称")]
        [Comment("实体名称")]
        [Required]
        [StringLength(100)]
        public string EntityName { get; set; } = string.Empty;

        /// <summary>
        /// 数据范围规则
        /// </summary>
        [Display(Name = "数据范围")]
        [Comment("数据范围")]
        public DataScopeType DataScope { get; set; } = DataScopeType.None;

        /// <summary>
        /// 自定义条件(JSON格式)
        /// 例: {"SchoolId": "{CurrentUserSchoolId}", "Status": "1"}
        /// </summary>
        [Display(Name = "自定义条件")]
        [Comment("自定义条件")]
        public string? CustomCondition { get; set; }

        /// <summary>
        /// 操作权限(可位或组合)
        /// </summary>
        [Display(Name = "操作权限")]
        [Comment("操作权限")]
        public OperationType Operations { get; set; } = OperationType.None;

        /// <summary>
        /// 字段权限(JSON数组)
        /// 例: ["Name", "Phone", "Email"] 或 {"exclude": ["Password", "Salary"]}
        /// </summary>
        [Display(Name = "字段权限")]
        [Comment("字段权限")]
        public string? FieldPermissions { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// 角色信息
        /// </summary>
        [ForeignKey("RoleId")]
        public ApplicationRole? Role { get; set; }
    }
}
