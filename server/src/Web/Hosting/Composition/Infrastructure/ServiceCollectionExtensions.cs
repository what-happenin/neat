using Contracts.Modules.Auth;
using Contracts.Modules.Notification;
using Contracts.Modules.OAuth;
using Core.Infrastructure.Security.Context;
using Core.Infrastructure.Sms;
using DataAccess.Repositories;
using Services.Foundation.Security;
using System.Reflection;

namespace Web.Hosting.Composition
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

            // 2.1 注册第三方登录处理器（IOAuthLoginHandler：适配类名不以 Service 结尾，需单独扫描）
            var handlerTypes = serviceAssembly.GetTypes()
                .Where(static t => t.IsClass && !t.IsAbstract
                                   && typeof(IOAuthLoginHandler).IsAssignableFrom(t)
                                   && !t.Name.EndsWith("Service"));

            foreach (var type in handlerTypes)
            {
                services.AddTransient(typeof(IOAuthLoginHandler), type);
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

            // 4. 显式注册 UserContext (Scoped)
            services.AddScoped<IUserContext, UserContext>();

            // 5. 显式注册 UnitOfWork (Scoped)
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // 6. 显式注册 Generic Repository (Scoped)
            services.AddScoped<Repository>();

            // 7. 显式注册密码复杂度校验器
            // 类名不以 "Service" 结尾，不参与上面的反射批量注册（保留策略对象的独立命名）
            services.AddTransient<IPasswordComplexityValidator, PasswordComplexityValidator>();

            // 8. 显式注册短信发送器（统一通知契约 SendSmsAsync 的底层提供方；
            //    类名不以 "Service" 结尾，不参与反射批量注册）
            services.AddTransient<ISmsSender, AliyunSmsSender>();
        }
    }
}
