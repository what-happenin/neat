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
        public async Task<ImportResult<T>> ImportAsync<T>(Stream stream, Dictionary<string, string> columnMapping) where T : class, new()
        {
            throw new NotImplementedException();
            //var result = new ImportResult<T>();

            //if (stream == null) throw new ArgumentNullException(nameof(stream));
            //if (columnMapping == null || !columnMapping.Any())
            //    throw new ArgumentNullException(nameof(columnMapping));

            //using var reader = new StreamReader(stream);
            //using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            //var records = await csv.GetRecordsAsync<object>()
            //    .ToListAsync();

            //var rowIndex = 2;
            //foreach (var record in records)
            //{
            //    var dict = (IDictionary<string, object>)record;
            //    try
            //    {
            //        var entity = new T();
            //        foreach (var (fileHeader, propName) in columnMapping)
            //        {
            //            if (!dict.ContainsKey(fileHeader)) continue;
            //            var prop = typeof(T).GetProperty(propName);
            //            if (prop == null) continue;
            //            var value = dict[fileHeader];
            //            if (value == null) continue;
            //            prop.SetValue(entity, Convert.ChangeType(value, prop.PropertyType));
            //        }
            //        result.SuccessData.Add(entity);
            //        result.SuccessCount++;
            //    }
            //    catch (Exception ex)
            //    {
            //        result.Errors.Add(new ImportError(rowIndex, "", ex.Message));
            //        result.FailureCount++;
            //    }
            //    rowIndex++;
            //}
            //return result;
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
    }
}
