using Core.Infrastructure.Cache;
using Microsoft.Extensions.Caching.Distributed;
using Serilog;
using StackExchange.Redis;

namespace Web.Hosting.Composition
{
    public static class CacheExtensions
    {
        /// <summary>
        /// Redis Key 默认前缀：防止在共享 Redis 实例中与其他应用发生 Key 冲突
        /// </summary>
        private const string DefaultInstanceName = "Neat:";

        public static IServiceCollection AddCacheModule(this IServiceCollection services, IConfiguration configuration)
        {
            //配置缓存服务器
            services.Configure<CacheSettingsDto>(configuration.GetSection("CacheSettings"));
            var cacheSetting = configuration.GetSection("CacheSettings").Get<CacheSettingsDto>();

            if (cacheSetting == null || !cacheSetting.Enabled)
            {
                // 默认/未配置也回退到内存实现，确保注入不失败
                services.AddSingleton<ICacheService, InMemoryCacheService>();
                return services;
            }

            switch ((cacheSetting.Provider ?? "InMemory").Trim().ToLowerInvariant())
            {
                case "redis":
                    AddRedisCache(services, cacheSetting);
                    break;

                case "inmemory":
                    services.AddDistributedMemoryCache();
                    services.AddSingleton<ICacheService, InMemoryCacheService>();
                    break;

                default:
                    throw new InvalidOperationException(
                        $"不支持的缓存提供程序：{cacheSetting.Provider}（可选值：InMemory / Redis）");
            }

            return services;
        }

        /// <summary>
        /// 注册 Redis 分布式缓存
        /// 启动阶段完成连通性探测：连接失败时按配置回退到内存缓存，或直接快速失败
        /// </summary>
        private static void AddRedisCache(IServiceCollection services, CacheSettingsDto cacheSetting)
        {
            if (string.IsNullOrWhiteSpace(cacheSetting.RedisServer))
            {
                throw new InvalidOperationException(
                    "CacheSettings:RedisServer 未配置，无法使用 Redis 缓存（或将 CacheSettings:Provider 改为 InMemory）");
            }

            // 统一 InstanceName：未配置时使用 Neat:，配置值自动补全结尾冒号，保证与扫描前缀一致
            var instanceName = string.IsNullOrWhiteSpace(cacheSetting.InstanceName)
                ? DefaultInstanceName
                : cacheSetting.InstanceName.Trim();
            if (!instanceName.EndsWith(':'))
            {
                instanceName += ":";
            }

            var defaultExpiry = cacheSetting.DefaultExpirationMinutes is > 0
                ? TimeSpan.FromMinutes(cacheSetting.DefaultExpirationMinutes.Value)
                : (TimeSpan?)null;

            // 1. 启动探测：连不上时立即感知，避免运行期才暴露配置问题
            IConnectionMultiplexer? multiplexer = null;
            try
            {
                var options = ConfigurationOptions.Parse(cacheSetting.RedisServer, true);
                options.AbortOnConnectFail = true; // 探测阶段失败必须抛错，交由下方策略处理
                options.ConnectTimeout = 5000;
                options.ConnectRetry = 2;
                multiplexer = ConnectionMultiplexer.Connect(options);
            }
            catch (Exception ex)
            {
                if (!cacheSetting.FallbackToInMemory)
                {
                    throw new InvalidOperationException(
                        $"Redis 连接失败（{cacheSetting.RedisServer}），且已禁用内存回退（CacheSettings:FallbackToInMemory=false）", ex);
                }

                Log.Warning(ex,
                    "Redis 连接失败（{RedisServer}），已按配置回退到内存缓存；多实例部署下缓存将不再共享",
                    cacheSetting.RedisServer);
            }

            // 2. 回退：注册内存实现
            if (multiplexer == null)
            {
                services.AddSingleton<ICacheService, InMemoryCacheService>();
                return;
            }

            // 3. 正常注册：复用同一个连接（RedisCache 负责读写，连接句柄负责 SCAN 扫描 Key）
            var redisMultiplexer = multiplexer;
            // 共享连接对外暴露：Redis 版限流中间件（RedisRateLimitMiddleware）复用同一连接，避免第二连接
            services.AddSingleton<IConnectionMultiplexer>(redisMultiplexer);
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = cacheSetting.RedisServer;
                options.InstanceName = instanceName;
                options.ConnectionMultiplexerFactory = () => Task.FromResult(redisMultiplexer);
            });

            services.AddSingleton<ICacheService>(sp => new RedisCacheService(
                sp.GetRequiredService<IDistributedCache>(),
                redisMultiplexer,
                instanceName,
                defaultExpiry,
                // 运行期 Redis 掉线时的兜底实现；未启用回退则传 null（故障直接抛出）
                cacheSetting.FallbackToInMemory ? new InMemoryCacheService() : null,
                sp.GetRequiredService<ILogger<RedisCacheService>>()));
        }
    }
}
