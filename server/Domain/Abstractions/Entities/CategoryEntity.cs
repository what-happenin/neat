using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Domain.Abstractions.Entities
{
    /// <summary>
    /// 通用分类实体基类
    /// </summary>
    /// <typeparam name="TKey">主键类型</typeparam>
    [Comment("分类实体基类")]
    public abstract class CategoryEntity<TKey> : FullAuditableEntity<TKey> where TKey : struct
    {
        /// <summary>
        /// 分类名称
        /// </summary>
        [Display(Name = "分类名称")]
        [Comment("分类名称")]
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分类编码 - 唯一标识
        /// </summary>
        [Display(Name = "分类编码")]
        [Comment("分类编码")]
        [StringLength(50)]
        public string? Code { get; set; }

        /// <summary>
        /// 分类描述
        /// </summary>
        [Display(Name = "分类描述")]
        [Comment("分类描述")]
        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 父分类ID - 支持多级分类
        /// </summary>
        [Display(Name = "父分类")]
        [Comment("父分类ID")]
        public TKey? ParentId { get; set; }

        /// <summary>
        /// 分类层级 - 从1开始
        /// </summary>
        [Display(Name = "分类层级")]
        [Comment("分类层级")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 分类路径 - 用于快速查询子分类，格式：/1/2/3/
        /// </summary>
        [Display(Name = "分类路径")]
        [Comment("分类路径")]
        [StringLength(500)]
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 分类图标
        /// </summary>
        [Display(Name = "分类图标")]
        [Comment("分类图标")]
        [StringLength(100)]
        public string? Icon { get; set; }

        /// <summary>
        /// 分类封面图片
        /// </summary>
        [Display(Name = "分类封面")]
        [Comment("分类封面图片")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用（已过时）")]
        [Obsolete("统一使用IsActive字段")]
        public bool Enable { get; set; } = true;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Comment("是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        [Comment("排序值")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 扩展属性 - JSON格式存储额外信息
        /// </summary>
        [Display(Name = "扩展属性")]
        [Comment("扩展属性")]
        [Column(TypeName = "text")]
        public string? ExtendedProperties { get; set; }
    }
}
