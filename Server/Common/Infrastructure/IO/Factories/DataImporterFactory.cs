using System;
using System.Collections.Generic;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Services;

namespace Common.Infrastructure.IO.Factories
{
    /// <summary>
    /// 数据导入器工厂
    /// </summary>
    public class DataImporterFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public DataImporterFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// 根据文件扩展名获取导入器
        /// </summary>
        /// <param name="fileExtension">文件扩展名 (e.g., ".xlsx", ".csv")</param>
        /// <returns>对应的数据导入器</returns>
        public IDataImporter GetImporter(string fileExtension)
        {
            return fileExtension.ToLower() switch
            {
                ".xlsx" or ".xls" => (IDataImporter)_serviceProvider.GetService(typeof(ExcelImportService))!,
                ".csv" => (IDataImporter)_serviceProvider.GetService(typeof(CsvImportService))!,
                _ => throw new NotSupportedException($"不支持的文件类型: {fileExtension}")
            };
        }
    }
}

