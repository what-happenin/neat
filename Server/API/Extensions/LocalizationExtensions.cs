using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Server.Common.Infrastructure.Localization.Abstractions;
using Server.Common.Infrastructure.Localization.Implementations;
using System.IO;

namespace API.Extensions
{
    public static class LocalizationExtensions
    {
        public static IServiceCollection AddCustomLocalization(this IServiceCollection services, IWebHostEnvironment env)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ILanguageContext, HttpLanguageContext>();
            services.AddScoped<ITextProvider>(sp => 
            {
                 // Point to Server root. env.ContentRootPath is .../Server/API (usually)
                 // But wait, if I run from Server/API, ContentRootPath is API.
                 // My resources are in Server/Common/Infrastructure/Localization/Resources
                 // So path is ../Common/Infrastructure/Localization/Resources relative to API.
                 
                 // Let's verify ContentRootPath. If running in VS/Docker, it might be the project folder.
                 // Assuming standard structure:
                 // Server/API (project)
                 // Server/Common (project)
                 // If I run API, I am in API folder. ../Common works.
                 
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
