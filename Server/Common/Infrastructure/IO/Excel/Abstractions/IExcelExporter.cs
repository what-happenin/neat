using System.Collections.Generic;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Excel.Models;

namespace Common.Infrastructure.IO.Excel.Abstractions
{
    /// <summary>
    /// Excel 导出接口
    /// 设计原则：
    /// 1. 只负责生成 Excel 文件，不关心数据来源
    /// 2. 使用泛型支持任意类型导出
    /// 3. 通过列映射配置灵活控制导出列
    /// 未来扩展：如果要支持 CSV/PDF，再重构为 IDataExporter + 工厂模式
    /// </summary>
    public interface IExcelExporter
    {
        /// <summary>
        /// 导出数据到 Excel
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据列表</param>
        /// <param name="columnMapping">列映射（属性名 -> Excel 列标题）</param>
        /// <param name="fileName">文件名（不含扩展名）</param>
        /// <returns>导出结果（包含文件流、文件名、内容类型）</returns>
        /// <example>
        /// <code>
        /// var result = await exporter.ExportAsync(
        ///     questions,
        ///     new Dictionary&lt;string, string&gt;
        ///     {
        ///         { nameof(QuestionDto.Id), "题目ID" },
        ///         { nameof(QuestionDto.Content), "题目内容" }
        ///     },
        ///     "题目列表"
        /// );
        /// </code>
        /// </example>
        Task<ExportResult> ExportAsync<T>(
            IEnumerable<T> data,
            Dictionary<string, string> columnMapping,
            string fileName);
    }
}

