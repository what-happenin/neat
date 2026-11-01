using Core.Infrastructure.AI.Bailian;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;
using System.ClientModel;

namespace Web.Hosting.Composition
{
    public static class AiExtensions
    {
        public static IServiceCollection AddAiModule(this IServiceCollection services, IConfiguration configuration)
        {
            // ChatClient 构造占位模型（仅满足 SDK 形状要求，从不真正生效——每次请求的模型都由 ChatOptions.ModelId 覆盖）
            const string ModelPlaceholder = "unused";

            // 绑定百炼配置 (优先 Aliyun:Bailian，兼容 Bailian)
            var bailianSection = configuration.GetSection("Aliyun:Bailian");
            if (!bailianSection.Exists())
            {
                bailianSection = configuration.GetSection("Bailian");
            }
            services.Configure<BailianOptions>(bailianSection);

            // 对话：官方 Microsoft.Extensions.AI（IChatClient）+ OpenAI SDK 指向百炼兼容端点。
            // 换 Provider（Azure/Ollama 等 OpenAI 兼容服务）只需改端点与密钥，业务代码零改动。
#pragma warning disable MEAI001 // IImageGenerator 为官方实验性契约，本项目已确认使用（见 AI 底座开发方案 §8）
            services.AddSingleton<IChatClient>(static sp =>
            {
                var options = sp.GetRequiredService<IOptions<BailianOptions>>().Value;
                var baseUrl = string.IsNullOrWhiteSpace(options.BaseUrl)
                    ? "https://dashscope.aliyuncs.com"
                    : options.BaseUrl.TrimEnd('/');
                var endpoint = baseUrl.Contains("compatible-mode", StringComparison.OrdinalIgnoreCase)
                    ? new Uri(baseUrl)
                    : new Uri($"{baseUrl}/compatible-mode/v1");

                // ChatClient 构造必须指定模型，此处为 SDK 形状限制的固定占位（不读任何静态模型配置）；
                // 实际生效模型每次由 AiService 经 ChatOptions.ModelId 覆盖（默认取数据库动态配置 AiConfig.ChatSettings.DefaultModel，请求级 request.Model 优先）
                var openAiClient = new OpenAIClient(new ApiKeyCredential(options.ApiKey ?? string.Empty), new OpenAIClientOptions { Endpoint = endpoint });
                return openAiClient.GetChatClient(ModelPlaceholder).AsIChatClient();
            });

            // 文生图：官方 IImageGenerator 契约 + 百炼任务式实现（DashScope 无 OpenAI images 同步端点，需自研适配）
            services.AddHttpClient<BailianImageGenerator>()
                .ConfigureHttpClient(static (sp, client) =>
                {
                    // HttpClient 超时在 BailianImageGenerator 构造函数中设置
                    client.Timeout = TimeSpan.FromMinutes(5);
                });
            services.AddScoped<IImageGenerator>(static sp =>
                sp.GetRequiredService<BailianImageGenerator>());
#pragma warning restore MEAI001

            return services;
        }
    }
}
