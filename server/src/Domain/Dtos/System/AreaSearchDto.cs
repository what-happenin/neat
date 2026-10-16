using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 省市区(搜索命中) - 名称/Code 模糊搜索返回，含上级名称链供前端定位展示
    /// </summary>
    public class AreaSearchDto
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 行政区划代码
        /// </summary>
        [Display(Name = "行政区划代码")]
        public string? Code { get; set; }

        /// <summary>
        /// 地区名称
        /// </summary>
        [Display(Name = "地区名称")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 层级 - 从1开始
        /// </summary>
        [Display(Name = "层级")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 上级地区名称链（从顶级到父级，如 ["浙江省","杭州市"]；不含自身）
        /// </summary>
        public List<string> ParentNames { get; set; } = [];
    }
}