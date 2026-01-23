using Core.Infrastructure.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.DependencyInjection;

namespace Web.Extensions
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

        /// <summary>
        /// 配置反向代理头传递
        /// </summary>
        public static IServiceCollection AddForwardedHeadersConfiguration(this IServiceCollection services)
        {
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                // 清空默认限制，信任所有代理（根据实际部署环境调整）
                // 在 Docker/K8s 环境中通常需要这样配置
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });
            return services;
        }
    }
}
