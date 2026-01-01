using System.IO;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Models;

namespace Common.Infrastructure.IO.Abstractions
{
    /// <summary>
    /// 数据导入接口
    /// </summary>
    public interface IDataImporter
    {
        /// <summary>
        /// 从文件流导入数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="stream">文件流</param>
        /// <param name="options">导入选项</param>
        /// <returns>导入结果</returns>
                /// <summary>
        /// 从文件流导入数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="stream">文件流</param>
        /// <param name="columnMapping">列映射 (文件头 -> 属性名)</param>
        /// <returns>导入结果</returns>
        Task<ImportResult<T>> ImportAsync<T>(Stream stream, Dictionary<string, string> columnMapping) where T : class, new();

        /// <summary>
        /// 生成导入模板
        /// </summary>
        /// <param name="columnMapping">列映射 (文件头 -> 属性名)</param>
        /// <returns>模板文件</returns>
        Task<ExportResult> GenerateTemplateAsync(Dictionary<string, string> columnMapping);

        /// <summary>
        /// 生成导入模板（带选项）
        /// </summary>
        /// <param name="options">模板选项</param>
        /// <returns>模板文件</returns>
        Task<ExportResult> GenerateTemplateAsync(TemplateOptions options);

        /// <summary>
        /// 动态导入数据（不依赖特定实体类型）
        /// </summary>
        /// <param name="stream">文件流</param>
        /// <returns>字典列表 (Key: 列名, Value: 单元格值)</returns>
        Task<List<Dictionary<string, object>>> ImportDynamicAsync(Stream stream);
    }
}
