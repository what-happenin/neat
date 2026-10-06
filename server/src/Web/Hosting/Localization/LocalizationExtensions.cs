using Server.Core.Infrastructure.Localization.Abstractions;
using Server.Core.Infrastructure.Localization.Implementations;

namespace Web.Hosting.Localization
{
    public static class LocalizationExtensions
    {
        public static IServiceCollection AddCustomLocalization(this IServiceCollection services, IWebHostEnvironment env)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ILanguageContext, HttpLanguageContext>();
            services.AddScoped<ITextProvider>(sp =>
            {
                var rootPath = Path.Combine(env.ContentRootPath, "..");
                return new JsonTextProvider(
                    sp.GetRequiredService<ILanguageContext>(),
                    rootPath
                );
            });

            return services;
        }
    }
}
