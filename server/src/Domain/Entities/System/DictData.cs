using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Entities;
using Microsoft.EntityFrameworkCore;

namespace Domain.Entities.System
{
    /// <summary>
    /// 字典数据（两级字典的下级：归属某字典类型的取值项，如 男/女/未知）
    /// </summary>
    /// <remarks>
    /// 归属类型用类型编码（TypeCode）逻辑关联 DictType，不建物理外键——便于字典类型软删与独立维护。
    /// 公共查询接口仅返回启用（IsActive=true）且其所属类型启用（DictType.IsActive=true）的数据。
    /// 表名与唯一索引在 DataAccess/Configurations/DictTableConfiguration.cs 配置。
    /// </remarks>
    [Comment("字典数据")]
    public class DictData : AuditableEntity<int>
    {
        /// <summary>
        /// 归属字典类型编码（逻辑关联 DictType.Code）
        /// </summary>
        [Display(Name = "字典类型")]
        [Comment("归属字典类型编码")]
        [Required]
        [MaxLength(50)]
        public string TypeCode { get; set; } = string.Empty;

        /// <summary>
        /// 数据标签（展示文本，如 男）
        /// </summary>
        [Display(Name = "数据标签")]
        [Comment("数据标签")]
        [Required]
        [MaxLength(100)]
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// 数据键值（业务存储值，如 0）
        /// </summary>
        [Display(Name = "数据键值")]
        [Comment("数据键值")]
        [Required]
        [MaxLength(100)]
        public string Value { get; set; } = string.Empty;

        /// <summary>
        /// 排序号（越小越靠前）
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序号")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否默认选中（下拉默认值；同一类型允许多个默认则按排序取第一个）
        /// </summary>
        [Display(Name = "是否默认")]
        [Comment("是否默认")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 状态（true 启用 / false 停用）
        /// </summary>
        [Display(Name = "状态")]
        [Comment("状态")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 样式属性（tag class，业务页 DictTag 渲染用）
        /// </summary>
        [Display(Name = "样式属性")]
        [Comment("样式属性")]
        [MaxLength(100)]
        public string? ListClass { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [Comment("描述")]
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}