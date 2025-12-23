using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Models;
using CsvHelper;
using CsvHelper.Configuration;

namespace Common.Infrastructure.IO.Services
{
    /// <summary>
    /// CSV 导出服务（基于 CsvHelper）
    /// </summary>
    public class CsvExportService : IDataExporter
    {
        public string FileExtension => ".csv";
        public string MimeType => "text/csv";

        public async Task<byte[]> ExportAsync<T>(IEnumerable<T> data, ExportOptions options)
        {
            // 参数验证
            if (data == null)
            {
                throw new System.ArgumentNullException(nameof(data));
            }

            if (options == null)
            {
                throw new System.ArgumentNullException(nameof(options));
            }

            var columnMapping = options.ColumnMapping;
            if (columnMapping == null || !columnMapping.Any())
            {
                throw new System.ArgumentNullException(nameof(options.ColumnMapping), "列映射不能为空");
            }

            // 转换数据格式
            var exportData = data.Select(item =>
            {
                var dict = new Dictionary<string, object>();
                foreach (var (propName, displayName) in columnMapping)
                {
                    var prop = typeof(T).GetProperty(propName);
                    if (prop != null)
                    {
                        var value = prop.GetValue(item);
                        dict[displayName] = value ?? string.Empty;
                    }
                }
                return dict;
            }).ToList();

            // 使用 CsvHelper 生成 CSV 文件
            await using var memoryStream = new MemoryStream();
            await using var writer = new StreamWriter(memoryStream, Encoding.UTF8);
            await using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));

            // 写入表头
            foreach (var header in columnMapping.Values)
            {
                csv.WriteField(header);
            }
            await csv.NextRecordAsync();

            // 写入数据
            foreach (var item in exportData)
            {
                foreach (var header in columnMapping.Values)
                {
                    csv.WriteField(item.GetValueOrDefault(header));
                }
                await csv.NextRecordAsync();
            }

            await writer.FlushAsync();
            return memoryStream.ToArray();
        }
    }
}
