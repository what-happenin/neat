using Core.Infrastructure.Security.DataScope;
using DataAccess.Database;
using DataAccess.Interceptors;
using DataAccess.Seeders;
using DataAccess.Seeders.Config;
using DataAccess.Seeders.System;
#region (Member)
using DataAccess.Seeders.Member;
#endregion
#region (Article)
using DataAccess.Seeders.Content;
#endregion
using DataAccess.Seeders.Demo;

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

            // 注册审计拦截器
            services.AddSingleton<AuditInterceptor>();

            // 注册数据种子服务 (Register Data Seeders)
            // 注意: Order 属性决定了执行顺序 (Order determines execution sequence)

            // 1. 基础配置与系统架构 (Basic Config & System Arch)
            services.AddScoped<IDataSeeder, SysOrgSeeder>();      // Order: 1 (组织架构)
            services.AddScoped<IDataSeeder, SysUserSeeder>();     // Order: 3 (用户与角色 - 依赖组织)
            services.AddScoped<IDataSeeder, SysConfigSeeder>();   // Order: 2 (系统参数)

            #region (Site)
            // 2. 站点与栏目 (Sites & Channels)
            services.AddScoped<IDataSeeder, SitesSeeder>();
            services.AddScoped<IDataSeeder, SiteChannelsSeeder>();
            services.AddScoped<IDataSeeder, SiteMenusSeeder>();
            #endregion

            // 3. 菜单与权限 (Menus & Permissions)
            // ManagerMenuSeeder 已被合并到 MenuSeeder，避免 ID 冲突
            services.AddScoped<IDataSeeder, MenuSeeder>();        // Order: 10 (后台菜单 - 包含全量菜单数据)

            // 4. 业务模块 (Business Modules)
            #region (Payment)
            services.AddScoped<IDataSeeder, PaymentsSeeder>();
            #endregion
            services.AddScoped<IDataSeeder, NotifyTemplatesSeeder>();
            #region (Member)
            services.AddScoped<IDataSeeder, MemberGroupSeeder>();
            #endregion
            #region (Article)
            services.AddScoped<IDataSeeder, ArticleSeeder>();
            #endregion
            #region (Apply)
            services.AddScoped<IDataSeeder, ApplySeeder>();
            #endregion

            // 5. 演示数据 (Demo Data - 仅开发环境)
            services.AddScoped<IDataSeeder, DemoDataSeeder>();

            // 注册 EF Core 上下文 (Identity 和 业务共用)
            services.AddDbContext<AppDbContext>();

            return services;
        }
    }
}
