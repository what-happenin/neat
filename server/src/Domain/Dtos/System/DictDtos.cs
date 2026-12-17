using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 字典类型（显示）DTO
    /// </summary>
    public class DictTypeDto : DictTypeReqDto
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Display(Name = "主键ID")]
        public int Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Display(Name = "修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 字典类型（新增/修改）DTO
    /// </summary>
    public class DictTypeReqDto
    {
        /// <summary>
        /// 字典名称
        /// </summary>
        [Display(Name = "字典名称")]
        [Required(ErrorMessage = "字典名称不能为空")]
        [StringLength(100, ErrorMessage = "字典名称长度不能超过100个字符")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 字典类型编码（唯一）
        /// </summary>
        [Display(Name = "字典类型")]
        [Required(ErrorMessage = "字典类型不能为空")]
        [StringLength(50, ErrorMessage = "字典类型长度不能超过50个字符")]
        [RegularExpression(@"^[a-zA-Z][a-zA-Z0-9_]*$", ErrorMessage = "字典类型仅支持字母开头、字母数字下划线（如 sys_user_sex）")]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 状态（true 启用 / false 停用）
        /// </summary>
        [Display(Name = "状态")]
        [Required]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [StringLength(500, ErrorMessage = "描述长度不能超过500个字符")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// 字典类型查询参数（Keyword/OrderBy/Fields 继承 BaseParameter）
    /// </summary>
    public class DictTypeParameter : BaseParameter
    {
        /// <summary>
        /// 状态筛选（null=全部；true 启用 / false 停用）
        /// </summary>
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// 字典数据（显示）DTO
    /// </summary>
    public class DictDataDto : DictDataReqDto
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Display(Name = "主键ID")]
        public int Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Display(Name = "修改时间")]
        public DateTime? ModifiedTime { get; set; }
    }

    /// <summary>
    /// 字典数据（新增/修改）DTO
    /// </summary>
    public class DictDataReqDto
    {
        /// <summary>
        /// 归属字典类型编码
        /// </summary>
        [Display(Name = "字典类型")]
        [Required(ErrorMessage = "字典类型不能为空")]
        [StringLength(50, ErrorMessage = "字典类型长度不能超过50个字符")]
        public string TypeCode { get; set; } = string.Empty;

        /// <summary>
        /// 数据标签
        /// </summary>
        [Display(Name = "数据标签")]
        [Required(ErrorMessage = "数据标签不能为空")]
        [StringLength(100, ErrorMessage = "数据标签长度不能超过100个字符")]
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// 数据键值
        /// </summary>
        [Display(Name = "数据键值")]
        [Required(ErrorMessage = "数据键值不能为空")]
        [StringLength(100, ErrorMessage = "数据键值长度不能超过100个字符")]
        public string Value { get; set; } = string.Empty;

        /// <summary>
        /// 排序号
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 是否默认
        /// </summary>
        [Display(Name = "是否默认")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 状态（true 启用 / false 停用）
        /// </summary>
        [Display(Name = "状态")]
        [Required]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 样式属性（tag class，DictTag 渲染用）
        /// </summary>
        [Display(Name = "样式属性")]
        [StringLength(100, ErrorMessage = "样式属性长度不能超过100个字符")]
        public string? ListClass { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Display(Name = "描述")]
        [StringLength(500, ErrorMessage = "描述长度不能超过500个字符")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// 字典数据查询参数（Keyword 按标签模糊搜索，OrderBy/Fields 一并继承 BaseParameter）
    /// </summary>
    public class DictDataParameter : BaseParameter
    {
        /// <summary>
        /// 归属字典类型编码（必填，按类型取数据）
        /// </summary>
        public string? TypeCode { get; set; }

        /// <summary>
        /// 状态筛选（null=全部；true 启用 / false 停用）
        /// </summary>
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// 字典公共查询选项项（供业务下拉/标签，等价 enum 的 {label,value}）
    /// </summary>
    public class DictOptionDto
    {
        /// <summary>
        /// 数据标签
        /// </summary>
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// 数据键值
        /// </summary>
        public string Value { get; set; } = string.Empty;

        /// <summary>
        /// 是否默认（下拉默认选中）
        /// </summary>
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 样式属性（tag class）
        /// </summary>
        public string? ListClass { get; set; }
    }
}