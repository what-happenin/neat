using Core.Enums;
using Core.Infrastructure.Security.DataScope;
using DataAccess.Database;
using DataAccess.Interceptors;
using DataAccess.Seeders;
using DataAccess.Seeders.Config;
using DataAccess.Seeders.System;
using DataAccess.Seeders.Member;
using DataAccess.Seeders.Content;
using DataAccess.Seeders.Demo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Web.Extensions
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

            // 注册数据种子服务 (Register Data Seeders)
            // 注意: Order 属性决定了执行顺序 (Order determines execution sequence)
            
            // 1. 基础配置与系统架构 (Basic Config & System Arch)
            services.AddScoped<IDataSeeder, SysOrgSeeder>();      // Order: 1 (组织架构)
            services.AddScoped<IDataSeeder, SysUserSeeder>();     // Order: 3 (用户与角色 - 依赖组织)
            services.AddScoped<IDataSeeder, SysConfigSeeder>();   // Order: 2 (系统参数)
            
            // 2. 站点与栏目 (Sites & Channels)
            services.AddScoped<IDataSeeder, SitesSeeder>();
            services.AddScoped<IDataSeeder, SiteChannelsSeeder>();
            services.AddScoped<IDataSeeder, SiteMenusSeeder>();
            
            // 3. 菜单与权限 (Menus & Permissions)
            // ManagerMenuSeeder 已被合并到 MenuSeeder，避免 ID 冲突
            services.AddScoped<IDataSeeder, MenuSeeder>();        // Order: 10 (后台菜单 - 包含全量菜单数据)
            
            // 4. 业务模块 (Business Modules)
            services.AddScoped<IDataSeeder, PaymentsSeeder>();
            services.AddScoped<IDataSeeder, NotifyTemplatesSeeder>();
            services.AddScoped<IDataSeeder, MemberGroupSeeder>();
            services.AddScoped<IDataSeeder, ArticleSeeder>();
            services.AddScoped<IDataSeeder, ApplySeeder>();
            
            // 5. 演示数据 (Demo Data - 仅开发环境)
            services.AddScoped<IDataSeeder, DemoDataSeeder>();

            // 禁止迁移创建外键：以工程法覆盖默认 SqlServer Migrations SQL 生成器
            services.Replace(ServiceDescriptor.Singleton<IMigrationsSqlGenerator, DataAccess.Database.MigrationsSqlGenerator>());

            // 注册 EF Core 上下文 (Identity 和 业务共用)
            services.AddDbContext<AppDbContext>();

            return services;
        }
    }
}
