using Autofac;
using Contracts;
using Services.System;
using System.Reflection;

namespace Web.Extensions
{
    [Obsolete("项目规模较小，暂时不需要使用 Autofac，改用原生 DI (ServiceCollectionExtensions.cs)")]
    public static class AutofacExtensions
    {
        // 项目规模较小，暂时不需要使用 Autofac，改用原生 DI (ServiceCollectionExtensions.cs)
        public static void ConfigureAutofacModule(this ContainerBuilder builder)
        {
            /*
            //自动注册服务及允许AOP拦截
            Assembly service = Assembly.Load("Services");
            Assembly iservice = Assembly.Load("Contracts");
            //类名以service结尾，且类型不能是抽象的
            builder.RegisterAssemblyTypes(service, iservice)
                .Where(t => (t.FullName != null && t.FullName.EndsWith("Service")) && !t.IsAbstract)
                .AsImplementedInterfaces()
                .InstancePerDependency(); //生命周期

            // 注册 Notification Channels
            builder.RegisterAssemblyTypes(service)
                .Where(t => t.GetInterfaces().Any(i => i.Name == "INotificationChannel") && !t.IsAbstract)
                .AsImplementedInterfaces()
                .InstancePerDependency();

            // 显式注册未以 "Service" 结尾但需要用到的服务 //TODO： 后续DataPermissionGuard改成以Service结尾的类
            builder.RegisterType<DataPermissionGuard>()
                   .As<IDataPermissionGuard>()
                   .InstancePerLifetimeScope();
            */
        }
    }
}
