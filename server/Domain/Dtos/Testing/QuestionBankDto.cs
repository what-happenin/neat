using System;
using System.ComponentModel.DataAnnotations;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
{
    /// <summary>
    /// 题库（显示）DTO
    /// 说明：面向管理端/客户端返回的题库信息。
    /// </summary>
    public class QuestionBankDto : QuestionBankReqDto
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Display(Name = "题库ID")]
        public long Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 题目总数（统计字段，仅显示）
        /// </summary>
        [Display(Name = "题目总数")]
        public int QuestionCount { get; set; }
    }

    /// <summary>
    /// 题库（新增/修改）DTO
    /// 说明：用于新增、修改与Patch操作；不包含只读字段。
    /// </summary>
    public class QuestionBankReqDto
    {
        [Display(Name = "题库名称")]
        [Required]
        [StringLength(200, ErrorMessage = "名称长度不能超过200个字符")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "题库描述")]
        [StringLength(1000, ErrorMessage = "描述长度不能超过1000个字符")]
        public string? Description { get; set; }

        [Display(Name = "所属课程")]
        public long? CourseId { get; set; }

        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "排序")]
        public int SortOrder { get; set; } = 0;

        [Display(Name = "封面图片")]
        [StringLength(512, ErrorMessage = "封面图片长度不能超过512个字符")]
        public string? Cover { get; set; }

        [Display(Name = "题库标签")]
        [StringLength(500, ErrorMessage = "标签长度不能超过500个字符")]
        public string? Tags { get; set; }
    }

    /// <summary>
    /// 题库查询参数
    /// 说明：对象化查询参数，支持与分页参数组合使用。
    /// </summary>
    public class QuestionBankParameter : BaseParameter
    {
        /// <summary>
        /// 课程ID（筛选）
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 是否启用（筛选）
        /// </summary>
        public bool? IsActive { get; set; }

        public int Limit { get; set; } = 1000;


    }
}
