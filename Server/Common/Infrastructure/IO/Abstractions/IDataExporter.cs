using System.Collections.Generic;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Models;

namespace Common.Infrastructure.IO.Abstractions
{
    /// <summary>
    /// 数据导出接口
    /// 设计原则：
    /// 1. 只负责生成文件，不关心数据来源
    /// 2. 使用泛型支持任意类型导出
    /// 3. 通过导出选项类控制导出行为
    /// </summary>
    public interface IDataExporter
    {
        /// <summary>
        /// 导出数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据列表</param>
        /// <param name="options">导出选项</param>
        /// <returns>文件内容的 byte 数组</returns>
        Task<byte[]> ExportAsync<T>(IEnumerable<T> data, ExportOptions options);

        /// <summary>
        /// 文件扩展名（如 .xlsx）
        /// </summary>
        string FileExtension { get; }

        /// <summary>
        /// MIME 类型（如 application/vnd.openxmlformats-officedocument.spreadsheetml.sheet）
        /// </summary>
        string MimeType { get; }
    }
}
