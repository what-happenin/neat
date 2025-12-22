using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Excel.Models;

namespace Common.Infrastructure.IO.Excel.Abstractions
{
    /// <summary>
    /// Excel 导入接口
    /// 设计原则：
    /// 1. 收集所有错误，不要一行报错就停
    /// 2. 支持数据验证（基于 DataAnnotations）
    /// 3. 提供模板下载功能
    /// 4. 返回详细的导入结果（成功/失败/错误详情）
    /// </summary>
    public interface IExcelImporter
    {
        /// <summary>
        /// 从 Excel 导入数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="stream">Excel 文件流</param>
        /// <param name="columnMapping">列映射（Excel 列标题 -> 属性名）</param>
        /// <returns>导入结果（包含成功数据、失败数据、错误详情）</returns>
        /// <example>
        /// <code>
        /// var result = await importer.ImportAsync&lt;QuestionDto&gt;(
        ///     file.OpenReadStream(),
        ///     new Dictionary&lt;string, string&gt;
        ///     {
        ///         { "题目ID", nameof(QuestionDto.Id) },
        ///         { "题目内容", nameof(QuestionDto.Content) }
        ///     }
        /// );
        ///
        /// if (result.HasErrors)
        /// {
        ///     // 处理错误
        ///     foreach (var error in result.Errors)
        ///     {
        ///         Console.WriteLine(error.ToString());
        ///     }
        /// }
        /// </code>
        /// </example>
        Task<ImportResult<T>> ImportAsync<T>(
            Stream stream,
            Dictionary<string, string> columnMapping) where T : class, new();

        /// <summary>
        /// 生成导入模板（只有表头，无数据）
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="columnMapping">列映射（Excel 列标题 -> 属性名）</param>
        /// <returns>模板文件</returns>
        /// <example>
        /// <code>
        /// var template = await importer.GenerateTemplateAsync&lt;QuestionDto&gt;(
        ///     QuestionImportConfig.GetColumns()
        /// );
        /// </code>
        /// </example>
        Task<ExportResult> GenerateTemplateAsync<T>(
            Dictionary<string, string> columnMapping);
    }
}

