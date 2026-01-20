using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Enums.Testing;
using Domain.Entities.Learning;
using Domain.Abstractions.Dtos;

namespace Domain.Dtos.Testing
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

    /// <summary>
    /// 题目导出配置
    /// 说明：
    /// 1. 集中管理导出列配置，便于维护
    /// 2. 支持多语言扩展（预留）
    /// 3. 可根据不同场景定制不同的列配置
    /// </summary>
    public static class QuestionExportConfig
    {
        /// <summary>
        /// 获取导出列映射
        /// </summary>
        /// <param name="language">语言代码（zh-CN, en-US），默认中文</param>
        /// <returns>列映射字典（属性名 -> 列标题）</returns>
        public static Dictionary<string, string> GetColumns(string language = "zh-CN")
        {
            // 当前只实现中文，预留多语言扩展
            // 未来可以根据 language 参数返回不同语言的列标题
            return new Dictionary<string, string>
            {
                { nameof(QuestionDto.Id), "题目ID" },
                { nameof(QuestionDto.Type), "题型" },
                { nameof(QuestionDto.Title), "题目标题" },
                { nameof(QuestionDto.Content), "题目内容" },
                { nameof(QuestionDto.Options), "选项内容" },
                { nameof(QuestionDto.Answer), "正确答案" },
                { nameof(QuestionDto.Explanation), "答案解析" },
                { nameof(QuestionDto.Difficulty), "难度" },
                { nameof(QuestionDto.Score), "分值" },
                { nameof(QuestionDto.QuestionBankId), "题库ID" },
                { nameof(QuestionDto.CategoryId), "分类ID" },
                { nameof(QuestionDto.CategoryFullPath), "分类路径" },
                { nameof(QuestionDto.IsVisible), "是否显示" },
                { nameof(QuestionDto.IsActive), "是否启用" },
                { nameof(QuestionDto.SortOrder), "排序" },
                { nameof(QuestionDto.Tags), "标签" },
                { nameof(QuestionDto.UsageCount), "使用次数" },
                { nameof(QuestionDto.CorrectRate), "正确率" },
                { nameof(QuestionDto.CreatedTime), "创建时间" }
            };
        }

        /// <summary>
        /// 获取简化版导出列（常用字段）
        /// </summary>
        /// <returns>简化列映射</returns>
        public static Dictionary<string, string> GetSimpleColumns()
        {
            return new Dictionary<string, string>
            {
                { nameof(QuestionDto.Id), "题目ID" },
                { nameof(QuestionDto.Type), "题型" },
                { nameof(QuestionDto.Content), "题目内容" },
                { nameof(QuestionDto.Answer), "正确答案" },
                { nameof(QuestionDto.Difficulty), "难度" },
                { nameof(QuestionDto.Score), "分值" },
                { nameof(QuestionDto.CreatedTime), "创建时间" }
            };
        }

        /// <summary>
        /// 获取 PDF 布局配置（占位）
        /// </summary>
        public static object? GetPdfLayout()
        {
            // TODO: 定义 PDF 布局
            return null;
        }

        /// <summary>
        /// 获取 Word 模板配置（占位）
        /// </summary>
        public static object? GetWordTemplate()
        {
            // TODO: 定义 Word 模板路径或配置
            return null;
        }

        /// <summary>
        /// 获取 CSV 选项配置（占位）
        /// </summary>
        public static object? GetCsvOptions()
        {
            // TODO: 定义 CSV 分隔符、编码等
            return null;
        }
    }

    /// <summary>
    /// 题目导入配置
    /// 说明：
    /// 1. 定义导入时的列映射（Excel 列标题 -> 属性名）
    /// 2. 注意：导入和导出的映射是反向的
    ///    - 导出：属性名 -> Excel 列标题
    ///    - 导入：Excel 列标题 -> 属性名
    /// </summary>
    public static class QuestionImportConfig
    {
        /// <summary>
        /// 获取导入列映射
        /// </summary>
        /// <returns>列映射字典（Excel 列标题 -> 属性名）</returns>
        public static Dictionary<string, string> GetColumns()
        {
            return new Dictionary<string, string>
            {
                { "题型", nameof(QuestionReqDto.Type) },
                { "题目标题", nameof(QuestionReqDto.Title) },
                { "题目内容", nameof(QuestionReqDto.Content) },
                { "选项内容", nameof(QuestionReqDto.Options) },
                { "正确答案", nameof(QuestionReqDto.Answer) },
                { "答案解析", nameof(QuestionReqDto.Explanation) },
                { "难度", nameof(QuestionReqDto.Difficulty) },
                { "分值", nameof(QuestionReqDto.Score) },
                { "题库ID", nameof(QuestionReqDto.QuestionBankId) },
                { "分类ID", nameof(QuestionReqDto.CategoryId) },
                { "是否显示", nameof(QuestionReqDto.IsVisible) },
                { "是否启用", nameof(QuestionReqDto.IsActive) },
                { "排序", nameof(QuestionReqDto.SortOrder) },
                { "标签", nameof(QuestionReqDto.Tags) }
            };
        }

        /// <summary>
        /// 获取简化版导入列（必填字段）
        /// </summary>
        /// <returns>简化列映射</returns>
        public static Dictionary<string, string> GetSimpleColumns()
        {
            return new Dictionary<string, string>
            {
                { "题型", nameof(QuestionReqDto.Type) },
                { "题目内容", nameof(QuestionReqDto.Content) },
                { "正确答案", nameof(QuestionReqDto.Answer) },
                { "题库ID", nameof(QuestionReqDto.QuestionBankId) },
                { "分类ID", nameof(QuestionReqDto.CategoryId) }
            };
        }

        /// <summary>
        /// 获取字段说明（用于生成导入模板）
        /// </summary>
        /// <param name="propertyName">属性名</param>
        /// <returns>字段说明文本</returns>
        public static string GetFieldDescription(string propertyName)
        {
            var descriptions = new Dictionary<string, string>
            {
                { nameof(QuestionReqDto.Type), "必填，如：单选题/多选题/判断题/填空题/问答题" },
                { nameof(QuestionReqDto.Content), "必填，题目内容，最多4000字" },
                { nameof(QuestionReqDto.QuestionBankId), "必填，题库ID（数字）" },
                { nameof(QuestionReqDto.CategoryId), "必填，分类ID（数字）" },
                { nameof(QuestionReqDto.Title), "可选，题目标题，最多1000字" },
                { nameof(QuestionReqDto.Options), "可选，选项内容（JSON格式）" },
                { nameof(QuestionReqDto.Answer), "可选，正确答案" },
                { nameof(QuestionReqDto.Explanation), "可选，答案解析" },
                { nameof(QuestionReqDto.Difficulty), "可选，如：简单/中等/困难" },
                { nameof(QuestionReqDto.Score), "可选，分值（数字），如：10" },
                { nameof(QuestionReqDto.IsVisible), "可选，是否显示（true/false），默认true" },
                { nameof(QuestionReqDto.IsActive), "可选，是否启用（true/false），默认true" },
                { nameof(QuestionReqDto.SortOrder), "可选，排序（整数），默认0" },
                { nameof(QuestionReqDto.Tags), "可选，标签，多个用逗号分隔" }
            };

            return descriptions.TryGetValue(propertyName, out var description) ? description : "可选";
        }

        /// <summary>
        /// 获取关联数据导入说明
        /// </summary>
        /// <returns>导入说明文本</returns>
        public static string GetRelationImportGuide()
        {
            return @"
关联数据导入说明：
1. 题库ID和分类ID：请先在系统中创建好题库和分类，然后填写对应的ID数字
2. 如何获取ID：在题库管理和分类管理页面，可以查看每条记录的ID
3. 推荐做法：先导出现有数据作为参考，查看ID格式
4. 未来优化：可以支持填写名称自动匹配ID（需要额外开发）
";
        }
    }
    
}
