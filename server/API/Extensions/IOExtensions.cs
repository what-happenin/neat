using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Factories;
using Common.Infrastructure.IO.Services;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    public static class IOExtensions
    {
        public static IServiceCollection AddIOModule(this IServiceCollection services)
        {
            // 注册导出服务
            services.AddScoped<ExcelExportService>();
            services.AddScoped<CsvExportService>();
            // Word/Pdf 暂时未完全实现，如有需要也可注册
            // services.AddScoped<WordExportService>();
            // services.AddScoped<PdfExportService>();

            // 注册导入服务
            services.AddScoped<ExcelImportService>();
            services.AddScoped<CsvImportService>();

            // 注册工厂
            services.AddScoped<DataExporterFactory>();
            services.AddScoped<DataImporterFactory>();

            // 默认 IDataExporter 指向 Excel (为了兼容直接注入 IDataExporter 的旧代码)
            services.AddScoped<IDataExporter>(sp => sp.GetRequiredService<ExcelExportService>());

            // 默认 IDataImporter 指向 Excel
            services.AddScoped<IDataImporter>(sp => sp.GetRequiredService<ExcelImportService>());

            return services;
        }
    }
}
