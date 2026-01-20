using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 角色数据权限配置
    /// </summary>
    [Comment("角色数据权限配置")]
    [Index(nameof(RoleId))]
    [Index(nameof(EntityName))]
    public class RolePermission
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        [Comment("自增ID")]
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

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
        /// All: 全部数据
        /// OwnSchool: 本校数据
        /// OwnData: 仅自己的数据
        /// Custom: 自定义条件
        /// None: 无权限
        /// </summary>
        [Display(Name = "数据范围")]
        [Comment("数据范围")]
        [Required]
        [StringLength(50)]
        public string DataScope { get; set; } = "None";

        /// <summary>
        /// 自定义条件(JSON格式)
        /// 例: {"SchoolId": "{CurrentUserSchoolId}", "Status": "1"}
        /// </summary>
        [Display(Name = "自定义条件")]
        [Comment("自定义条件")]
        public string? CustomCondition { get; set; }

        /// <summary>
        /// 操作权限(JSON数组)
        /// 例: ["Read", "Create", "Update", "Delete"]
        /// </summary>
        [Display(Name = "操作权限")]
        [Comment("操作权限")]
        public string? Operations { get; set; }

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
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        [Comment("创建时间")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        [Comment("更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 角色信息
        /// </summary>
        [ForeignKey("RoleId")]
        public ApplicationRole? Role { get; set; }
    }

    /// <summary>
    /// 数据范围枚举
    /// </summary>
    public static class DataScopeTypes
    {
        public const string All = "All";
        public const string OwnSchool = "OwnSchool";
        public const string OwnData = "OwnData";
        public const string Custom = "Custom";
        public const string None = "None";
    }

    /// <summary>
    /// 操作类型枚举
    /// </summary>
    public static class OperationTypes
    {
        public const string Read = "Read";
        public const string Create = "Create";
        public const string Update = "Update";
        public const string Delete = "Delete";
        public const string Export = "Export";
        public const string Import = "Import";
    }
}
