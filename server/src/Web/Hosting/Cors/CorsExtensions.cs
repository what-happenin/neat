namespace Web.Hosting.Cors
{
    public static class CorsExtensions
    {
        /// <summary>
        /// 注册跨域策略。
        /// <para>
        /// 注意：<c>WithOrigins</c> 与 <c>AllowAnyOrigin</c> 互斥——同时调用会让策略失效（请求不带 ACAO 头），
        /// 因此这里按配置分支：<c>AllowedHosts=*</c> 且非生产环境时放开任意来源（便于本地 5173 → 5200 直连联调），
        /// 其它情况严格按来源白名单。生产环境的 JWT 走请求头认证，但默认仍保持白名单语义不变。
        /// </para>
        /// </summary>
        public static IServiceCollection AddCorsModule(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
        {
            var allowedHosts = configuration["AllowedHosts"] ?? string.Empty;
            var allowAnyOrigin = allowedHosts.Trim() == "*" && !environment.IsProduction();

            services.AddCors(options =>
            {
                options.AddPolicy("cors", policy =>
                {
                    if (allowAnyOrigin)
                    {
                        policy.AllowAnyOrigin();
                    }
                    else
                    {
                        var origins = allowedHosts
                            .Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Where(x => x != "*")
                            .ToArray();
                        if (origins.Length > 0)
                        {
                            policy.WithOrigins(origins);
                        }
                    }

                    policy.AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithExposedHeaders("content-disposition", "token-expired", "x-pagination");
                });
            });

            return services;
        }
    }
}
