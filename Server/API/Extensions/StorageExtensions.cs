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
                        throw new Exception("OSS参数不完整。请检查配置。");
                    }
                    else
                    {
                        services.AddSingleton<IFileStorage>(ctx =>
                            new AliyunOssFileStorage(
                                ossEndpoint!, ossBucket!, ossAccessKeyId!, ossAccessKeySecret!, ossPublicDomain));
                    }
                    break;
                case "localhost":
                    var webRootPath = environment.WebRootPath;
                    if (string.IsNullOrEmpty(webRootPath))
                    {
                        webRootPath = Path.Combine(environment.ContentRootPath, "wwwroot");
                    }
                    services.AddSingleton<IFileStorage>(new LocalFileStorage(webRootPath));
                    break;
                default:
                    throw new Exception($"不支持的文件存储类型: {fileServerProvider}。请配置 aliyun-oss 或 localhost。");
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
