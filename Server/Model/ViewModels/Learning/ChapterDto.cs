using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Model.ViewModels;
using Model.Models.Learning.Enums;

namespace Model.ViewModels.Learning
{
    /// <summary>
    /// 章节（显示）DTO
    /// </summary>
    public class ChapterDto : ChapterReqDto
    {
        /// <summary>
        /// 章节ID
        /// </summary>
        [Display(Name = "章节ID")]
        public long Id { get; set; }

        /// <summary>
        /// 章节层级
        /// </summary>
        [Display(Name = "章节层级")]
        public int Level { get; set; }

        /// <summary>
        /// 章节路径
        /// </summary>
        [Display(Name = "章节路径")]
        public string Path { get; set; } = string.Empty;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Display(Name = "创建时间")]
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 子章节
        /// </summary>
        public List<ChapterDto> Children { get; set; } = new List<ChapterDto>();
    }

    /// <summary>
    /// 章节（编辑/新增）DTO
    /// 说明：继承通用分类请求，扩展章节特有字段
    /// </summary>
    public class ChapterReqDto : CategoryReqDto
    {
        /// <summary>
        /// 所属课程ID
        /// </summary>
        [Display(Name = "课程ID")]
        [Required(ErrorMessage = "请选择所属课程")]
        public long CourseId { get; set; }

        /// <summary>
        /// 是否为目录章节（纯结构性章节，不包含具体内容）
        /// </summary>
        [Display(Name = "是否为目录")]
        public bool IsDirectory { get; set; } = false;

        /// <summary>
        /// 是否必修
        /// </summary>
        [Display(Name = "是否必修")]
        public bool IsRequired { get; set; } = true;

        /// <summary>
        /// 是否启用（章节自身的业务启用）
        /// </summary>
        [Display(Name = "是否启用")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 预计学习时长(分钟)
        /// </summary>
        [Display(Name = "预计学习时长")]
        [Range(0, int.MaxValue)]
        public int EstimatedMinutes { get; set; } = 0;

        /// <summary>
        /// 难度级别
        /// </summary>
        [Display(Name = "难度级别")]
        public DifficultyLevel? DifficultyLevel { get; set; }
    }

    /// <summary>
    /// 章节查询参数
    /// </summary>
    public class ChapterParameter : BaseParameter
    {
        /// <summary>
        /// 所属课程ID（必选，限定章节范围）
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 父级章节ID（用于只取某个节点的直接子级）
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// 启用状态（来源于 CategoryEntity.Enable），null=全部
        /// </summary>
        public bool? Enable { get; set; }

        /// <summary>
        /// 业务启用状态（章节.IsActive），null=全部
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// 是否包含虚拟节点（"请选择"）
        /// </summary>
        public bool IncludeNone { get; set; } = false;

        /// <summary>
        /// 返回条数上限（用于 options）
        /// </summary>
        public int Limit { get; set; } = 500;
    }
}
