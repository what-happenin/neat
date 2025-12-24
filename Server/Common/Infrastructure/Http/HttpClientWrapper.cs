using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Common.Infrastructure.Http
{
    /// <summary>
    /// HTTP 请求包装器（统一入口）
    /// </summary>
    public class HttpClientWrapper
    {
        private readonly HttpClient _client;
        private readonly ILogger<HttpClientWrapper> _logger;

        public HttpClientWrapper(HttpClient client, ILogger<HttpClientWrapper> logger)
        {
            _client = client;
            _logger = logger;
        }

        /// <summary>
        /// 发送 HTTP 请求
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns>响应结果</returns>
        public async Task<HttpResponse> SendAsync(HttpRequest request)
        {
            // 简单日志记录请求概要
            _logger.LogInformation("HTTP {Method} {Url}", request.Method, request.Url);

            using var msg = new HttpRequestMessage(request.Method, request.Url);

            if (request.Headers != null)
            {
                foreach (var h in request.Headers)
                {
                    msg.Headers.TryAddWithoutValidation(h.Key, h.Value);
                }
            }

            if (request.Body != null)
            {
                if (request.Body is HttpContent content)
                {
                    msg.Content = content;
                }
                else
                {
                    var json = JsonSerializer.Serialize(request.Body);
                    msg.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }
            }

            if (request.Timeout.HasValue)
            {
                _client.Timeout = request.Timeout.Value;
            }

            try
            {
                var resp = await _client.SendAsync(
                    msg,
                    request.ResponseMode == HttpResponseMode.Stream
                        ? HttpCompletionOption.ResponseHeadersRead
                        : HttpCompletionOption.ResponseContentRead
                );

                if (!resp.IsSuccessStatusCode)
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    _logger.LogWarning("HTTP Failed {StatusCode}: {Error}", resp.StatusCode, err);
                    throw new HttpRequestException($"HTTP {(int)resp.StatusCode}: {err}");
                }

                if (request.ResponseMode == HttpResponseMode.Stream)
                {
                    return new HttpResponse
                    {
                        StatusCode = resp.StatusCode,
                        Stream = await resp.Content.ReadAsStreamAsync(),
                        Headers = resp.Headers,
                        ContentHeaders = resp.Content.Headers
                    };
                }

                return new HttpResponse
                {
                    StatusCode = resp.StatusCode,
                    Content = await resp.Content.ReadAsStringAsync(),
                    Headers = resp.Headers,
                    ContentHeaders = resp.Content.Headers
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "HTTP Request Error: {Url}", request.Url);
                throw;
            }
        }
    }
}
