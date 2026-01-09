using System.Net.Http;
using System.Text.Json.Serialization;

namespace Common.Infrastructure.Http
{
    /// <summary>
    /// HTTP 响应模式
    /// </summary>
    public enum HttpResponseMode
    {
        /// <summary>
        /// 默认模式：读取全部内容到 Content 属性（字符串/JSON）
        /// </summary>
        Default,
        /// <summary>
        /// 流式模式：返回 Stream 对象（用于大文件下载或流式处理）
        /// </summary>
        Stream
    }

    /// <summary>
    /// HTTP 请求参数封装
    /// </summary>
    public class HttpRequest
    {
        /// <summary>
        /// 请求方法 (GET, POST, PUT, DELETE, PATCH)
        /// </summary>
        public HttpMethod Method { get; init; } = HttpMethod.Get;

        /// <summary>
        /// 请求地址
        /// </summary>
        public string Url { get; init; } = string.Empty;

        /// <summary>
        /// 请求体 (会被序列化为 JSON)
        /// </summary>
        public object? Body { get; init; }

        /// <summary>
        /// 请求头集合
        /// </summary>
        public Dictionary<string, string>? Headers { get; init; }

        /// <summary>
        /// 超时时间 (如果不设置则使用默认)
        /// </summary>
        public TimeSpan? Timeout { get; init; }

        /// <summary>
        /// 响应模式 (默认或流式)
        /// </summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public HttpResponseMode ResponseMode { get; init; } = HttpResponseMode.Default;
    }
}
