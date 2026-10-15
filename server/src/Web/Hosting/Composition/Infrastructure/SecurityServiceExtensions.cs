using Core.Infrastructure.Security.Crypto;
using Core.Infrastructure.Security.Hash;
using Web.Hosting.OpenApi;

namespace Web.Hosting.Composition
{
    public static class SecurityServiceExtensions
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services)
        {
            services.AddSingleton<ISignatureService, Sha256WithRsaSignatureService>();
            services.AddSingleton<IEncryptionService, AesGcmEncryptionService>();
            services.AddSingleton<IMd5HashingService, Md5HashingService>();

            // 开放平台 AppSecret 加密保护器（密钥来自环境变量 Security:OpenApiSecretEncryptionKey）
            services.AddSingleton<OpenApiSecretProtector>();

            // V3 签名防重放 nonce 存储：Memory（默认，单实例）/ Redis（多实例），由配置 Security:OpenApi:NonceStore 切换
            services.AddSingleton<INonceStore>(sp =>
            {
                var configuration = sp.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();
                var store = configuration["Security:OpenApi:NonceStore"] ?? "Memory";
                return store.Equals("Redis", StringComparison.OrdinalIgnoreCase)
                    ? new RedisNonceStore(sp.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>())
                    : new MemoryNonceStore();
            });

            return services;
        }
    }
}
