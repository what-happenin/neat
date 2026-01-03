using System.Net;
using System.IO;

namespace Common.Infrastructure.Http
{
    /// <summary>
    /// HTTP 响应结果封装
    /// </summary>
    public class HttpResponse
    {
        /// <summary>
        /// HTTP 状态码
        /// </summary>
        public HttpStatusCode StatusCode { get; init; }

        /// <summary>
        /// 响应内容字符串 (当 ResponseMode 为 Default 时有值)
        /// </summary>
        public string? Content { get; init; }

        /// <summary>
        /// 响应流 (当 ResponseMode 为 Stream 时有值，需手动释放)
        /// </summary>
        public Stream? Stream { get; init; }

        /// <summary>
        /// 响应头
        /// </summary>
        public System.Net.Http.Headers.HttpResponseHeaders? Headers { get; init; }

        /// <summary>
        /// 内容头 (如 Content-Type)
        /// </summary>
        public System.Net.Http.Headers.HttpContentHeaders? ContentHeaders { get; init; }
    }
}
