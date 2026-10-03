using Services.Shared.BackgroundJobs.Jobs.DataOrg;
using Services.Modules.DataOrg.SmartRefine.Processors;
using Services.Modules.DataOrg.SmartRefine.Processors.Llm;
using Services.Modules.DataOrg.SmartRefine.Loaders;
using Services.Modules.DataOrg.SmartRefine.Orchestrators;
using Services.Modules.DataOrg.SmartRefine.Analyzers;
using Services.Modules.DataOrg.SmartRefine.Abstractions;

namespace Web.Extensions
{
    public static class DataOrgExtensions
    {
        public static IServiceCollection AddDataOrgModule(this IServiceCollection services)
        {
            // 注册抽象层 (Abstractions)
            services.AddScoped<IPromptBuilder, DefaultPromptBuilder>();
            services.AddScoped<IRefineResultParser, JsonResponseParser>();

            // 注册处理器策略 (Processors)
            // 将它们注册为具体类型，以便可以通过具体类型注入到 SmartRefineService 中
            // 如果使用工厂模式，也可以注册为 IEnumerable<IRefineProcessor>
            services.AddScoped<LlmRefineProcessor>();
            services.AddScoped<RuleRefineProcessor>();

            // 注册加载器 (Loaders)
            services.AddScoped<SourceDataLoader>();

            // 注册编排器 (Orchestrators)
            services.AddScoped<RefineJobOrchestrator>();

            // 注册分析器 (Analyzers)
            services.AddScoped<TemplateAnalyzer>();

            // 注册后台任务 (Background Jobs)
            // Hangfire 会为每次任务执行创建一个 Scope，因此使用 Scoped 或 Transient 都可以
            services.AddTransient<SmartRefineJob>();

            return services;
        }
    }
}
