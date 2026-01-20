using Common.Helpers;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Factories;
using Common.Infrastructure.IO.Services;
using Common.Infrastructure.Parsing;
using Common.Infrastructure.Storage;
using Common.Infrastructure.Urls;
using Microsoft.Extensions.Options;
using Common.Options;
using NLog;

namespace API.Extensions
{
    public static class StorageExtensions
    {
        public static IServiceCollection AddStorageModule(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            var logger = LogManager.GetCurrentClassLogger();

            services.AddSingleton<IFileStorage>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var env = sp.GetRequiredService<IWebHostEnvironment>();
                var aliyunOptions = sp.GetRequiredService<IOptions<AliyunOptions>>().Value;

                var fileServerProvider = (config["FileServer"] ?? "localhost").Trim().ToLowerInvariant();

                if (fileServerProvider == "aliyun-oss")
                {
                    // 优先读取 Aliyun 节点下的配置
                    var oss = aliyunOptions.Oss;
                    // 兼容旧配置（如果有）
                    var ossEndpoint = !string.IsNullOrEmpty(oss.Endpoint) ? oss.Endpoint : config["Oss:Endpoint"];
                    var ossBucket = !string.IsNullOrEmpty(oss.Bucket) ? oss.Bucket : config["Oss:Bucket"];
                    var ossPublicDomain = !string.IsNullOrEmpty(oss.PublicDomain) ? oss.PublicDomain : config["Oss:PublicDomain"];

                    // AccessKey 优先使用 Oss 下的，其次使用 Aliyun 全局的，最后尝试旧配置
                    var ossAccessKeyId = !string.IsNullOrEmpty(oss.AccessKeyId) ? oss.AccessKeyId :
                                         !string.IsNullOrEmpty(aliyunOptions.AccessKeyId) ? aliyunOptions.AccessKeyId :
                                         config["Oss:AccessKeyId"];
                    var ossAccessKeySecret = !string.IsNullOrEmpty(oss.AccessKeySecret) ? oss.AccessKeySecret :
                                             !string.IsNullOrEmpty(aliyunOptions.AccessKeySecret) ? aliyunOptions.AccessKeySecret :
                                             config["Oss:AccessKeySecret"];

                    if (string.IsNullOrWhiteSpace(ossEndpoint) ||
                        string.IsNullOrWhiteSpace(ossBucket) ||
                        string.IsNullOrWhiteSpace(ossAccessKeyId) ||
                        string.IsNullOrWhiteSpace(ossAccessKeySecret))
                    {
                        throw new Exception("OSS参数不完整。请检查配置。");
                    }

                    return new AliyunOssFileStorage(ossEndpoint!, ossBucket!, ossAccessKeyId!, ossAccessKeySecret!, ossPublicDomain);
                }
                else if (fileServerProvider == "localhost")
                {
                    var webRootPath = env.WebRootPath;
                    if (string.IsNullOrEmpty(webRootPath))
                    {
                        webRootPath = Path.Combine(env.ContentRootPath, "wwwroot");
                    }
                    return new LocalFileStorage(webRootPath);
                }
                else
                {
                    throw new Exception($"不支持的文件存储类型: {fileServerProvider}。请配置 aliyun-oss 或 localhost。");
                }
            });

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

            // // 注册 Docx 解析器
            // services.AddScoped<IDocumentParser, WordParser>();

            return services;
        }
    }
}
