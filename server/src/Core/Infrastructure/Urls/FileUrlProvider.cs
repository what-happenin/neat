using Core.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Core.Infrastructure.Urls
{
    /// <summary>
    /// 将相对路径/对象键转换为可访问URL的默认实现。
    /// 规则：
    /// - 空值：返回 null
    /// - 绝对URL（http/https/blob/data）：原样返回
    /// - 其他：
    ///   * 若 FileServer=aliyun-oss 且配置了 OSS 公网域名，则返回 公网域名 + "/" + key
    ///   * 否则尽量使用 HttpContext 组装站点基址返回 baseUrl + "/" + key；若不可用则返回 "/" + key
    /// </summary>
    public sealed class FileUrlProvider : IFileUrlProvider
    {
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _http;
        private readonly AliyunOptions _aliyun;

        public FileUrlProvider(IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IOptions<AliyunOptions> aliyunOptions)
        {
            _config = configuration;
            _http = httpContextAccessor;
            _aliyun = aliyunOptions.Value;
        }

        public string? ToPublicUrl(string? pathOrKey, HttpContext? httpContext = null)
        {
            if (string.IsNullOrWhiteSpace(pathOrKey))
            {
                return null;
            }

            var u = pathOrKey.Trim();

            if (PathKeyHelper.IsAbsoluteUrl(u))
            {
                return u;
            }

            // 归一化对象键
            var key = PathKeyHelper.ToObjectKey(u);

            // 尝试使用OSS自定义域名
            var provider = (_config["FileServer"] ?? "localhost").Trim().ToLowerInvariant();
            var publicDomain = _aliyun.Oss.PublicDomain;
            if (provider == "aliyun-oss" && !string.IsNullOrWhiteSpace(publicDomain))
            {
                return $"{publicDomain.Trim().TrimEnd('/')}/{key}";
            }

            // 使用当前请求上下文的基址（如 https://host[:port][/pathbase]）
            var ctx = httpContext ?? _http.HttpContext;
            if (ctx?.Request != null && !string.IsNullOrWhiteSpace(ctx.Request.Scheme) && ctx.Request.Host.HasValue)
            {
                var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}{ctx.Request.PathBase}".TrimEnd('/');
                return $"{baseUrl}/{key}";
            }

            // 回退：返回以/开头的相对路径
            return "/" + key;
        }
    }
}
