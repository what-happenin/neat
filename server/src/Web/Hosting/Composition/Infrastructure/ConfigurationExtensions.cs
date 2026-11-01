using Core.Options;

namespace Web.Hosting.Composition
{
    public static class ConfigurationExtensions
    {
        /// <summary>
        /// 添加本地配置文件支持
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static WebApplicationBuilder AddLocalConfiguration(this WebApplicationBuilder builder)
        {
            // 加载本地配置文件 (如果存在)
            // 该文件通常用于存储本地开发环境的敏感配置或覆盖默认配置，不应提交到 Git
            builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

            return builder;
        }

        /// <summary>
        /// 注册强类型配置选项
        /// </summary>
        public static IServiceCollection AddConfigurationOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AliyunOptions>(configuration.GetSection(AliyunOptions.SectionName));
            services.Configure<TencentOptions>(configuration.GetSection(TencentOptions.SectionName));
            services.Configure<IdentitySettingsOptions>(configuration.GetSection(IdentitySettingsOptions.SectionName));
            services.Configure<CacheSettingsOptions>(configuration.GetSection(CacheSettingsOptions.SectionName));
            services.Configure<EventBusSettingsOptions>(configuration.GetSection(EventBusSettingsOptions.SectionName));
            services.Configure<LocalizationOptions>(configuration.GetSection(LocalizationOptions.SectionName));

            return services;
        }
    }
}
