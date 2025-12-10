using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Common.Integrations.Bailian
{
    /// <summary>
    /// 阿里云百炼 AIGC 客户端（.NET 8）
    /// - 使用 IHttpClientFactory/typed client
    /// - 使用 System.Text.Json
    /// - 通过 Options 读取配置
    /// </summary>
    public class AigcClient : IAigcClient
    {
        private readonly HttpClient _http;
        private readonly AigcOptions _opt;
        private static readonly JsonSerializerOptions _jsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        public AigcClient(HttpClient http, IOptions<AigcOptions> opt)
        {
            _http = http;
            _opt = opt.Value;

            if (!string.IsNullOrWhiteSpace(_opt.BaseUrl))
            {
                _http.BaseAddress = new Uri(_opt.BaseUrl.TrimEnd('/') + "/");
            }
            // 按百炼要求设置认证头（示例为 Bearer；如为 X-DashScope-Token 则在此替换）
            // 阿里云 DashScope 通常使用：Authorization: Bearer <api-key>
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _opt.ApiKey);
            _http.Timeout = TimeSpan.FromSeconds(Math.Max(5, _opt.TimeoutSeconds));
        }

        public async Task<AigcResponseDto> ChatAsync(AigcRequestDto request, CancellationToken ct = default)
        {
            // 将请求映射为百炼要求的 payload（如字段名不同，请在此映射）
            // 下面采用通用 chat-completions 结构，部分平台可直接兼容；若不兼容，请替换为对应字段：
            // 例如 DashScope 形如：{ "model": "...", "input": { "messages": [...] } }
            var model = string.IsNullOrWhiteSpace(request.Model) ? _opt.DefaultModel : request.Model;

            var payload = new
            {
                model,
                messages = request.Messages // 若百炼需要 input.messages，这里改为 new { input = new { messages = request.Messages } }
            };

            var json = JsonSerializer.Serialize(payload, _jsonOpts);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync(_opt.ChatPath.TrimStart('/'), content, ct);

            var body = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
            {
                // 可扩展：记录日志 body 以定位错误
                throw new HttpRequestException($"AIGC 调用失败({(int)resp.StatusCode}): {body}");
            }

            // 若百炼返回格式与 AigcResponseDto 不一致，请在此映射
            // 为了通用，先尝试直接反序列化；不匹配时可在此手工读取字段
            var data = JsonSerializer.Deserialize<AigcResponseDto>(body, _jsonOpts);
            if (data == null)
            {
                throw new InvalidOperationException("AIGC 响应解析失败");
            }
            return data;
        }
    }
}