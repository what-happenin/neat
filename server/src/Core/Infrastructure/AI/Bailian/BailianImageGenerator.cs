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
    /// 阿里云百炼文生图实现：以官方 <see cref="IImageGenerator"/> 为契约，
    /// 内部走 DashScope text2image 异步任务接口（提交任务 → 轮询结果）
    /// </summary>
    /// <remarks>
    /// 接口形态：DashScope 文生图为"任务式"——
    /// 1. POST /api/v1/services/aigc/text2image/image-synthesis 提交任务，返回 output.task_id
    /// 2. GET /api/v1/tasks/{task_id} 轮询任务状态，SUCCEEDED 后 output.results[].url 即为图片地址
    /// 密钥与对话能力共用 Aliyun:Bailian 配置（ApiKey/BaseUrl）
    /// </remarks>
#pragma warning disable MEAI001 // IImageGenerator 为官方实验性契约（评估中），本项目已确认使用并将其作为文生图统一抽象
    public class BailianImageGenerator : IImageGenerator
    {
        /// <summary>提交文生图任务端点路径</summary>
        private const string SubmitPath = "/api/v1/services/aigc/text2image/image-synthesis";

        /// <summary>任务状态查询端点路径前缀（后接 task_id）</summary>
        private const string TaskQueryPath = "/api/v1/tasks/";

        /// <summary>默认模型（通义万相）</summary>
        private const string DefaultModel = "wanx-v1";

        /// <summary>默认图片尺寸（百炼使用 * 分隔）</summary>
        private const string DefaultSize = "1024*1024";

        /// <summary>轮询间隔</summary>
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

        /// <summary>轮询超时（超时抛异常，避免长期占线）</summary>
        private static readonly TimeSpan PollTimeout = TimeSpan.FromSeconds(60);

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
            _model = string.IsNullOrWhiteSpace(opt.DefaultModel) ? DefaultModel : opt.DefaultModel;
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }

        /// <summary>
        /// 文生图：提交任务 → 轮询状态 → 返回图片 URL 列表（官方 IImageGenerator 契约）
        /// </summary>
        public async Task<ImageGenerationResponse> GenerateAsync(
            ImageGenerationRequest request,
            ImageGenerationOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var crossSize = ConvertSize(options?.ImageSize?.ToString());
            var submit = await SendAsync(HttpMethod.Post, SubmitPath, new
            {
                model = _model,
                input = new { prompt = request.Prompt },
                parameters = new
                {
                    size = string.IsNullOrWhiteSpace(crossSize) ? DefaultSize : crossSize,
                    n = options?.Count > 0 ? options.Count : 1,
                },
            }, cancellationToken);

            var taskId = submit["output"]?["task_id"]?.ToString();
            if (string.IsNullOrWhiteSpace(taskId))
            {
                throw new InvalidOperationException("百炼文生图提交失败：响应中未返回任务ID");
            }

            var deadline = DateTime.UtcNow.Add(PollTimeout);
            var urls = new List<string>();
            while (DateTime.UtcNow < deadline)
            {
                await Task.Delay(PollInterval, cancellationToken);
                var status = await SendAsync(HttpMethod.Get, $"{TaskQueryPath}{taskId}", null, cancellationToken);

                var taskStatus = status["output"]?["task_status"]?.ToString();
                if (taskStatus == "SUCCEEDED")
                {
                    urls = status["output"]?["results"]?
                        .Select(token => token["url"]?.ToString())
                        .Where(url => !string.IsNullOrWhiteSpace(url))
                        .Cast<string>()
                        .ToList() ?? [];
                    break;
                }

                if (taskStatus is "FAILED" or "CANCELED")
                {
                    var message = status["output"]?["message"]?.ToString();
                    throw new HttpRequestException($"百炼文生图任务失败：{taskStatus} {message}".Trim());
                }

                // PENDING / RUNNING：继续轮询
            }

            if (urls.Count == 0)
            {
                throw new TimeoutException($"百炼文生图任务超时（{PollTimeout.TotalSeconds} 秒内未完成）");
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
        /// 发送请求并解析 JSON 响应（统一鉴权头与错误处理）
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
                throw new HttpRequestException($"百炼文生图请求失败：{response.StatusCode}");
            }

            return JObject.Parse(json);
        }
    }
}
