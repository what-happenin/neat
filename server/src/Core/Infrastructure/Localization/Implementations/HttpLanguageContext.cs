using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Server.Core.Infrastructure.Localization.Abstractions;
using Core.Options;

namespace Server.Core.Infrastructure.Localization.Implementations
{
    public class HttpLanguageContext : ILanguageContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LocalizationOptions _localization;

        public HttpLanguageContext(IHttpContextAccessor httpContextAccessor, IOptions<LocalizationOptions> localization)
        {
            _httpContextAccessor = httpContextAccessor;
            _localization = localization.Value;
        }

        public string CurrentLanguage
        {
            get
            {
                // 多语言关闭：锁定默认语言，忽略客户端 Accept-Language（等价"单语中文"，业务无需逐个适配）
                if (!_localization.Enabled)
                {
                    return _localization.DefaultLanguage;
                }

                var context = _httpContextAccessor.HttpContext;
                if (context == null)
                {
                    return _localization.DefaultLanguage;
                }

                // 获取 Header 中的 Accept-Language
                var acceptLanguage = context.Request.Headers["Accept-Language"].ToString();

                // 简单处理：取第一个语言，例如 "zh-CN,zh;q=0.9" -> "zh-CN"
                var lang = acceptLanguage.Split(',').FirstOrDefault()?.Trim();

                // 默认回退到默认语言
                return string.IsNullOrEmpty(lang) ? _localization.DefaultLanguage : lang;
            }
        }
    }
}
