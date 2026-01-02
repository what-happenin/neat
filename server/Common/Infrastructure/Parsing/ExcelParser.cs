using MiniExcelLibs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// Excel 解析器 (基于 MiniExcel)
    /// </summary>
    public class ExcelParser : IDocumentParser
    {
        public bool CanHandle(string fileExtension)
        {
            var ext = fileExtension?.ToLower();
            return ext == ".xlsx" || ext == ".xls" || ext == ".csv";
        }

        public Task<List<object>> ParseAsync(Stream stream, object? context = null)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            try
            {
                // 使用 MiniExcel 直接读取为动态对象列表
                var rows = stream.Query(useHeaderRow: true).ToList();
                var result = new List<object>();

                foreach (IDictionary<string, object> row in rows)
                {
                    // 过滤掉空行或无效数据
                    if (row != null && row.Keys.Count > 0)
                    {
                        // 转换为 Dictionary<string, object> 以便后续处理
                        result.Add(new Dictionary<string, object>(row));
                    }
                }

                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"读取 Excel 文件失败：{ex.Message}", ex);
            }
        }
    }
}
