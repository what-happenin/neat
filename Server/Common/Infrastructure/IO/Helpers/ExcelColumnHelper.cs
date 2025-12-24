using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Common.Infrastructure.IO.Helpers
{
    /// <summary>
    /// Excel 列宽调整辅助类
    /// </summary>
    public static class ExcelColumnHelper
    {
        /// <summary>
        /// 自动调整列宽
        /// </summary>
        public static MemoryStream AutoFitColumns(
            MemoryStream originalStream,
            int minWidth = 10,
            int maxWidth = 80,
            Dictionary<int, int>? columnMaxWidths = null)
        {
            try
            {
                var newStream = new MemoryStream();
                originalStream.Position = 0;
                originalStream.CopyTo(newStream);
                newStream.Position = 0;

                using (var package = SpreadsheetDocument.Open(newStream, true))
                {
                    var workbookPart = package.WorkbookPart;
                    if (workbookPart == null) return newStream;

                    var worksheetPart = workbookPart.WorksheetParts.FirstOrDefault();

                    if (worksheetPart == null)
                    {
                        newStream.Position = 0;
                        return newStream;
                    }

                    var worksheet = worksheetPart.Worksheet;
                    var sheetData = worksheet.GetFirstChild<SheetData>();

                    if (sheetData == null)
                    {
                        newStream.Position = 0;
                        return newStream;
                    }

                    // 计算每列的最大宽度
                    var columnWidths = CalculateColumnWidths(sheetData, workbookPart);

                    // 应用列宽
                    ApplyColumnWidths(worksheet, sheetData, columnWidths, minWidth, maxWidth, columnMaxWidths);

                    worksheetPart.Worksheet.Save();
                }

                newStream.Position = 0;
                return newStream;
            }
            catch
            {
                var fallbackStream = new MemoryStream();
                originalStream.Position = 0;
                originalStream.CopyTo(fallbackStream);
                fallbackStream.Position = 0;
                return fallbackStream;
            }
        }

        /// <summary>
        /// 计算每列的宽度
        /// </summary>
        private static Dictionary<int, double> CalculateColumnWidths(SheetData sheetData, WorkbookPart workbookPart)
        {
            var columnWidths = new Dictionary<int, double>();
            var rows = sheetData.Elements<Row>().ToList();

            foreach (var row in rows)
            {
                var cells = row.Elements<Cell>().ToList();
                for (int i = 0; i < cells.Count; i++)
                {
                    var cell = cells[i];
                    var cellValue = GetCellValue(cell, workbookPart);
                    var width = CalculateWidth(cellValue);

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

            return columnWidths;
        }

        /// <summary>
        /// 应用列宽设置
        /// </summary>
        private static void ApplyColumnWidths(
            Worksheet worksheet,
            SheetData sheetData,
            Dictionary<int, double> columnWidths,
            int minWidth,
            int maxWidth,
            Dictionary<int, int>? columnMaxWidths)
        {
            var columns = worksheet.GetFirstChild<Columns>();
            if (columns == null)
            {
                columns = new Columns();
                worksheet.InsertBefore(columns, sheetData);
            }

            foreach (var (colIndex, width) in columnWidths)
            {
                var finalWidth = Math.Min(Math.Max(width, minWidth), maxWidth);

                // 如果指定了特定列的最大宽度
                if (columnMaxWidths?.ContainsKey(colIndex) == true)
                {
                    finalWidth = Math.Min(finalWidth, columnMaxWidths[colIndex]);
                }

                var column = new Column
                {
                    Min = (uint)(colIndex + 1),
                    Max = (uint)(colIndex + 1),
                    Width = finalWidth,
                    CustomWidth = true
                };
                columns.Append(column);
            }
        }

        /// <summary>
        /// 获取单元格值
        /// </summary>
        private static string GetCellValue(Cell cell, WorkbookPart workbookPart)
        {
            if (cell?.CellValue == null)
                return string.Empty;

            var value = cell.CellValue.Text;

            if (cell.DataType?.Value == CellValues.SharedString)
            {
                var stringTable = workbookPart?.SharedStringTablePart?.SharedStringTable;
                if (stringTable != null)
                {
                    value = stringTable.ElementAt(int.Parse(value)).InnerText;
                }
            }

            return value ?? string.Empty;
        }

        /// <summary>
        /// 计算列宽
        /// </summary>
        private static double CalculateWidth(string content)
        {
            if (string.IsNullOrEmpty(content))
                return 10;

            try
            {
                var bytes = Encoding.GetEncoding("GB2312").GetByteCount(content);
                return (bytes / 2.0) + 2;
            }
            catch
            {
                return content.Length * 1.5;
            }
        }
    }
}

