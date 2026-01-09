using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Models;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Common.Infrastructure.IO.Services
{
    /// <summary>
    /// CSV 导入服务
    /// </summary>
    public class CsvImportService : IDataImporter
    {
        public Task<ImportResult<T>> ImportAsync<T>(Stream stream, Dictionary<string, string> columnMapping) where T : class, new()
        {
            return Task.FromException<ImportResult<T>>(new NotImplementedException());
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
            throw new NotImplementedException();
        }

        public Task<List<Dictionary<string, object>>> ImportDynamicAsync(Stream stream)
        {
            throw new NotSupportedException("暂不支持 CSV 动态导入，请使用 Excel 格式。");
        }
    }
}
