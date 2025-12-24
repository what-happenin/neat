using Common.Infrastructure.Security.Crypto;
using Common.Infrastructure.Security.Hash;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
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
