using API.Middlewares;
using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace API.Extensions
{
    /// <summary>
    /// 实时服务扩展类，用于简化服务注册和中间件配置
    /// </summary>
    public static class RealtimeExtensions
    {
        /// <summary>
        /// 注册实时服务相关依赖
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddRealtimeServices(this IServiceCollection services)
        {
            // 注册 SSE 通道为单例模式，确保所有请求共享同一个连接池
            services.AddSingleton<IRealtimeChannel, SseChannel>();
            
            // 注册连接限制器为单例模式
            services.AddSingleton<IConnectionLimiter, SseConnectionLimiter>();

            // 注册实时服务为作用域模式
            services.AddScoped<IRealtimeService, RealtimeService>();
            
            return services;
        }

        /// <summary>
        /// 启用实时服务中间件
        /// </summary>
        /// <param name="app">应用构建器</param>
        /// <returns>应用构建器</returns>
        public static IApplicationBuilder UseRealtime(this IApplicationBuilder app)
        {
            // 添加 SSE 处理中间件
            app.UseMiddleware<RealtimeMiddleware>();
            return app;
        }
    }
}
