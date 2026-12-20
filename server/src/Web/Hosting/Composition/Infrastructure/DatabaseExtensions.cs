using Core.Infrastructure.Security.DataScope;
using DataAccess.Database;
using DataAccess.Interceptors;
using DataAccess.Seeders;
using DataAccess.Seeders.Config;
using DataAccess.Seeders.System;

namespace Web.Hosting.Composition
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
            services.AddScoped<IDataSeeder, OrgSeeder>();      // Order: 1 (组织架构)
            services.AddScoped<IDataSeeder, SysUserSeeder>();     // Order: 3 (用户与角色 - 依赖组织)
            services.AddScoped<IDataSeeder, ConfigSeeder>();   // Order: 2 (系统参数)


            // 3. 菜单与权限 (Menus & Permissions)
            // Menuseeder 已被合并到 MenuSeeder，避免 ID 冲突
            services.AddScoped<IDataSeeder, MenuSeeder>();        // Order: 10 (后台菜单 - 包含全量菜单数据)

            // 4. 角色权限声明（admin 角色基线权限码，幂等）
            services.AddScoped<IDataSeeder, RoleClaimSeeder>();   // Order: 11 (admin 角色权限 Claims)

            // 4.1 审计只读演示账号权限（auditor 角色全菜单 View 权限，幂等；neatu.cn 演示站公开账号）
            services.AddScoped<IDataSeeder, AuditorRoleClaimSeeder>(); // Order: 12

            // 4.2 演示角色只读权限（demo 角色全菜单 View 权限，幂等；neatu.cn 开源演示站公开账号 demo/Demo!23）
            services.AddScoped<IDataSeeder, DemoRoleClaimSeeder>();     // Order: 13

            // 4.2 业务测试角色最小权限（Dev/Finance/Support/Sales 全菜单 View + Dev 少量编辑，幂等）
            services.AddScoped<IDataSeeder, BusinessRoleClaimSeeder>(); // Order: 13

            // 4.3 字典示例数据（类型/数据两级，幂等，Order: 14 在菜单/角色之后）
            services.AddScoped<IDataSeeder, DictSeeder>();

            // 4. 业务模块 (Business Modules)
            services.AddScoped<IDataSeeder, NotifyTemplatesSeeder>();

            // 5. 演示数据 (Demo Data - 仅开发环境)

            // 注册 EF Core 上下文 (Identity 和 业务共用)
            services.AddDbContext<AppDbContext>();

            return services;
        }
    }
}

