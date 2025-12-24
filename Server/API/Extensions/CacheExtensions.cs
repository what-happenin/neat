using Common.Helpers;
using Common.Infrastructure.Cache;
using Model.ViewModels;

namespace API.Extensions
{
    public static class CacheExtensions
    {
        public static IServiceCollection AddCacheModule(this IServiceCollection services, IConfiguration configuration)
        {
            //配置缓存服务器
            services.Configure<CacheSettingsDto>(configuration.GetSection("CacheSettings"));
            var cacheSetting = configuration.GetSection("CacheSettings").Get<CacheSettingsDto>();
            if (cacheSetting != null && cacheSetting.Enabled)
            {
                switch (cacheSetting.Provider)
                {
                    case "InMemory":
                        services.AddDistributedMemoryCache();
                        // 注册统一缓存接口 (目前使用内存实现)
                        services.AddSingleton<ICacheService, InMemoryCacheService>();
                        break;
                }
            }
            else
            {
                // 默认/未配置也回退到内存实现，确保注入不失败
                services.AddSingleton<ICacheService, InMemoryCacheService>();
            }

            return services;
        }
    }
}
