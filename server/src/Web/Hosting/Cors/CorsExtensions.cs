namespace Web.Hosting.Cors
{
    /// <summary>
    /// CORS 跨域策略（精确白名单，禁止 AllowAnyOrigin）。
    /// <para>
    /// 语义：
    /// 1. 白名单来源读配置节 <c>Cors:AllowedOrigins</c>（分号/逗号分隔），与 ASP.NET Core 的主机过滤
    ///    <c>AllowedHosts</c> 解耦——后者负责 Host 头过滤，前者负责跨域放行，混用会互相误伤。
    /// 2. 禁止 <c>AllowAnyOrigin()</c>：与 <c>AllowCredentials()</c> 互斥（带凭据时浏览器会因 ACAO=* 拒绝），
    ///    且在 JWT 走请求头场景下等于向任意站点暴露受保护接口（OWASP A05 安全配置错误）。
    /// 3. 白名单缺失时快速失败（FastFail）而非静默放行，防止"忘配 = 全放行"的默认不安全态。
    /// </para>
    /// </summary>
    public static class CorsExtensions
    {
        /// <summary>
        /// CORS 白名单配置节键。
        /// </summary>
        public const string AllowedOriginsKey = "Cors:AllowedOrigins";

        /// <summary>
        /// 开发环境兜底来源（配置节为空且为 Development 时使用，方便本地联调）。
        /// </summary>
        private static readonly string[] DevFallbackOrigins =
        [
            "http://localhost:5173",
            "http://127.0.0.1:5173",
            "http://localhost:5200",
            "http://127.0.0.1:5200",
            "http://localhost:5184",
        ];

        public static IServiceCollection AddCorsModule(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
        {
            var allowedOrigins = configuration[AllowedOriginsKey]
                ?.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            // 配置缺失：开发环境回退本地来源（保证本地 5173→5200 联调开箱即用），其余环境 FastFail
            if (allowedOrigins is null || allowedOrigins.Length == 0)
            {
                if (environment.IsDevelopment())
                {
                    allowedOrigins = DevFallbackOrigins;
                }
                else
                {
                    throw new InvalidOperationException(
                        $"{AllowedOriginsKey} 未配置。CORS 必须显式声明白名单来源（分号/逗号分隔），"
                        + "禁止 AllowAnyOrigin 兜底，否则带凭据的跨域请求会被浏览器拦截。");
                }
            }

            services.AddCors(options =>
            {
                options.AddPolicy("cors", policy =>
                {
                    policy.WithOrigins(allowedOrigins);
                    policy.AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()
                        .WithExposedHeaders("content-disposition", "token-expired", "x-pagination");
                });
            });

            return services;
        }
    }
}
