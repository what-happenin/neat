using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Web.Hosting.Middlewares
{
    /// <summary>
    /// 安全响应头中间件（防类型嗅探 / 点击劫持 / 引荐泄露 / HTTPS 降级）。
    /// <para>
    /// 语义：
    /// 1. 统一为全部响应设置四类基础安全头（<c>200/401/404/健康检查</c> 全覆盖，靠中间件而非端点保证）。
    /// 2. HSTS 仅 HTTPS 请求输出（<c>request.IsHttps</c> 为真），避免纯 HTTP 部署下浏览器被锁定无法回退。
    /// 3. 不引第三方库（如 NetEscapades.Headers），手写 30 行满足需求，保持底座少依赖。
    /// </para>
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly SecurityHeaderOptions _options;

        public SecurityHeadersMiddleware(RequestDelegate next, IOptions<SecurityHeaderOptions> options)
        {
            _next = next;
            _options = options.Value;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["X-XSS-Protection"] = "0";
            headers["Referrer-Policy"] = _options.ReferrerPolicy;

            // HSTS 仅 https；纯 http 部署输出 HSTS 会锁死浏览器，不做
            if (context.Request.IsHttps)
            {
                headers["Strict-Transport-Security"] = _options.HstsMaxAge;
            }

            await _next(context);
        }
    }

    /// <summary>
    /// 安全响应头选项（引用 <c>Security:Headers</c> 配置节）。
    /// </summary>
    public class SecurityHeaderOptions
    {
        public const string SectionName = "Security:Headers";

        /// <summary>
        /// Referrer-Policy 值，默认 strict-origin-when-cross-origin（跨域仅带来源）。
        /// </summary>
        public string ReferrerPolicy { get; set; } = "strict-origin-when-cross-origin";

        /// <summary>
        /// HSTS max-age，默认 1 年含子域。
        /// </summary>
        public string HstsMaxAge { get; set; } = "max-age=31536000; includeSubDomains";
    }
}
