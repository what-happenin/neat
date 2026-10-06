using Microsoft.AspNetCore.Http.Features;

namespace Web.Hosting.Composition
{
    /// <summary>
    /// 宿主级请求限制（Kestrel / 表单上传 / IIS）。
    /// 上限经配置 `RequestLimits:MaxRequestBodySizeBytes` 调整，默认 100MB（与 Nginx client_max_body_size 对齐）。
    /// 大文件走 OSS 客户端直传，不经过本服务；单个上传端点如需更大可用 [RequestSizeLimit] 精细放宽。
    /// </summary>
    public static class HostConfigurationExtensions
    {
        public static WebApplicationBuilder ConfigureHostLimits(this WebApplicationBuilder builder)
        {
            // 请求体大小限制：防止无上限请求耗尽内存(DoS/OOM)
            var maxRequestBodySize = builder.Configuration.GetValue("RequestLimits:MaxRequestBodySizeBytes", 100L * 1024 * 1024);

            builder.WebHost.ConfigureKestrel(options =>
            {
                // HTTP 请求行最大大小，默认 8KB；适度放宽到 16KB，避免超长 URL 被拒
                options.Limits.MaxRequestLineSize = 16 * 1024;
                // 请求缓冲区大小（缓冲阈值，非硬上限）
                options.Limits.MaxRequestBufferSize = 1 * 1024 * 1024;
                // 请求正文最大字节数（硬上限）
                options.Limits.MaxRequestBodySize = maxRequestBodySize;
            });

            // 表单(multipart)上传限制：正文上限与请求体对齐；单字段值与 multipart 头恢复合理默认值
            builder.Services.Configure<FormOptions>(opt =>
            {
                opt.MultipartBodyLengthLimit = maxRequestBodySize; // multipart 请求体上限
                opt.ValueLengthLimit = 4 * 1024 * 1024;            // 单个表单字段值上限 4MB（默认值）
                opt.MultipartHeadersLengthLimit = 16 * 1024;       // multipart 头上限 16KB（默认值）
            });
            builder.Services.Configure<IISServerOptions>(opt =>
            {
                opt.MaxRequestBodySize = maxRequestBodySize;
            });

            return builder;
        }
    }
}
