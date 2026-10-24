using Core.Infrastructure.IO.Abstractions;
using Core.Infrastructure.IO.Models;

namespace Core.Infrastructure.IO.Services
{
    /// <summary>
    /// CSV 导入服务
    /// </summary>
    public class CsvImportService : IDataImporter
    {
        public Task<ImportResult<T>> ImportAsync<T>(Stream stream, Dictionary<string, string> columnMapping) where T : class, new()
        {
            return Task.FromException<ImportResult<T>>(new NotSupportedException("暂不支持 CSV 导入，请使用 Excel 格式。"));
        }

        public async Task<ExportResult> GenerateTemplateAsync(Dictionary<string, string> columnMapping)
        {
            await using var stream = new MemoryStream();
            await using var writer = new StreamWriter(stream);
            writer.WriteLine(string.Join(',', columnMapping.Keys));
            await writer.FlushAsync();
            stream.Position = 0;
            return new ExportResult(stream, "模板.csv", "text/csv");
        }

        public Task<ExportResult> GenerateTemplateAsync(TemplateOptions options)
        {
            throw new NotSupportedException("暂不支持自定义模板选项，请使用列映射重载。");
        }

        public Task<List<Dictionary<string, object>>> ImportDynamicAsync(Stream stream)
        {
            throw new NotSupportedException("暂不支持 CSV 动态导入，请使用 Excel 格式。");
        }
    }
}
