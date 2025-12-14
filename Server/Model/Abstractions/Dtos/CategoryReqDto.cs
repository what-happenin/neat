using System.ComponentModel.DataAnnotations;

namespace Model.ViewModels
{
    /// <summary>
    /// 通用分类请求DTO基类
    /// </summary>
    public abstract class CategoryReqDto
    {
        /// <summary>
        /// 父分类ID
        /// </summary>
        [Display(Name = "父分类")]
        public long? ParentId { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        [Display(Name = "分类名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        [StringLength(100, ErrorMessage = "{0}不可超出{1}字符")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 分类编码
        /// </summary>
        [Display(Name = "分类编码")]
        [StringLength(50, ErrorMessage = "{0}不可超出{1}字符")]
        public string? Code { get; set; }

        /// <summary>
        /// 分类描述
        /// </summary>
        [Display(Name = "分类描述")]
        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 分类图标
        /// </summary>
        [Display(Name = "分类图标")]
        [StringLength(100)]
        public string? Icon { get; set; }

        /// <summary>
        /// 分类封面
        /// </summary>
        [Display(Name = "分类封面")]
        [StringLength(512)]
        public string? Cover { get; set; }

        /// <summary>
        /// 排序值
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Obsolete("统一使用IsActive字段")]
        public bool Enable { get; set; } = true;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 扩展属性
        /// </summary>
        [Display(Name = "扩展属性")]
        public string? ExtendedProperties { get; set; }
    }
}

