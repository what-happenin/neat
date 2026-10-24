using Microsoft.AspNetCore.Http;
using Server.Core.Infrastructure.Localization.Abstractions;

namespace Server.Core.Infrastructure.Localization.Implementations
{
    public class HttpLanguageContext : ILanguageContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpLanguageContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string CurrentLanguage
        {
            get
            {
                var context = _httpContextAccessor.HttpContext;
                if (context == null)
                {
                    return "zh-CN";
                }

                // 获取 Header 中的 Accept-Language
                var acceptLanguage = context.Request.Headers["Accept-Language"].ToString();

                // 简单处理：取第一个语言，例如 "zh-CN,zh;q=0.9" -> "zh-CN"
                var lang = acceptLanguage.Split(',').FirstOrDefault()?.Trim();

                // 默认回退到 zh-CN
                return string.IsNullOrEmpty(lang) ? "zh-CN" : lang;
            }
        }
    }
}
