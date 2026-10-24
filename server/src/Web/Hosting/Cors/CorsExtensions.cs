namespace Web.Hosting.Cors
{
    public static class CorsExtensions
    {
        public static IServiceCollection AddCorsModule(this IServiceCollection services, IConfiguration configuration)
        {
            //配置跨域处理，允许配置文件AllowedHosts节点的值
            services.AddCors(options =>
            {
                options.AddPolicy("cors", options =>
                    options.WithOrigins(configuration["AllowedHosts"] ?? string.Empty)
                    .AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()
                    .WithExposedHeaders("content-disposition", "token-expired", "x-pagination"));
            });

            return services;
        }
    }
}
