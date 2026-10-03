using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 省市区(显示)
    /// </summary>
    public class AreasDto : AreasEditDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 层级 - 从1开始
        /// </summary>
        [Display(Name = "层级")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 子地区列表
        /// </summary>
        public List<AreasDto> Children { get; set; } = [];
    }

    /// <summary>
    /// 省市区(编辑)
    /// </summary>
    public class AreasEditDto
    {
        /// <summary>
        /// 父级地区ID（0 表示顶级）
        /// </summary>
        [Display(Name = "父级地区")]
        public int ParentId { get; set; } = 0;

        /// <summary>
        /// 地区名称
        /// </summary>
        [Display(Name = "地区名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 排序值 - 数值越小越靠前
        /// </summary>
        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 99;
    }

    /// <summary>
    /// 省市区(导入)
    /// </summary>
    public class AreasImportDto
    {
        /// <summary>
        /// 地区名称
        /// </summary>
        [Display(Name = "地区名称")]
        [Required(ErrorMessage = "{0}不可为空")]
        [StringLength(100)]
        public string? Name { get; set; }

        /// <summary>
        /// 子地区列表
        /// </summary>
        public List<AreasImportDto> Children { get; set; } = [];
    }

    /// <summary>
    /// 省市区(导入)
    /// </summary>
    public class AreasImportEditDto
    {
        /// <summary>
        /// 地区数据
        /// </summary>
        [Display(Name = "地区数据")]
        [Required(ErrorMessage = "{0}不可为空")]
        public string? JsonData { get; set; }
    }
}
