using Contracts;
using Contracts.Modules.Ai;
using Core.Exceptions;
using Core.Infrastructure.AI.Bailian;
using Domain.Dtos.Ai;
using Domain.Dtos.Config;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Services.Modules.Ai
{
    /// <summary>
    /// AI 能力服务实现：对接 .NET 官方 Microsoft.Extensions.AI 抽象（对话/文生图），做参数校验与 DTO 映射
    /// </summary>
    /// <remarks>
    /// [L0 系统管理服务]
    /// 1. 业务层只依赖官方抽象（IChatClient / IImageGenerator），不感知底层 Provider（百炼/Azure/Ollama 可切换）
    /// 2. 参数校验在业务边界完成；密钥/余额不足等底层异常原样抛出，由全局异常过滤器转可读错误
    /// 3. S-6 优雅降级：ApiKey 未配置时直接抛业务异常（400 明确提示），避免底层 500 与无效重试
    /// </remarks>
#pragma warning disable MEAI001 // IImageGenerator 为官方实验性契约，本项目已确认使用（见 AI 底座开发方案 §8）
    public class AiService(
        IChatClient chatClient,
        IImageGenerator imageGenerator,
        IConfigService configService,
        IOptions<BailianOptions> bailianOptions,
        ITextProvider textProvider,
        ILogger<AiService> logger) : IAiService
    {
        private readonly IChatClient _chatClient = chatClient;
        private readonly IImageGenerator _imageGenerator = imageGenerator;
        private readonly ILogger<AiService> _logger = logger;
        private readonly ITextProvider _textProvider = textProvider;
        private readonly IConfigService _configService = configService;
        private readonly BailianOptions _bailianOptions = bailianOptions.Value;

        /// <summary>
        /// 对话（非流式）：透传消息历史，返回助手回复
        /// </summary>
        public async Task<AiChatResponseDto> ChatAsync(AiChatRequestDto request, CancellationToken ct = default)
        {
            if (request.Messages == null || request.Messages.Count == 0)
            {
                throw new ResponseException(_textProvider.Get("Ai.Chat.MessagesRequired"));
            }

            EnsureAiConfigured();

            var messages = request.Messages.Select(message => new ChatMessage(
                ToChatRole(message.Role),
                message.Content ?? string.Empty)).ToList();

            var model = await ResolveChatModelAsync(request.Model);
            var chatOptions = new ChatOptions { ModelId = model };
            var response = await _chatClient.GetResponseAsync(messages, options: chatOptions, cancellationToken: ct);
            var content = response.Text;
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ResponseException(_textProvider.Get("Ai.Chat.EmptyResponse"));
            }

            return new AiChatResponseDto { Content = content };
        }

        /// <summary>
        /// 文生图：校验描述后调用官方文生图抽象，返回图片 URL
        /// </summary>
        public async Task<AiImageResponseDto> GenerateImageAsync(AiImageRequestDto request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                throw new ResponseException(_textProvider.Get("Ai.Image.PromptRequired"));
            }

            EnsureAiConfigured();

            // 生图模型：取数据库动态配置默认（AiConfig.ImageSettings.DefaultModel），请求级传 ModelId 覆盖
            var aiConfig = await _configService.GetAsync<AiConfig>();
            var imageModel = ResolveRequiredModel(aiConfig.ImageSettings.DefaultModel, "生图");
            var response = await _imageGenerator.GenerateImagesAsync(
                request.Prompt,
                options: new ImageGenerationOptions { ModelId = imageModel },
                cancellationToken: ct);

            // 官方契约内容项：远程托管走 UriContent（百炼返回 URL），二进制走 DataContent（data URI），两种都可直接展示
            var urls = new List<string>();
            foreach (var content in response.Contents)
            {
                var uri = content switch
                {
                    UriContent uriContent => uriContent.Uri?.ToString(),
                    DataContent dataContent => dataContent.Uri?.ToString(),
                    _ => null,
                };
                if (!string.IsNullOrWhiteSpace(uri))
                {
                    urls.Add(uri);
                }
            }

            _logger.LogInformation("AI 文生图完成，生成 {Count} 张图片", urls.Count);
            return new AiImageResponseDto { Urls = urls };
        }

        /// <summary>
        /// 解析本次聊天的模型：请求级 model 优先；缺省取数据库动态配置默认模型（AiConfig.ChatSettings.DefaultModel）；
        /// 开启 StrictModelCheck 时，model 不在白名单内直接拒绝
        /// </summary>
        /// <param name="requestModel">请求级模型参数（可空）</param>
        /// <returns>实际使用的模型名</returns>
        private async Task<string> ResolveChatModelAsync(string? requestModel)
        {
            var aiConfig = await _configService.GetAsync<AiConfig>();
            var defaultModel = ResolveRequiredModel(aiConfig.ChatSettings.DefaultModel, "聊天");

            var model = string.IsNullOrWhiteSpace(requestModel) ? defaultModel : requestModel;
            if (aiConfig?.StrictModelCheck == true
                && aiConfig.ChatSettings?.Models is { Count: > 0 }
                && !aiConfig.ChatSettings.Models.Contains(model, StringComparer.OrdinalIgnoreCase))
            {
                throw new ResponseException($"模型 {model} 不在可选白名单内（可在系统设置- AI 设置中调整）");
            }

            return model;
        }

        /// <summary>
        /// 消息角色映射：兼容调用方传入 system/user/assistant 字符串
        /// </summary>
        private static ChatRole ToChatRole(string? role)
        {
            return role switch
            {
                "system" => ChatRole.System,
                "assistant" => ChatRole.Assistant,
                _ => ChatRole.User,
            };
        }

        /// <summary>
        /// 解析模型名：动态配置（AiConfig）未配置时明确报错，不做任何硬编码兜底
        /// </summary>
        /// <param name="model">动态配置中的默认模型名</param>
        /// <param name="usage">用途（聊天/生图，用于报错提示）</param>
        /// <returns>模型名</returns>
        private static string ResolveRequiredModel(string? model, string usage)
            => string.IsNullOrWhiteSpace(model)
                ? throw new ResponseException($"AI {usage}模型未配置，请在系统设置中设置")
                : model;

        /// <summary>
        /// S-6 优雅降级：百炼 ApiKey 未配置时给出明确业务提示，避免调用真实 SDK 抛底层异常导致 500
        /// </summary>
        private void EnsureAiConfigured()
        {
            if (string.IsNullOrWhiteSpace(_bailianOptions.ApiKey))
            {
                throw new ResponseException(_textProvider.Get("Ai.Service.NotConfigured"));
            }
        }
    }
#pragma warning restore MEAI001
}
