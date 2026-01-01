using Microsoft.Extensions.DependencyInjection;
using Services.BackgroundJobs.Jobs.DataOrg;
using Services.DataOrg.SmartRefine.Processors;

namespace API.Extensions
{
    public static class DataOrgExtensions
    {
        public static IServiceCollection AddDataOrgModule(this IServiceCollection services)
        {
            // Register Processors (Strategies)
            // We register them as self so they can be injected into SmartRefineService by concrete type
            // Or we could register as IEnumerable<IRefineProcessor> if we used a factory
            services.AddScoped<LlmRefineProcessor>();
            services.AddScoped<RuleRefineProcessor>();

            // Register Background Jobs
            // Hangfire creates a scope for each job execution, so Scoped or Transient is fine.
            services.AddTransient<SmartRefineJob>();

            return services;
        }
    }
}
