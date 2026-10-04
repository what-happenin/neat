using Contracts.Notification;
using Core.Abstractions.Auth;
using Core.Infrastructure.Auth;
using DataAccess.Repositories;
using System.Reflection;

namespace Web.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 注册项目服务 (替代 Autofac)
        /// </summary>
        /// <param name="services"></param>
        public static void AddProjectServices(this IServiceCollection services)
        {
            // 加载程序集
            var serviceAssembly = Assembly.Load("Services");
            var contractAssembly = Assembly.Load("Contracts");

            // 1. 注册所有以 Service 结尾的服务 (Transient)
            // 对应 Autofac: builder.RegisterAssemblyTypes(...).Where(...EndsWith("Service")).AsImplementedInterfaces().InstancePerDependency();
            var serviceTypes = serviceAssembly.GetTypes()
                .Where(static t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service"))
                .ToList();

            foreach (var type in serviceTypes)
            {
                var interfaces = type.GetInterfaces();
                foreach (var interfaceType in interfaces)
                {
                    // 排除系统接口如 IDisposable (虽然 DI 容器通常会处理，但显式注册业务接口更干净)
                    if (interfaceType.Namespace?.StartsWith("System") == true)
                    {
                        continue;
                    }

                    services.AddTransient(interfaceType, type);
                }
            }

            // 2. 注册 Notification Channels (Transient)
            // 对应 Autofac: builder.RegisterAssemblyTypes(...).Where(...INotificationChannel...).AsImplementedInterfaces().InstancePerDependency();
            var channelTypes = serviceAssembly.GetTypes()
                .Where(static t => t.IsClass && !t.IsAbstract && typeof(INotificationChannel).IsAssignableFrom(t))
                .ToList();

            foreach (var type in channelTypes)
            {
                services.AddTransient(typeof(INotificationChannel), type);
            }

            // 3. 显式注册 UserContext (Scoped)
            services.AddScoped<IUserContext, UserContext>();

            // 4. 显式注册 AuthenticationManager (Transient)
            services.AddTransient<Contracts.Identity.IAuthenticationManager, Services.Modules.Identity.AuthenticationManager>();

            // 5. 显式注册 UnitOfWork (Scoped)
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // 6. 显式注册 Generic Repository (Scoped)
            services.AddScoped<Repository>();
        }
    }
}
