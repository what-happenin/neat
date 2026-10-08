using Core.Infrastructure.IO.Factories;
using Core.Infrastructure.IO.Services;
using Core.Infrastructure.Storage;
using Core.Infrastructure.Urls;
using Microsoft.Extensions.Options;
using Core.Options;

namespace Web.Hosting.Composition
{
    public static class StorageExtensions
    {
        public static IServiceCollection AddStorageModule(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            services.AddSingleton<IFileStorage>(static sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var env = sp.GetRequiredService<IWebHostEnvironment>();
                var aliyunOptions = sp.GetRequiredService<IOptions<AliyunOptions>>().Value;

                var fileServerProvider = (config["FileServer"] ?? "localhost").Trim().ToLowerInvariant();

                if (fileServerProvider == "aliyun-oss")
                {
                    // 单一来源：全部取自 AliyunOptions（凭证可选回退到 Aliyun 全局）
                    var oss = aliyunOptions.Oss;
                    var ossEndpoint = oss.Endpoint;
                    var ossBucket = oss.Bucket;
                    var ossPublicDomain = oss.PublicDomain;

                    var ossAccessKeyId = !string.IsNullOrEmpty(oss.AccessKeyId) ? oss.AccessKeyId : aliyunOptions.AccessKeyId;
                    var ossAccessKeySecret = !string.IsNullOrEmpty(oss.AccessKeySecret) ? oss.AccessKeySecret : aliyunOptions.AccessKeySecret;

                    if (string.IsNullOrWhiteSpace(ossEndpoint) ||
                        string.IsNullOrWhiteSpace(ossBucket) ||
                        string.IsNullOrWhiteSpace(ossAccessKeyId) ||
                        string.IsNullOrWhiteSpace(ossAccessKeySecret))
                    {
                        throw new Exception("OSS参数不完整。请检查配置。");
                    }

                    return new AliyunOssFileStorage(ossEndpoint, ossBucket, ossAccessKeyId, ossAccessKeySecret, ossPublicDomain);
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
            // 富文本 URL 重写（《07-方案》批 5：由 Core/Helpers/HtmlHelper 归位的注入服务）
            services.AddSingleton<IHtmlUrlRewriteService, HtmlUrlRewriteService>();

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
