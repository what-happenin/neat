using Common.Infrastructure.AI.Abstractions.Chat;
using Common.Infrastructure.AI.Bailian;

namespace API.Extensions
{
    public static class AiExtensions
    {
        public static IServiceCollection AddAiModule(this IServiceCollection services, IConfiguration configuration)
        {
            // 绑定百炼配置 (优先 Aliyun:Bailian，兼容 Bailian)
            var bailianSection = configuration.GetSection("Aliyun:Bailian");
            if (!bailianSection.Exists())
            {
                bailianSection = configuration.GetSection("Bailian");
            }
            services.Configure<BailianOptions>(bailianSection);

            // 注册百炼客户端（Typed HttpClient 模式）
            services.AddHttpClient<BailianClient>()
                .ConfigureHttpClient((sp, client) =>
                {
                    // HttpClient 超时配置在 BailianClient 构造函数中设置
                    client.Timeout = TimeSpan.FromHours(1);
                });

            // 注册接口映射
            services.AddScoped<IBailianClient>(sp =>
                sp.GetRequiredService<BailianClient>());

            // 注册通用聊天接口映射
            // 注意：BailianClient 通过 AddHttpClient 注册为 Transient，
            // 这里 AddScoped 工厂会创建一个实例并在当前 Scope 内缓存，
            // 确保同一请求内多次注入 IChatClient 获取的是同一个实例。
            services.AddScoped<IChatClient>(sp =>
                sp.GetRequiredService<BailianClient>());

            return services;
        }
    }
}
