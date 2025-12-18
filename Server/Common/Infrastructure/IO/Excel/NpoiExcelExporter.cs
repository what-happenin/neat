using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace Common.Infrastructure.IO.Excel
{
    /// <summary>
    /// 基于 NPOI 的 Excel 导出实现（XLSX）。
    /// 约定标准列：
    /// type, stem, optionA, optionB, optionC, optionD, answer, analysis,
    /// difficulty, knowledgePoints, score, source, updatedAt, issues
    /// - 对 Key 忽略大小写；缺失值输出为空。
    /// - 借鉴 Utility.NpoiHelper：列宽按 CP936 字节宽度估算；日期样式；头/内容样式。
    /// </summary>
    public class NpoiExcelExporter : IExcelExporter
    {
        public Task<Stream> ExportAsync(IEnumerable<IDictionary<string, object?>> data, string sheetName = "Sheet1", string[]? columns = null)
        {
            // 归集数据（避免多次枚举）
            var rows = data as IList<IDictionary<string, object?>> ?? data.ToList();
            var cols = columns ?? (rows.FirstOrDefault()?.Keys?.ToArray() ?? Array.Empty<string>());

            IWorkbook wb = new XSSFWorkbook();
            var sheet = wb.CreateSheet(string.IsNullOrWhiteSpace(sheetName) ? "Sheet1" : sheetName);

            // 样式：日期/表头/内容
            var dataFormat = wb.CreateDataFormat();

            var dateStyle = wb.CreateCellStyle();
            dateStyle.DataFormat = dataFormat.GetFormat("yyyy-MM-dd HH:mm:ss");

            var headerStyle = wb.CreateCellStyle();
            headerStyle.Alignment = HorizontalAlignment.Center;
            var headerFont = wb.CreateFont();
            headerFont.IsBold = true;
            headerFont.FontHeightInPoints = 11;
            headerStyle.SetFont(headerFont);

            var contentStyle = wb.CreateCellStyle();
            contentStyle.Alignment = HorizontalAlignment.Left;
            contentStyle.VerticalAlignment = VerticalAlignment.Center;
            contentStyle.WrapText = false;

            // Header
            var header = sheet.CreateRow(0);
            for (int c = 0; c < cols.Length; c++)
            {
                var cell = header.CreateCell(c);
                cell.SetCellValue(cols[c]);
                cell.CellStyle = headerStyle;
            }
            // 冻结首行
            sheet.CreateFreezePane(0, 1);

            // 列宽度统计：按 CP936 字节宽度估算（同 Utility.NpoiHelper）
            var widths = new int[cols.Length];
            for (int c = 0; c < cols.Length; c++)
            {
                widths[c] = GetCp936Width(cols[c]);
            }

            // 内容
            for (int r = 0; r < rows.Count; r++)
            {
                var row = sheet.CreateRow(r + 1);
                var dataRow = rows[r];

                for (int c = 0; c < cols.Length; c++)
                {
                    var key = cols[c];
                    // 忽略大小写匹配实际键
                    var hit = dataRow.Keys.FirstOrDefault(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase));
                    var val = hit == null ? null : dataRow[hit];

                    var cell = row.CreateCell(c);
                    cell.CellStyle = contentStyle;

                    // 类型写入（借鉴 Utility.NpoiHelper）
                    if (val == null)
                    {
                        cell.SetCellValue(string.Empty);
                    }
                    else if (val is DateTime dt)
                    {
                        cell.SetCellValue(dt);
                        cell.CellStyle = dateStyle;
                        widths[c] = Math.Max(widths[c], GetCp936Width(dt.ToString("yyyy-MM-dd HH:mm:ss")));
                    }
                    else if (val is DateTimeOffset dto)
                    {
                        var local = dto.LocalDateTime;
                        cell.SetCellValue(local);
                        cell.CellStyle = dateStyle;
                        widths[c] = Math.Max(widths[c], GetCp936Width(local.ToString("yyyy-MM-dd HH:mm:ss")));
                    }
                    else if (val is bool b)
                    {
                        cell.SetCellValue(b);
                        widths[c] = Math.Max(widths[c], GetCp936Width(b ? "TRUE" : "FALSE"));
                    }
                    else if (val is sbyte or byte or short or ushort or int or uint or long or ulong)
                    {
                        // 整数类型：使用 double 存入（Excel 单元格数值）
                        double dv = Convert.ToDouble(val);
                        cell.SetCellValue(dv);
                        widths[c] = Math.Max(widths[c], GetCp936Width(val.ToString() ?? ""));
                    }
                    else if (val is float or double or decimal)
                    {
                        double dv = Convert.ToDouble(val);
                        cell.SetCellValue(dv);
                        widths[c] = Math.Max(widths[c], GetCp936Width(val.ToString() ?? ""));
                    }
                    else if (val is IEnumerable<string> arr)
                    {
                        var s = string.Join(",", arr);
                        cell.SetCellValue(s);
                        widths[c] = Math.Max(widths[c], GetCp936Width(s));
                    }
                    else
                    {
                        var s = Convert.ToString(val) ?? string.Empty;
                        cell.SetCellValue(s);
                        widths[c] = Math.Max(widths[c], GetCp936Width(s));
                    }
                }
            }

            // 设置列宽（(宽度+2)*256，略加余量；避免超过 Excel 限制）
            for (int c = 0; c < cols.Length; c++)
            {
                var w = Math.Min((widths[c] + 2) * 256, 255 * 256);
                sheet.SetColumnWidth(c, w <= 0 ? (10 * 256) : w);
            }

            var ms = new MemoryStream();
            wb.Write(ms, leaveOpen: true);
            ms.Position = 0;
            return Task.FromResult<Stream>(ms);
        }

        private static int GetCp936Width(string? s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            try
            {
                return Encoding.GetEncoding(936).GetBytes(s).Length;
            }
            catch
            {
                // 回退 UTF8 字节数
                return Encoding.UTF8.GetBytes(s).Length;
            }
        }
    }
}