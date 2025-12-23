using System;
using System.Collections.Generic;
using System.Linq;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Infrastructure.IO.Factories
{
    /// <summary>
    /// 数据导出器工厂
    /// </summary>
    public class DataExporterFactory
    {
        private readonly IServiceProvider _serviceProvider;

        // 支持的格式和对应的类型映射
        private static readonly Dictionary<string, Type> FormatTypeMap = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase)
        {
            { "xlsx", typeof(ExcelExportService) },
            { "excel", typeof(ExcelExportService) },
            // 未来可以在这里添加更多格式
            { "csv", typeof(CsvExportService) },
            // { "pdf", typeof(PdfExportService) },
        };

        public DataExporterFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// 获取导出器
        /// </summary>
        /// <param name="format">格式（如 xlsx, csv, pdf）</param>
        /// <returns>导出器实例</returns>
        /// <exception cref="ArgumentException">不支持的格式</exception>
        public IDataExporter GetExporter(string format)
        {
            if (string.IsNullOrWhiteSpace(format))
            {
                throw new ArgumentException("格式不能为空", nameof(format));
            }

            // 标准化格式（去除点号等）
            var normalizedFormat = format.TrimStart('.').ToLower();

            if (!FormatTypeMap.TryGetValue(normalizedFormat, out var exporterType))
            {
                var supportedFormats = string.Join(", ", FormatTypeMap.Keys);
                throw new ArgumentException($"不支持的格式 '{format}'。支持的格式：{supportedFormats}", nameof(format));
            }

            // 从服务提供者获取导出器实例
            var exporter = _serviceProvider.GetService(exporterType) as IDataExporter;
            if (exporter == null)
            {
                throw new InvalidOperationException($"无法创建格式为 '{format}' 的导出器。");
            }

            return exporter;
        }

        /// <summary>
        /// 获取支持的格式列表
        /// </summary>
        /// <returns>支持的格式列表</returns>
        public IEnumerable<string> GetSupportedFormats()
        {
            return FormatTypeMap.Keys;
        }

        /// <summary>
        /// 检查格式是否支持
        /// </summary>
        /// <param name="format">格式</param>
        /// <returns>是否支持</returns>
        public bool IsFormatSupported(string format)
        {
            if (string.IsNullOrWhiteSpace(format))
            {
                return false;
            }

            var normalizedFormat = format.TrimStart('.').ToLower();
            return FormatTypeMap.ContainsKey(normalizedFormat);
        }
    }
}
