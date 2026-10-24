using Core.Infrastructure.IO.Factories;
using Core.Infrastructure.IO.Services;
using Core.Infrastructure.Storage;
using Core.Infrastructure.Urls;
using Microsoft.Extensions.Logging;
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
                        // S-6 优雅降级：OSS 参数缺失时不可让系统启动失败（会阻断上传以外全部业务）。
                        // 落入本地存储，并通过日志明确提示；待配置齐全后切回 OSS。
                        var localRoot = env.WebRootPath;
                        if (string.IsNullOrEmpty(localRoot))
                        {
                            localRoot = Path.Combine(env.ContentRootPath, "wwwroot");
                        }
                        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Storage");
                        logger.LogWarning("OSS 参数不完整（Endpoint/Bucket/AccessKey 缺失），已降级使用本地存储。请检查 FileServer/Aliyun:Oss 配置。");
                        return new LocalFileStorage(localRoot);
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
            // 富文本 URL 重写（由 Core/Helpers/HtmlHelper 归位的注入服务）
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
