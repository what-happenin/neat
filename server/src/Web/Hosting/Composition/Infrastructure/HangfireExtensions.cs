using Web.Filters;
using Core.Infrastructure.BackgroundJobs;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.Extensions.Options;
using Services.Platform.BackgroundJobs.Jobs.OnDemand.System;
using Services.Platform.BackgroundJobs.Jobs.Recurring.System;
using Services.Platform.BackgroundJobs.Scheduling;

namespace Web.Hosting.Composition
{
    public static class HangfireExtensions
    {
        public static IServiceCollection AddHangfireModule(this IServiceCollection services, IConfiguration configuration)
        {
            // Hangfire 定时任务注册：使用与业务相同的 DefaultConnection（无需单独数据库）
            services.AddHangfire(cfg =>
            {
                cfg.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                   .UseSimpleAssemblyNameTypeSerializer()
                   .UseRecommendedSerializerSettings()
                   .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection"), new SqlServerStorageOptions
                   {
                       QueuePollInterval = TimeSpan.FromSeconds(15),
                       SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                       CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                       UseRecommendedIsolationLevel = true,
                       //UsePageLocksOnDequeue = true,
                       DisableGlobalLocks = true
                   });
            });

            // 启动 Hangfire Server（可按需配置队列与并发工作线程数）
            services.AddHangfireServer(options =>
            {
                options.WorkerCount = Environment.ProcessorCount;
                options.Queues = new[] { "default" };
            });

            // 周期任务配置从 appsettings.json 的 RecurringJobs 节点读取（Id/Cron/Enabled/Args）
            services.Configure<RecurringJobsOptions>(configuration.GetSection(RecurringJobsOptions.SectionName));

            // 周期任务类注册进 DI，供 Hangfire 作业激活器解析构造函数依赖
            services.AddTransient<CleanupLogsJob>();
            services.AddTransient<CleanupExpiredRefreshTokensJob>();

            // 一次性后台作业（行政区划文件导入）
            services.AddTransient<AreaImportJob>();

            return services;
        }

        public static IApplicationBuilder UseHangfireModule(this IApplicationBuilder app, IConfiguration configuration, IWebHostEnvironment environment)
        {
            // 挂载 Hangfire Dashboard（JWT 鉴权 + 仅 SuperAdmin 放行），路径：/admin/hangfire
            app.UseHangfireDashboard("/admin/hangfire", new DashboardOptions
            {
                Authorization = new[] { new HangfireDashboardAuthorizationFilter(configuration, environment) }
            });

            // 注册 Hangfire 全局过滤器：后台作业统一注入数据权限作用域（Bypass 行级过滤）
            GlobalJobFilters.Filters.Add(new BackgroundDataScopeFilter(app.ApplicationServices));

            // 注册全局异常日志过滤器 (替代 SafeJobRunner)
            GlobalJobFilters.Filters.Add(new LogFailureFilter(app.ApplicationServices.GetRequiredService<ILogger<LogFailureFilter>>()));

            // 应用启动时按 RecurringJobs 配置注册周期性任务（调整周期/开关改配置即可）
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var recurring = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
                var options = scope.ServiceProvider.GetRequiredService<IOptions<RecurringJobsOptions>>().Value;
                var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("HangfireJobRegistrar");
                HangfireJobRegistrar.RegisterRecurringJobs(recurring, options, logger);
            }

            return app;
        }
    }
}
