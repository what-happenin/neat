using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Helpers;
using Common.Infrastructure.IO.Models;
using MiniExcelLibs;
using MiniExcelLibs.OpenXml;

namespace Common.Infrastructure.IO.Services
{
    /// <summary>
    /// Excel 导出服务（基于 MiniExcel）
    /// 技术选型：MiniExcel
    /// - 性能优秀：流式读写，内存占用低
    /// - API 简洁：代码量少，易维护
    /// - 完全免费：无商业授权风险
    /// </summary>
    public class ExcelExportService : IDataExporter
    {
        public string FileExtension => ".xlsx";
        public string MimeType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        /// <summary>
        /// 导出数据到 Excel
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据列表</param>
        /// <param name="options">导出选项</param>
        /// <returns>文件内容的 byte 数组</returns>
        public async Task<byte[]> ExportAsync<T>(
            IEnumerable<T> data,
            ExportOptions options)
        {
            // 参数验证
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            var columnMapping = options.ColumnMapping;
            
            // 如果是字典类型，允许不传递列映射 (直接使用字典的 Key)
            bool isDictionary = typeof(System.Collections.IDictionary).IsAssignableFrom(typeof(T));
            
            if (!isDictionary && (columnMapping == null || !columnMapping.Any()))
            {
                throw new ArgumentNullException(nameof(options.ColumnMapping), "列映射不能为空");
            }

            var fileName = options.FileName;
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentNullException(nameof(options.FileName), "文件名不能为空");
            }

            // 转换数据格式
            IEnumerable<Dictionary<string, object>> exportData;

            if (isDictionary)
            {
                // 如果已经是字典，直接转换
                // 注意：这里假设 T 是 Dictionary<string, object> 或兼容类型
                // 如果需要支持列映射重命名，可以在这里处理
                exportData = data.Cast<Dictionary<string, object>>();
            }
            else
            {
                // 对象属性映射为 Excel 列
                exportData = data.Select(item =>
                {
                    var dict = new Dictionary<string, object>();

                    foreach (var (propName, displayName) in columnMapping)
                    {
                        // 通过反射获取属性值
                        var prop = typeof(T).GetProperty(propName);
                        if (prop != null)
                        {
                            var value = prop.GetValue(item);
                            dict[displayName] = value ?? string.Empty;
                        }
                    }

                    return dict;
                });
            }

            // 使用 MiniExcel 生成 Excel 文件
            var stream = new MemoryStream();
            await stream.SaveAsAsync(exportData);

            // 调整列宽（使用公共辅助类）
            stream.Position = 0;
            
            // 如果没有列映射（动态字典），尝试从第一行获取列名用于列宽计算
            var columnNames = columnMapping?.Values?.ToList();
            if (columnNames == null && exportData.Any())
            {
                columnNames = exportData.First().Keys.ToList();
            }

            var columnMaxWidths = new Dictionary<int, int>();
            if (columnNames != null)
            {
                for (int i = 0; i < columnNames.Count; i++)
                {
                    var columnName = columnNames[i];
                    if (columnName?.Contains("内容") == true ||
                        columnName?.Contains("选项") == true ||
                        columnName?.Contains("解析") == true)
                    {
                        columnMaxWidths[i] = 50;
                    }
                }
            }

            var adjustedStream = ExcelColumnHelper.AutoFitColumns(stream, 10, 80, columnMaxWidths);
            
            return adjustedStream.ToArray();
        }
    }
}
