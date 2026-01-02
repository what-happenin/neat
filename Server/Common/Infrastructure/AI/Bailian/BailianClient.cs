using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Common.Infrastructure.Bailian;
using Common.Infrastructure.AI.Abstractions.Chat;


using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Common.Infrastructure.AI.Bailian
{
    /// <summary>
    /// 阿里云百炼客户端实现（.NET Core 版本）
    /// 
    /// 功能说明：
    /// 1. 支持直连"模型端点"（DashScope 代理服务：文本/多模态）
    /// 2. 支持调用"应用/智能体端点"（需配置 AppRoleId）
    /// 3. 支持调用"OpenAI 兼容端点"（DashScope compatible-mode 或公司网关）
    /// 4. 支持流式（SSE）和非流式两种调用模式
    /// 
    /// 配置项（appsettings.json）：
    /// - Bailian:BaseUrl       示例：https://dashscope.aliyuncs.com（北京）或 https://dashscope-intl.aliyuncs.com（新加坡）
    /// - Bailian:ApiKey        示例：sk-xxx（从百炼控制台获取）
    /// - Bailian:DefaultModel  示例：qwen-max（默认模型）
    /// 
    /// 端点说明：
    /// - 文本生成：/proxy/llm/services/aigc/text-generation/generation
    /// - 多模态生成：/proxy/llm/services/aigc/multimodal-generation/generation
    /// - OpenAI 兼容：/compatible-mode/v1/chat/completions
    /// 
    /// 流式与非流式：
    /// - 流式：添加 x-dashscope-sse=enable 请求头，逐行读取 SSE 数据流
    /// - 非流式：不添加 SSE 头，一次性返回完整 JSON 响应
    /// 
    /// 端点路径 + 载荷结构 + 是否流式 + 鉴权/头部
    /// </summary>
    public class BailianClient : IBailianClient, IChatClient
    {
        #region 常量定义

        /// <summary>
        /// 阿里云百炼文本生成端点路径
        /// </summary>
        public const string TextGenerationPath = "/proxy/llm/services/aigc/text-generation/generation";

        /// <summary>
        /// 阿里云百炼多模态生成端点路径
        /// </summary>
        public const string MultimodalGenerationPath = "/proxy/llm/services/aigc/multimodal-generation/generation";

        /// <summary>
        /// OpenAI 兼容端点路径
        /// </summary>
        public const string OpenAICompatiblePath = "/compatible-mode/v1/chat/completions";

        // 模型常量
        public const string ModelQwenMax = "qwen-max";
        public const string ModelQwenFlash = "qwen-flash";
        public const string ModelQwen3VlFlash = "qwen3-vl-flash";
        public const string ModelQwen3VlPlus = "qwen3-vl-plus";

        /// <summary>
        /// 生成类型：文本 or 多模态（直连模型端点）
        /// </summary>
        public enum AigcGenerationKind
        {
            Text,
            Multimodal
        }

        #endregion

        #region 字段与构造

        private readonly HttpClient _httpClient;
        private readonly ILogger<BailianClient> _logger;
        private readonly string _baseUrl;
        private readonly string _apiKey;
        private readonly string _defaultModel;

        public BailianClient(
            HttpClient httpClient,
            IOptions<BailianOptions> options,
            ILogger<BailianClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            var opt = options?.Value ?? new BailianOptions();

            // 从配置读取设置
            _baseUrl = string.IsNullOrWhiteSpace(opt.BaseUrl) ? "https://dashscope.aliyuncs.com" : opt.BaseUrl;
            _apiKey = opt.ApiKey ?? string.Empty;
            _defaultModel = string.IsNullOrWhiteSpace(opt.DefaultModel) ? ModelQwenMax : opt.DefaultModel;

            // 配置 HttpClient 超时（1小时，适配长时间 AI 处理）
            _httpClient.Timeout = TimeSpan.FromHours(1);
        }

        #endregion

        /// <summary>
        /// 阿里云百炼模型类型枚举
        /// </summary>
        public static class BailianModelType
        {
            /// <summary>
            /// 通义千问-Max (默认，能力最强)
            /// </summary>
            public const string QwenMax = "qwen-max";

            /// <summary>
            /// 通义千问-Plus (均衡)
            /// </summary>
            public const string QwenPlus = "qwen-plus";

            /// <summary>
            /// 通义千问-Turbo (速度快)
            /// </summary>
            public const string QwenTurbo = "qwen-turbo";

            /// <summary>
            /// 通义千问-Flash (极速，免费额度多)
            /// </summary>
            public const string QwenFlash = "qwen-flash";
        }

        private static string Truncate(string? text, int max = 2000)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Length <= max ? text : text.Substring(0, max);
        }

        private HttpRequestMessage BuildRequestMessage(string url, string jsonBody, bool stream, Dictionary<string, string>? extraHeaders)
        {
            var content = new StringContent(jsonBody ?? "{}", Encoding.UTF8, "application/json");
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };

            // Authorization
            var auth = GetAuthHeaderValue();
            if (!string.IsNullOrWhiteSpace(auth))
            {
                requestMessage.Headers.Authorization = AuthenticationHeaderValue.Parse(auth);
            }

            // Accept & SSE
            requestMessage.Headers.Accept.Clear();
            if (stream)
            {
                requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
                requestMessage.Headers.TryAddWithoutValidation("x-dashscope-sse", "enable");
            }
            else
            {
                requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }

            // Extra headers (override)
            if (extraHeaders != null)
            {
                foreach (var kv in extraHeaders)
                {
                    if (!string.IsNullOrEmpty(kv.Key) && kv.Value != null)
                    {
                        requestMessage.Headers.Remove(kv.Key);
                        requestMessage.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
                    }
                }
            }

            return requestMessage;
        }

        #region IBailianClient 实现

        /// <summary>
        /// 发送聊天请求（非流式）
        /// 使用 OpenAI 兼容端点，适配标准的 messages 格式
        /// </summary>
        public async Task<BailianResponseDto> ChatAsync(BailianRequestDto request, CancellationToken ct = default)
        {
            try
            {
                // 使用默认模型（如果未指定）
                if (string.IsNullOrWhiteSpace(request.Model))
                {
                    request.Model = _defaultModel;
                }

                // 构建 OpenAI 兼容格式的请求体
                var payload = new
                {
                    model = request.Model,
                    messages = request.Messages.Select(m => new
                    {
                        role = m.Role,
                        content = m.Content
                    }).ToList()
                };

                // 调用非流式通用方法
                var url = CombineUrl(_baseUrl, OpenAICompatiblePath);
                var responseJson = await RequestJsonAsync(url, payload, null, ct);

                _logger.LogDebug("百炼非流式响应：{Response}", 
                    responseJson.Substring(0, Math.Min(200, responseJson.Length)));

                // 解析响应
                var result = JsonConvert.DeserializeObject<BailianResponseDto>(responseJson);
                if (result == null || result.Choices == null || result.Choices.Count == 0)
                {
                    throw new Exception("百炼返回空响应或无有效选项");
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "百炼聊天请求失败，模型：{Model}", request.Model);
                throw;
            }
        }

        /// <summary>
        /// 流式聊天（SSE 模式）
        /// 注意：当前实现为简化版，逐行返回 SSE 数据
        /// 完整实现需要解析 SSE 事件并提取 delta 内容
        /// </summary>
        public async IAsyncEnumerable<string> ChatStreamAsync(
            BailianRequestDto request,
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            // 使用默认模型（如果未指定）
            if (string.IsNullOrWhiteSpace(request.Model))
            {
                request.Model = _defaultModel;
            }

            // 构建请求体（OpenAI 兼容格式 + stream=true）
            var payload = new
            {
                model = request.Model,
                messages = request.Messages.Select(m => new
                {
                    role = m.Role,
                    content = m.Content
                }).ToList(),
                stream = true // 启用流式
            };

            var url = CombineUrl(_baseUrl, OpenAICompatiblePath);

            // 流式调用
            await foreach (var line in StreamSseAsync(url, payload, null, ct))
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    yield return line;
                }
            }
        }

        #endregion

        #region IChatClient 实现

        public async Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken ct = default)
        {
            try
            {
                var model = string.IsNullOrWhiteSpace(request.Model) ? _defaultModel : request.Model;

                var payload = new
                {
                    model = model,
                    messages = request.Messages.Select(m => new
                    {
                        role = m.Role,
                        content = m.Content
                    }).ToList()
                };

                var url = CombineUrl(_baseUrl, OpenAICompatiblePath);
                var responseJson = await RequestJsonAsync(url, payload, null, ct);

                _logger.LogDebug("IChatClient 非流式响应：{Response}", 
                    responseJson.Substring(0, Math.Min(200, responseJson.Length)));

                var resultDto = JsonConvert.DeserializeObject<BailianResponseDto>(responseJson);
                if (resultDto == null || resultDto.Choices == null || resultDto.Choices.Count == 0)
                {
                    throw new Exception("模型返回空响应或无有效选项");
                }

                return new ChatResponse
                {
                    Id = resultDto.Id,
                    Choices = resultDto.Choices.Select(c => new ChatChoice
                    {
                        Index = c.Index,
                        FinishReason = c.FinishReason,
                        Message = c.Message != null ? new ChatMessage
                        {
                            Role = c.Message.Role,
                            Content = c.Message.Content
                        } : null
                    }).ToList(),
                    Usage = resultDto.Usage != null ? new ChatUsage
                    {
                        PromptTokens = resultDto.Usage.InputTokens,
                        CompletionTokens = resultDto.Usage.OutputTokens,
                        TotalTokens = resultDto.Usage.TotalTokens
                    } : null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "IChatClient 请求失败，模型：{Model}", request.Model);
                throw;
            }
        }

        public async IAsyncEnumerable<string> ChatStreamAsync(ChatRequest request, [EnumeratorCancellation] CancellationToken ct = default)
        {
            var model = string.IsNullOrWhiteSpace(request.Model) ? _defaultModel : request.Model;

            var payload = new
            {
                model = model,
                messages = request.Messages.Select(m => new
                {
                    role = m.Role,
                    content = m.Content
                }).ToList(),
                stream = true
            };

            var url = CombineUrl(_baseUrl, OpenAICompatiblePath);

            await foreach (var line in StreamSseAsync(url, payload, null, ct))
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    yield return line;
                }
            }
        }

        #endregion

        private string GetAuthHeaderValue()
        {
            return string.IsNullOrWhiteSpace(_apiKey) ? string.Empty : $"Bearer {_apiKey}";
        }

        #region 核心方法：非流式请求

        /// <summary>
        /// 非流式 JSON 请求（通用方法）
        /// 
        /// 说明：
        /// - 发送 POST 请求，携带 JSON 请求体
        /// - 不添加 x-dashscope-sse 头（非流式）
        /// - 一次性读取完整响应字符串
        /// - 支持额外请求头（如 AppRoleId、classId、schoolId 等业务头）
        /// 
        /// 适用场景：
        /// - 直连模型端点（文本/多模态）
        /// - 应用/智能体端点
        /// - OpenAI 兼容端点
        /// </summary>
        /// <param name="url">完整请求 URL</param>
        /// <param name="payload">请求体对象（将序列化为 JSON）</param>
        /// <param name="extraHeaders">额外请求头（可选）</param>
        /// <param name="ct">取消令牌</param>
        /// <returns>响应 JSON 字符串</returns>
        private async Task<string> RequestJsonAsync(
            string url,
            object payload,
            Dictionary<string, string>? extraHeaders,
            CancellationToken ct)
        {
            try
            {
                // 序列化请求体
                var json = JsonConvert.SerializeObject(payload ?? new { });
                var requestId = Guid.NewGuid().ToString("N");
                var requestMessage = BuildRequestMessage(url, json, stream: false, extraHeaders);

                _logger.LogDebug("[Bailian][{ReqId}] 发送非流式请求：{Url}，请求体长度：{Length}", requestId, url, json.Length);

                // 发送请求
                var response = await _httpClient.SendAsync(requestMessage, ct);

                // 读取响应
                var responseJson = await response.Content.ReadAsStringAsync(ct);

                // 检查状态码
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("[Bailian][{ReqId}] 请求失败，状态码：{StatusCode}，响应片段：{Response}",
                        requestId, response.StatusCode, Truncate(responseJson));
                    throw new HttpRequestException($"百炼请求失败：{response.StatusCode}，{Truncate(responseJson)}");
                }

                _logger.LogDebug("[Bailian][{ReqId}] 非流式响应片段：{Response}", requestId, Truncate(responseJson));
                return responseJson;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "非流式请求异常：{Url}", url);
                throw;
            }
        }

        #endregion

        #region 核心方法：流式请求（SSE）

        /// <summary>
        /// 流式 SSE 请求（通用方法）
        /// 
        /// 说明：
        /// - 添加 x-dashscope-sse=enable 请求头开启流式
        /// - 逐行读取 SSE 数据流（格式：data: {...}\n\n）
        /// - 支持额外请求头（如 AppRoleId 等）
        /// - 兼容上游已带 "data:" 前缀的情况
        /// 
        /// 适用场景：
        /// - 直连模型端点（流式）
        /// - 应用/智能体端点（流式）
        /// - OpenAI 兼容端点（流式，需在 payload 中设置 stream=true）
        /// 
        /// 注意：
        /// - 如果上游使用 payload.stream=true 控制流式（OpenAI 风格），
        ///   可在 extraHeaders 中覆盖 x-dashscope-sse 头
        /// </summary>
        /// <param name="url">完整请求 URL</param>
        /// <param name="payload">请求体对象</param>
        /// <param name="extraHeaders">额外请求头（可选）</param>
        /// <param name="ct">取消令牌</param>
        /// <returns>SSE 数据行流</returns>
        private async IAsyncEnumerable<string> StreamSseAsync(
            string url,
            object payload,
            Dictionary<string, string>? extraHeaders,
            [EnumeratorCancellation] CancellationToken ct)
        {
            HttpResponseMessage? response = null;
            Stream? stream = null;
            StreamReader? reader = null;

            try
            {
                // 序列化请求体
                var json = JsonConvert.SerializeObject(payload ?? new { });
                var requestId = Guid.NewGuid().ToString("N");
                var requestMessage = BuildRequestMessage(url, json, stream: true, extraHeaders);

                _logger.LogDebug("[Bailian][{ReqId}] 发送流式请求：{Url}，请求体长度：{Length}", requestId, url, json.Length);

                // 发送请求（使用 ResponseHeadersRead 以支持流式读取）
                response = await _httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead, ct);
                response.EnsureSuccessStatusCode();

                // 获取响应流
                stream = await response.Content.ReadAsStreamAsync(ct);
                reader = new StreamReader(stream, Encoding.UTF8);

                // 逐行读取 SSE 数据
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (ct.IsCancellationRequested)
                    {
                        _logger.LogWarning("[Bailian][{ReqId}] 流式请求被取消：{Url}", requestId, url);
                        yield break;
                    }

                    if (string.IsNullOrEmpty(line))
                    {
                        continue; // 跳过空行
                    }

                    // 处理 SSE 数据行（可能带 data: 前缀）
                    var dataLine = line.StartsWith("data:", StringComparison.OrdinalIgnoreCase)
                        ? line.Substring(5).TrimStart()
                        : line;

                    // 结束标记
                    if (dataLine.Trim() == "[DONE]")
                    {
                        _logger.LogDebug("[Bailian][{ReqId}] 流式请求结束：{Url}", requestId, url);
                        yield break;
                    }

                    // 返回数据行（保持上游原样，调用方可自行解析 delta/content）
                    if (!string.IsNullOrWhiteSpace(dataLine))
                    {
                        // C# 迭代器/IAsyncEnumerable 方法中，不能在包含 catch 子句的 try 块体内使用 yield return。规范要求：yield 只能出现在 try-finally（无 catch）或方法体外层，出现 try-catch 会触发编译错误“无法在包含 catch 子句的 Try 块体中生成值”。

                        yield return dataLine;
                    }
                }

                _logger.LogDebug("[Bailian][{ReqId}] 流式请求完成：{Url}", requestId, url);
            }
            finally
            {
                reader?.Dispose();
                stream?.Dispose();
                response?.Dispose();
            }
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 组合 URL（baseUrl + path）
        /// </summary>
        private static string CombineUrl(string baseUrl, string path)
        {
            if (string.IsNullOrEmpty(baseUrl)) return path ?? string.Empty;
            if (string.IsNullOrEmpty(path)) return baseUrl;

            baseUrl = baseUrl.TrimEnd('/');
            if (!path.StartsWith("/"))
            {
                path = "/" + path;
            }

            return baseUrl + path;
        }

        #endregion
    }
}

