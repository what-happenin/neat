using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 省市区批量导入结果统计（新增/更新条数）
    /// </summary>
    public class AreaImportResultDto
    {
        /// <summary>
        /// 新增条数
        /// </summary>
        [Display(Name = "新增条数")]
        public int Inserted { get; set; }

        /// <summary>
        /// 更新条数
        /// </summary>
        [Display(Name = "更新条数")]
        public int Updated { get; set; }

        /// <summary>
        /// 本次处理总条数
        /// </summary>
        [Display(Name = "处理总条数")]
        public int Total => Inserted + Updated;
    }
}