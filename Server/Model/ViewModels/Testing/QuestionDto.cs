using System;
using System.ComponentModel.DataAnnotations;
using Model.Models.Testing.Enums;

namespace Model.ViewModels.Testing
{
    /// <summary>
    /// 题目（显示）DTO
    /// </summary>
    public class QuestionDto : QuestionReqDto
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 分类完整路径（显示用，如：一级/二级/三级）
        /// </summary>
        public string? CategoryFullPath { get; set; }
    }

    /// <summary>
    /// 题目（新增/编辑）DTO
    /// </summary>
    public class QuestionReqDto
    {
        /// <summary>
        /// 题目类型
        /// </summary>
        [Required]
        public QuestionType Type { get; set; }

        /// <summary>
        /// 题目标题（可空）
        /// </summary>
        [StringLength(1000)]
        public string? Title { get; set; }

        /// <summary>
        /// 题目内容/描述
        /// </summary>
        [Required]
        [StringLength(4000)]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 选项内容（JSON）
        /// </summary>
        public string? Options { get; set; }

        /// <summary>
        /// 正确答案
        /// </summary>
        [StringLength(500)]
        public string Answer { get; set; } = string.Empty;

        /// <summary>
        /// 答案解析
        /// </summary>
        public string? Explanation { get; set; }

        /// <summary>
        /// 难度
        /// </summary>
        public QuestionDifficulty? Difficulty { get; set; }

        /// <summary>
        /// 分值
        /// </summary>
        public decimal? Score { get; set; } = 0;

        /// <summary>
        /// 题库ID（必选）
        /// </summary>
        [Required(ErrorMessage = "请选择题库")]
        [Range(1, long.MaxValue, ErrorMessage = "请选择有效的题库")]
        public long? QuestionBankId { get; set; }

        /// <summary>
        /// 分类ID（必选）
        /// </summary>
        [Required(ErrorMessage = "请选择题目分类")]
        [Range(1, long.MaxValue, ErrorMessage = "请选择有效的题目分类")]
        public long? CategoryId { get; set; }

        /// <summary>
        /// 课程ID（可空，已废弃前端筛选）
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 是否显示
        /// </summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 排序
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 标签
        /// </summary>
        [StringLength(500)]
        public string? Tags { get; set; }

        /// <summary>
        /// 使用次数（一般由系统统计）
        /// </summary>
        public int UsageCount { get; set; } = 0;

        /// <summary>
        /// 正确率（一般由系统统计）
        /// </summary>
        public decimal CorrectRate { get; set; } = 0;
    }

    /// <summary>
    /// 题目查询参数（对象化）
    /// </summary>
    public class QuestionParameter : BaseParameter
    {
        /// <summary>
        /// 题库ID（可空）
        /// </summary>
        public long? QuestionBankId { get; set; }

        /// <summary>
        /// 分类ID（可空）
        /// </summary>
        public long? CategoryId { get; set; }

        /// <summary>
        /// 课程ID（可空，兼容历史数据，不再用于前端筛选）
        /// </summary>
        public long? CourseId { get; set; }

        /// <summary>
        /// 题目类型（可空）
        /// </summary>
        public QuestionType? Type { get; set; }

        /// <summary>
        /// 难度（可空）
        /// </summary>
        public QuestionDifficulty? Difficulty { get; set; }

        /// <summary>
        /// 是否启用（可空）
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// 是否显示（可空）
        /// </summary>
        public bool? IsVisible { get; set; }

        /// <summary>
        /// 轻量下拉接口的条数上限
        /// </summary>
        public int Limit { get; set; } = 20;
    }
}
