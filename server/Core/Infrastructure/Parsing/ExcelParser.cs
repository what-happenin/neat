using MiniExcelLibs;

namespace Core.Infrastructure.Parsing
{
    /// <summary>
    /// Excel 解析器 (基于 MiniExcel)
    /// </summary>
    public class ExcelParser : IDocumentParser
    {
        public bool CanHandle(string fileExtension)
        {
            var ext = fileExtension?.ToLower();
            return ext is ".xlsx" or ".xls" or ".csv";
        }

        public Task<List<object>> ParseAsync(Stream stream, object? context = null)
        {
            ArgumentNullException.ThrowIfNull(stream);

            try
            {
                // 使用 MiniExcel 直接读取为动态对象列表
                var rows = stream.Query(useHeaderRow: true).ToList();
                var result = new List<object>();

                foreach (IDictionary<string, object> row in rows.Select(static v => (IDictionary<string, object>)v))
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
