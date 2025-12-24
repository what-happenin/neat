using Common.Infrastructure.Http;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    /// <summary>
    /// HTTP 模块扩展方法
    /// </summary>
    public static class HttpExtensions
    {
        /// <summary>
        /// 注册 HTTP 基础设施模块
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddHttpModule(this IServiceCollection services)
        {
            // 注册 Typed HttpClient
            // 如需添加重试策略 (Polly)，请引用 Microsoft.Extensions.Http.Polly 包并在此处配置
            // e.g. .AddTransientHttpErrorPolicy(...)
            services.AddHttpClient<HttpClientWrapper>();
            
            return services;
        }
    }
}
