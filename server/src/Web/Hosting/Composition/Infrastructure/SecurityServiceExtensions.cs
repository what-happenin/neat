using Core.Infrastructure.Security;
using Core.Infrastructure.Security.Crypto;
using Core.Infrastructure.Security.Hash;
using Web.Hosting.OpenApi;

namespace Web.Hosting.Composition
{
    public static class SecurityServiceExtensions
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services)
        {
            // 时间抽象统一注入 TimeProvider.System（服务层经构造函数依赖注入，便于测试用 FakeTimeProvider 快进）
            services.AddSingleton(TimeProvider.System);

            services.AddSingleton<ISignatureService, Sha256WithRsaSignatureService>();
            services.AddSingleton<IEncryptionService, AesGcmEncryptionService>();
            services.AddSingleton<IMd5HashingService, Md5HashingService>();

            // 安全远程抓取（FR-5 SSRF 防护：解析后固定已验证 IP 建连 + 禁重定向）
            services.AddSingleton<SafeRemoteFetchService>();

            // 开放平台 AppSecret 加密保护器（密钥来自环境变量 Security:OpenApiSecretEncryptionKey）
            services.AddSingleton<OpenApiSecretProtector>();

            // V3 签名防重放 nonce 存储：跟随统一后端开关 CacheSettings:Provider（Redis → RedisNonceStore，其余 → MemoryNonceStore）。
            // 不再提供独立键 Security:OpenApi:NonceStore，避免多开关组合出错。
            services.AddSingleton<INonceStore>(sp =>
            {
                var configuration = sp.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
                var provider = configuration["CacheSettings:Provider"] ?? "InMemory";
                return provider.Equals("Redis", StringComparison.OrdinalIgnoreCase)
                    ? new RedisNonceStore(sp.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>())
                    : new MemoryNonceStore();
            });

            return services;
        }
    }
}
