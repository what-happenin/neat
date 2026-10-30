using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Core.Infrastructure.AI.Bailian
{
    /// <summary>
    /// 阿里云百炼文生图实现：以官方 <see cref="IImageGenerator"/> 为契约，按模型适配两类接口
    /// </summary>
    /// <remarks>
    /// 官方文档（2026-10 更新）：https://www.alibabacloud.com/help/en/model-studio/qwen-image-api
    /// 1. qwen-image 系列：POST {Host}/api/v1/services/aigc/multimodal-generation/generation，
    ///    input 为 messages（单轮 {role:user, content:[{text}]}），推荐同步返回
    ///    output.choices[0].message.content[0].image（URL 24 小时内有效）
    /// 2. wan 新一代（wan2/wan3/wanx2/flux）：同 multimodal 端点，但 input 为 prompt
    /// 3. 早期模型（wanx-v1）：POST .../text2image/image-synthesis，任务式（提交 task_id → 轮询 results[].url）
    /// 域名：官方推荐 {WorkspaceId}.{region}.maas.aliyuncs.com（北京/新加坡密钥分区，不可混用）；
    /// 兼容地 dashscope.aliyuncs.com 亦可路由（本项目当前用其兜底）。
    /// 密钥与对话能力共用 Aliyun:Bailian 配置（ApiKey/BaseUrl/ImageModel）。
    /// </remarks>
#pragma warning disable MEAI001 // IImageGenerator 为官方实验性契约（评估中），本项目已确认使用并将其作为文生图统一抽象
    public class BailianImageGenerator : IImageGenerator
    {
        /// <summary>
        /// 提交文生图任务端点路径（旧接口：wanx-v1 等早期绘图模型）
        /// </summary>
        private const string SubmitPath = "/api/v1/services/aigc/text2image/image-synthesis";

        /// <summary>
        /// 新一代文生图任务端点（qwen-image / wan2+/wan3+/wanx2+/flux 系列模型）
        /// </summary>
        private const string SubmitMultimodalPath = "/api/v1/services/aigc/multimodal-generation/generation";

        /// <summary>
        /// 任务状态查询端点路径前缀（后接 task_id）
        /// </summary>
        private const string TaskQueryPath = "/api/v1/tasks/";

        /// <summary>
        /// 默认模型（通义万相早期绘图模型，走 text2image）
        /// </summary>
        private const string DefaultModel = "wanx-v1";

        /// <summary>
        /// 默认图片尺寸（百炼使用 * 分隔）
        /// </summary>
        private const string DefaultSize = "1024*1024";

        /// <summary>
        /// 轮询间隔
        /// </summary>
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

        /// <summary>
        /// 轮询超时（超时抛异常，避免长期占线）
        /// </summary>
        private static readonly TimeSpan PollTimeout = TimeSpan.FromSeconds(60);

        /// <summary>
        /// 异常信息中携带的响应体最大长度（避免刷屏）
        /// </summary>
        private const int BodyPreviewLimit = 500;

        private readonly HttpClient _httpClient;
        private readonly ILogger<BailianImageGenerator> _logger;
        private readonly string _baseUrl;
        private readonly string _apiKey;
        private readonly string _model;

        public BailianImageGenerator(
            HttpClient httpClient,
            IOptions<BailianOptions> options,
            ILogger<BailianImageGenerator> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            var opt = options?.Value ?? new BailianOptions();
            _baseUrl = string.IsNullOrWhiteSpace(opt.BaseUrl) ? "https://dashscope.aliyuncs.com" : opt.BaseUrl.TrimEnd('/');
            _apiKey = opt.ApiKey ?? string.Empty;
            // 文生图模型：优先 ImageModel（独立配置键），兜底默认绘图模型 wanx-v1；
            // 不复用 DefaultModel——该键是对话模型（如 qwen3.8-flash），不支持文生图
            _model = string.IsNullOrWhiteSpace(opt.ImageModel) ? DefaultModel : opt.ImageModel;
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }

        /// <summary>
        /// 文生图：按模型构造请求（qwen-image→messages / 其它→prompt），
        /// 优先解析同步返回的图片 URL，缺 task_id 时任务式轮询
        /// </summary>
        public async Task<ImageGenerationResponse> GenerateAsync(
            ImageGenerationRequest request,
            ImageGenerationOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            // qwen-image 用多模态消息；wan 系列与旧 wanx-v1 用 prompt
            var inputObj = IsQwenImage(_model)
                ? (object)new
                {
                    messages = new[]
                    {
                        new
                        {
                            role = "user",
                            content = new[] { new { text = request.Prompt } },
                        },
                    },
                }
                : new { prompt = request.Prompt };

            var crossSize = ConvertSize(options?.ImageSize?.ToString());
            var submit = await SendAsync(HttpMethod.Post, ResolveSubmitPath(_model), new
            {
                model = _model,
                input = inputObj,
                parameters = new
                {
                    size = string.IsNullOrWhiteSpace(crossSize) ? DefaultSize : crossSize,
                    n = options?.Count > 0 ? options.Count : 1,
                },
            }, cancellationToken);

            // 同步模式：提交即返回图片
            var urls = ExtractUrls(submit);

            // 任务模式：提交仅返回 task_id，需轮询
            var taskId = submit["output"]?["task_id"]?.ToString();
            if (urls.Count == 0 && !string.IsNullOrWhiteSpace(taskId))
            {
                urls = await PollTaskAsync(taskId, cancellationToken);
            }

            if (urls.Count == 0)
            {
                throw new HttpRequestException($"百炼文生图响应中未取到图片：{Truncate(submit.ToString(Formatting.None))}");
            }

            var contents = urls.Select(static url => (AIContent)new UriContent(new Uri(url), "image/png")).ToList();
            return new ImageGenerationResponse(contents);
        }

        /// <summary>
        /// 按契约返回自身（当前生成器未包装其它服务）
        /// </summary>
        public object? GetService(Type serviceType, object? serviceKey = null)
            => serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

        /// <summary>
        /// 释放资源：HttpClient 由 DI 容器管理，此处无额外资源
        /// </summary>
        public void Dispose()
        {
        }

        /// <summary>
        /// 轮询任务状态直到 SUCCEEDED，返回图片 URL（任务失败/超时抛异常）
        /// </summary>
        private async Task<List<string>> PollTaskAsync(string taskId, CancellationToken ct)
        {
            var deadline = DateTime.UtcNow.Add(PollTimeout);
            while (DateTime.UtcNow < deadline)
            {
                await Task.Delay(PollInterval, ct);
                var status = await SendAsync(HttpMethod.Get, $"{TaskQueryPath}{taskId}", null, ct);

                var taskStatus = status["output"]?["task_status"]?.ToString();
                if (taskStatus == "SUCCEEDED")
                {
                    return ExtractUrls(status);
                }

                if (taskStatus is "FAILED" or "CANCELED")
                {
                    var message = status["output"]?["message"]?.ToString();
                    throw new HttpRequestException($"百炼文生图任务失败：{taskStatus} {message}".Trim());
                }

                // PENDING / RUNNING：继续轮询
            }

            throw new TimeoutException($"百炼文生图任务超时（{PollTimeout.TotalSeconds} 秒内未完成）");
        }

        /// <summary>
        /// 从响应根节点提取图片 URL，兼容两种形态：
        /// multimodal 同步（output.choices[].message.content[].image）与任务式（output.results[].url）
        /// </summary>
        private static List<string> ExtractUrls(JObject root)
        {
            var output = root["output"];
            if (output == null)
            {
                return [];
            }

            var urls = new List<string>();
            var messages = output["choices"]?
                .SelectMany(choice => (JArray?)choice["message"]?["content"] ?? new JArray()) ?? [];
            foreach (var content in messages)
            {
                var url = content["image"]?.ToString();
                if (!string.IsNullOrWhiteSpace(url))
                {
                    urls.Add(url);
                }
            }

            foreach (var result in (JArray?)output["results"] ?? new JArray())
            {
                var url = result["url"]?.ToString();
                if (!string.IsNullOrWhiteSpace(url))
                {
                    urls.Add(url);
                }
            }

            return urls.Distinct().ToList();
        }

        /// <summary>
        /// 判断是否为 qwen-image 系列（其 input 结构为 messages，且走 multimodal 同步返回）
        /// </summary>
        private static bool IsQwenImage(string model)
            => model.Contains("qwen-image", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// 按模型选择提交端点：新一代多模态模型（qwen-image / wan2 / wan3 / wanx2 / flux 系列）
        /// 走 multimodal-generation，其余（如 wanx-v1）走 text2image。任务查询路径两者通用。
        /// </summary>
        private static string ResolveSubmitPath(string model)
        {
            var key = model.ToLowerInvariant();
            var isNewGen = key.Contains("qwen-image")
                || key.Contains("wan2")
                || key.Contains("wan3")
                || key.Contains("wanx2")
                || key.Contains("flux");
            return isNewGen ? SubmitMultimodalPath : SubmitPath;
        }

        /// <summary>
        /// 尺寸格式转换：OpenAI 风格（1024x1024）转百炼格式（1024*1024）
        /// </summary>
        private static string? ConvertSize(string? size)
        {
            if (string.IsNullOrWhiteSpace(size))
            {
                return null;
            }

            return size.Contains('x') && !size.Contains('*') ? size.Replace('x', '*') : size;
        }

        /// <summary>
        /// 发送请求并解析 JSON 响应（统一鉴权头与错误处理；异常信息携带响应体便于定位）
        /// </summary>
        private async Task<JObject> SendAsync(HttpMethod method, string path, object? payload, CancellationToken ct)
        {
            var url = _baseUrl + path;
            using var request = new HttpRequestMessage(method, url);
            if (!string.IsNullOrWhiteSpace(_apiKey))
            {
                request.Headers.Authorization = AuthenticationHeaderValue.Parse($"Bearer {_apiKey}");
            }

            if (payload != null)
            {
                request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            }

            var response = await _httpClient.SendAsync(request, ct);
            var json = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("百炼文生图请求失败：{Status}，{Body}", response.StatusCode, json);
                throw new HttpRequestException($"百炼文生图请求失败：{response.StatusCode}。响应：{Truncate(json)}");
            }

            return JObject.Parse(json);
        }

        /// <summary>
        /// 截断超长文本（避免异常信息刷屏）
        /// </summary>
        private static string Truncate(string value)
            => value.Length <= BodyPreviewLimit ? value : value[..BodyPreviewLimit] + "...";
    }
}
