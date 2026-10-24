using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 省市区(级联选项) - 业务表单省市县联动使用，value 用行政区划 code
    /// </summary>
    /// <remarks>
    /// id 供管理端内部映射，code 为对外业务标识（对齐业界 110000/110100 习惯）。
    /// </remarks>
    public class AreaOptionDto
    {
        /// <summary>
        /// 自增ID（内部映射用）
        /// </summary>
        [Display(Name = "自增ID")]
        public int Id { get; set; }

        /// <summary>
        /// 行政区划代码
        /// </summary>
        [Display(Name = "行政区划代码")]
        [StringLength(50)]
        public string? Code { get; set; }

        /// <summary>
        /// 地区名称
        /// </summary>
        [Display(Name = "地区名称")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 层级 - 从1开始（省/市/区/镇）
        /// </summary>
        [Display(Name = "层级")]
        public int Level { get; set; } = 1;

        /// <summary>
        /// 父级地区ID（0 表示顶级）
        /// </summary>
        [Display(Name = "父级地区")]
        public int ParentId { get; set; } = 0;

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;
    }
}