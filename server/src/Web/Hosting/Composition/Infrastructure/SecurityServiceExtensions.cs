using Core.Infrastructure.Security.Crypto;
using Core.Infrastructure.Security.Hash;

namespace Web.Hosting.Composition
{
    public static class SecurityServiceExtensions
    {
        public static IServiceCollection AddSecurityServices(this IServiceCollection services)
        {
            services.AddSingleton<ISignatureService, Sha256WithRsaSignatureService>();
            services.AddSingleton<IEncryptionService, AesGcmEncryptionService>();
            services.AddSingleton<IMd5HashingService, Md5HashingService>();

            return services;
        }
    }
}
