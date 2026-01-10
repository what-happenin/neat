namespace API.Extensions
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
    }
}
