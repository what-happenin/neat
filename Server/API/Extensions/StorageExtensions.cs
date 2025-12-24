using Common.Helpers;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Factories;
using Common.Infrastructure.IO.Services;
using Common.Infrastructure.Parsing;
using Common.Infrastructure.Storage;
using Common.Infrastructure.Urls;
using NLog;

namespace API.Extensions
{
    public static class StorageExtensions
    {
        public static IServiceCollection AddStorageModule(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            var logger = LogManager.GetCurrentClassLogger();

            // FileHelper 静态初始化
            FileHelper.Initialize(environment.ContentRootPath);
            services.AddSingleton(new FileHelper(environment.ContentRootPath));

            // 单活文件存储配置读取
            var fileServerProvider = (configuration["FileServer"] ?? "localhost").Trim().ToLowerInvariant();
            var ossEndpoint = configuration["Oss:Endpoint"];
            var ossBucket = configuration["Oss:Bucket"];
            var ossAccessKeyId = configuration["Oss:AccessKeyId"];
            var ossAccessKeySecret = configuration["Oss:AccessKeySecret"];
            var ossPublicDomain = configuration["Oss:PublicDomain"];

            switch (fileServerProvider)
            {
                case "aliyun-oss":
                    if (string.IsNullOrWhiteSpace(ossEndpoint) ||
                        string.IsNullOrWhiteSpace(ossBucket) ||
                        string.IsNullOrWhiteSpace(ossAccessKeyId) ||
                        string.IsNullOrWhiteSpace(ossAccessKeySecret))
                    {
                        logger.Warn("OSS参数不完整，回退到本地存储: Endpoint={Endpoint}, Bucket={Bucket}", ossEndpoint, ossBucket);
                        services.AddSingleton<IFileStorage, LocalFileStorage>();
                    }
                    else
                    {
                        services.AddSingleton<IFileStorage>(ctx =>
                            new AliyunOssFileStorage(
                                ossEndpoint!, ossBucket!, ossAccessKeyId!, ossAccessKeySecret!, ossPublicDomain));
                    }
                    break;
                case "localhost":
                default:
                    services.AddSingleton<IFileStorage, LocalFileStorage>();
                    break;
            }

            // URL 解析提供者
            services.AddSingleton<IFileUrlProvider, FileUrlProvider>();

            // 注册导出器工厂及具体实现
            services.AddScoped<DataExporterFactory>();
            services.AddScoped<ExcelExportService>();
            services.AddScoped<CsvExportService>();
            services.AddScoped<WordExportService>();
            services.AddScoped<PdfExportService>();

            // 注册导入器工厂及具体实现
            services.AddScoped<DataImporterFactory>();
            services.AddScoped<ExcelImportService>();
            services.AddScoped<CsvImportService>();

            // 注册 Docx 解析器
            services.AddScoped<IDocxParser, DocxParser>();

            return services;
        }
    }
}
