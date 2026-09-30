using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace IntegrationTests.Helpers
{
    /// <summary>
    /// 响应解析/断言助手。
    /// <para>
    /// 约定：成功响应 <c>200</c> 直接是 DTO（camelCase，当前无统一信封）；
    /// 失败经 <c>ResponseMessage</c>/全局异常中间件（认证失败 401、授权失败 403、业务异常多为 400）；
    /// 分页信息在 <c>x-pagination</c> 响应头。
    /// </para>
    /// </summary>
    public static class ApiResponseAssertions
    {
        /// <summary>按 UTF-8 读取响应体并解析为 JSON（显式 UTF-8，避免中文断言失败）。</summary>
        public static async Task<JsonElement> ReadAsJsonAsync(this HttpResponseMessage response)
        {
            var bytes = await response.Content.ReadAsByteArrayAsync();
            var json = Encoding.UTF8.GetString(bytes);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.Clone();
        }

        /// <summary>把响应体反序列化为指定类型（camelCase 大小写不敏感）。</summary>
        public static Task<T?> ReadAsAsync<T>(this HttpResponseMessage response)
            => response.Content.ReadFromJsonAsync<T>();

        /// <summary>读取 x-pagination 分页头（无则返回 null）。</summary>
        public static string? GetPagination(this HttpResponseMessage response)
            => response.Headers.TryGetValues("x-pagination", out var values) ? values.FirstOrDefault() : null;
    }
}
