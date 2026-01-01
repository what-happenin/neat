using Common.Enums;
using Common.Infrastructure.Security.DataScope;
using DBFactory.Database;
using DBFactory.Interceptors;
using DBFactory.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace API.Extensions
{
    public static class DatabaseExtensions
    {
        public static IServiceCollection AddDatabaseModule(this IServiceCollection services, IConfiguration configuration)
        {
            // 绑定数据库配置到强类型对象
            services.Configure<DbContextOption>(configuration.GetSection("ConnectionStrings"));

            // 注册 Ambient 数据权限上下文访问器 (用于无 HttpContext 场景)
            services.AddSingleton<IDataScopeContextAccessor, DataScopeContextAccessor>();

            // 注册数据库连接服务工厂
            services.AddTransient<IDbContextFactory, DbContextFactory>();

            // 注册审计拦截器
            services.AddSingleton<AuditInterceptor>();

            // 注册数据种子服务
            services.AddScoped<IDataSeeder, JsonDataSeeder>();
            services.AddScoped<IDataSeeder, MenuSeeder>();
            services.AddScoped<IDataSeeder, DemoDataSeeder>();
            services.AddScoped<IDataSeeder, ArticleSeeder>();
            services.AddScoped<IDataSeeder, ApplySeeder>();

            // 禁止迁移创建外键：以工程法覆盖默认 SqlServer Migrations SQL 生成器
            services.Replace(ServiceDescriptor.Singleton<IMigrationsSqlGenerator, DBFactory.Database.MigrationsSqlGenerator>());

            // 注册 EF Core 上下文 (Identity 和 业务共用)
            services.AddDbContext<AppDbContext>();

            return services;
        }
    }
}
