using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 字典类型（两级字典的上级：如 用户性别 / sys_user_sex）
    /// </summary>
    /// <remarks>
    /// 与字典数据（DictData）构成两级字典；字典/配置类表统一用 int 主键（见《实体与数据建模规范》）。
    /// 与 C# 枚举反射机制并存：用于运营自助维护的取值集合（性别/通知类型等），业务强类型语义仍用枚举。
    /// 表名与唯一索引在 DataAccess/Configurations/DictTableConfiguration.cs 配置。
    /// </remarks>
    [Comment("字典类型")]
    public class DictType : AuditableEntity<int>
    {
        /// <summary>
        /// 字典名称（展示用，如 用户性别）
        /// </summary>
        [Display(Name = "字典名称")]
        [Comment("字典名称")]
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 字典类型编码（唯一，业务引用键，如 sys_user_sex）
        /// </summary>
        [Display(Name = "字典类型")]
        [Comment("字典类型编码")]
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 状态（true 启用 / false 停用；停用后公共查询接口不再返回其数据）
        /// </summary>
        [Display(Name = "状态")]
        [Comment("状态")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序号（越小越靠前）
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [Comment("描述")]
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}