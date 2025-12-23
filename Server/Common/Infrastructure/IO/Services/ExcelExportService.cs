using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Abstractions;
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
        /// <summary>
        /// 导出数据到 Excel
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据列表</param>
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
            if (columnMapping == null || !columnMapping.Any())
            {
                throw new ArgumentNullException(nameof(options.ColumnMapping), "列映射不能为空");
            }

            var fileName = options.FileName;
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ArgumentNullException(nameof(options.FileName), "文件名不能为空");
            }

            // 转换数据格式：将对象属性映射为 Excel 列
            // 例如：QuestionDto.Id -> "题目ID"
            var exportData = data.Select(item =>
            {
                var dict = new Dictionary<string, object>();

                foreach (var (propName, displayName) in columnMapping)
                {
                    // 通过反射获取属性值
                    var prop = typeof(T).GetProperty(propName);
                    if (prop != null)
                    {
                        var value = prop.GetValue(item);

                        // 处理空值：显示为空字符串而不是 null
                        dict[displayName] = value ?? string.Empty;
                    }
                }

                return dict;
            }).ToList();

            // 使用 MiniExcel 生成 Excel 文件并自动调整列宽
            var stream = new MemoryStream();
            await stream.SaveAsAsync(exportData);

            // 调整列宽（根据内容自动计算）
            stream.Position = 0;
            var adjustedStream = await AutoFitColumnsAsync(stream, columnMapping);

            // 返回字节数组
            var bytes = adjustedStream.ToArray();
            return bytes;
        }

        /// <summary>
        /// 自动调整列宽（根据内容计算合适的宽度）
        /// 说明：
        /// 1. 根据列标题和数据内容计算最佳宽度
        /// 2. 中文字符按 2 个字节计算，英文按 1 个字节
        /// 3. 限制最大宽度，避免列过宽
        /// 4. 特殊字段（如题目内容）可以手动限制宽度
        /// </summary>
        /// <param name="stream">Excel 文件流</param>
        /// <param name="columnMapping">列映射</param>
        /// <returns>调整后的文件流</returns>
        private Task<MemoryStream> AutoFitColumnsAsync(
            MemoryStream originalStream,
            Dictionary<string, string> columnMapping)
        {
            try
            {
                // 关键：创建新的 MemoryStream，避免原始流被释放
                var newStream = new MemoryStream();
                originalStream.Position = 0;
                originalStream.CopyTo(newStream);
                newStream.Position = 0;

                // 打开 Excel 文件进行编辑
                using (var package = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Open(newStream, true))
                {
                    var workbookPart = package.WorkbookPart;
                    var worksheetPart = workbookPart?.WorksheetParts.FirstOrDefault();

                    if (worksheetPart == null)
                    {
                        newStream.Position = 0;
                        return Task.FromResult(newStream);
                    }

                    var worksheet = worksheetPart.Worksheet;
                    var sheetData = worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.SheetData>();

                    if (sheetData == null)
                    {
                        newStream.Position = 0;
                        return Task.FromResult(newStream);
                    }

                    // 计算每列的最大宽度
                    var columnWidths = new Dictionary<int, double>();
                    var rows = sheetData.Elements<DocumentFormat.OpenXml.Spreadsheet.Row>().ToList();

                    foreach (var row in rows)
                    {
                        var cells = row.Elements<DocumentFormat.OpenXml.Spreadsheet.Cell>().ToList();
                        for (int i = 0; i < cells.Count; i++)
                        {
                            var cell = cells[i];
                            var cellValue = GetCellValue(cell, workbookPart);
                            var width = CalculateColumnWidth(cellValue);

                            if (!columnWidths.ContainsKey(i))
                            {
                                columnWidths[i] = width;
                            }
                            else
                            {
                                columnWidths[i] = Math.Max(columnWidths[i], width);
                            }
                        }
                    }

                    // 应用列宽（限制最大宽度）
                    var columns = worksheet.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Columns>();
                    if (columns == null)
                    {
                        columns = new DocumentFormat.OpenXml.Spreadsheet.Columns();
                        worksheet.InsertBefore(columns, sheetData);
                    }

                    foreach (var (colIndex, width) in columnWidths)
                    {
                        // 限制列宽：最小 10，最大 80
                        var finalWidth = Math.Min(Math.Max(width, 10), 80);

                        // 特殊处理：题目内容、选项等字段限制为 50
                        var columnNames = columnMapping.Values.ToList();
                        if (colIndex < columnNames.Count)
                        {
                            var columnName = columnNames[colIndex];
                            if (columnName != null && (columnName.Contains("内容") || columnName.Contains("选项") || columnName.Contains("解析")))
                            {
                                finalWidth = Math.Min(finalWidth, 50);
                            }
                        }

                        var column = new DocumentFormat.OpenXml.Spreadsheet.Column
                        {
                            Min = (uint)(colIndex + 1),
                            Max = (uint)(colIndex + 1),
                            Width = finalWidth,
                            CustomWidth = true
                        };
                        columns.Append(column);
                    }

                    worksheetPart.Worksheet.Save();
                } // using 结束，package 关闭，但 newStream 仍然有效

                // 返回新的流
                newStream.Position = 0;
                return Task.FromResult(newStream);
            }
            catch
            {
                // 调整列宽失败，返回原始流的副本
                var fallbackStream = new MemoryStream();
                originalStream.Position = 0;
                originalStream.CopyTo(fallbackStream);
                fallbackStream.Position = 0;
                return Task.FromResult(fallbackStream);
            }
        }

        /// <summary>
        /// 获取单元格值
        /// </summary>
        private string GetCellValue(
            DocumentFormat.OpenXml.Spreadsheet.Cell cell,
            DocumentFormat.OpenXml.Packaging.WorkbookPart workbookPart)
        {
            if (cell.CellValue == null)
                return string.Empty;

            var value = cell.CellValue.Text;

            // 如果是共享字符串，从共享字符串表获取
            if (cell.DataType != null && cell.DataType.Value == DocumentFormat.OpenXml.Spreadsheet.CellValues.SharedString)
            {
                var stringTable = workbookPart.SharedStringTablePart?.SharedStringTable;
                if (stringTable != null)
                {
                    value = stringTable.ElementAt(int.Parse(value)).InnerText;
                }
            }

            return value ?? string.Empty;
        }

        /// <summary>
        /// 计算列宽（根据内容）
        /// 说明：中文字符按 2 个字节计算，英文按 1 个字节
        /// </summary>
        private double CalculateColumnWidth(string content)
        {
            if (string.IsNullOrEmpty(content))
                return 10;

            try
            {
                // 使用 GB2312 编码计算字节数（中文 2 字节，英文 1 字节）
                var bytes = Encoding.GetEncoding("GB2312").GetByteCount(content);
                // Excel 列宽单位转换：字节数 / 2 + 2（留余量）
                return (bytes / 2.0) + 2;
            }
            catch
            {
                // 编码失败，使用字符长度估算
                return content.Length * 1.5;
            }
        }
    }
}

