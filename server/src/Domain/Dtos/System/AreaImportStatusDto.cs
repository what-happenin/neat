using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.System
{
    /// <summary>
    /// 省市区导入作业状态（文件上传导入的进度与结果摘要，供前端轮询）
    /// </summary>
    public class AreaImportStatusDto
    {
        /// <summary>
        /// 作业状态：running 导入中 / done 已完成 / failed 失败
        /// </summary>
        [Display(Name = "作业状态")]
        public string Status { get; set; } = "running";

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
        /// 提示信息（失败时含错误原因）
        /// </summary>
        [Display(Name = "提示信息")]
        public string? Message { get; set; }
    }
}