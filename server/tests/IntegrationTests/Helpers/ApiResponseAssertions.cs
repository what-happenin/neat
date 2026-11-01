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
        /// <summary>
        /// 按 UTF-8 读取响应体并解析为 JSON（显式 UTF-8，避免中文断言失败）。
        /// </summary>
        public static async Task<JsonElement> ReadAsJsonAsync(this HttpResponseMessage response)
        {
            var bytes = await response.Content.ReadAsByteArrayAsync();
            var json = Encoding.UTF8.GetString(bytes);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.Clone();
        }

        /// <summary>
        /// 把响应体反序列化为指定类型（camelCase 大小写不敏感）。
        /// </summary>
        public static Task<T?> ReadAsAsync<T>(this HttpResponseMessage response)
        {
            return response.Content.ReadFromJsonAsync<T>();
        }

        /// <summary>
        /// 读取 x-pagination 分页头（无则返回 null）。
        /// </summary>
        public static string? GetPagination(this HttpResponseMessage response)
        {
            return response.Headers.TryGetValues("x-pagination", out var values) ? values.FirstOrDefault() : null;
        }

        /// <summary>
        /// 读取 x-pagination 头中的 totalCount（无分页头返回 0）。
        /// </summary>
        public static int GetPaginationTotalCount(this HttpResponseMessage response)
        {
            var raw = response.GetPagination();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return 0;
            }

            using var doc = JsonDocument.Parse(raw);
            return doc.RootElement.TryGetProperty("totalCount", out var element) ? element.GetInt32() : 0;
        }

        /// <summary>
        /// 读取 JSON 对象上的整型属性（属性缺失时给出明确失败信息）。
        /// <para>后端用 Newtonsoft 输出 camelCase 且日期为 <c>yyyy-MM-dd HH:mm:ss</c>，
        /// 直接反序列化成 DTO 会因日期格式失败，故统一按 JsonElement 断言。</para>
        /// </summary>
        public static int GetRequiredInt32(this JsonElement element, string propertyName)
        {
            if (!element.TryGetProperty(propertyName, out var property))
            {
                throw new Xunit.Sdk.XunitException(
                    $"响应 JSON 缺少属性 '{propertyName}'。实际内容：{element.GetRawText()}");
            }

            return property.ValueKind == JsonValueKind.Null ? 0 : property.GetInt32();
        }

        /// <summary>
        /// 读取 JSON 对象上的字符串属性（缺失或 null 返回 null）。
        /// </summary>
        public static string? GetStringOrNull(this JsonElement element, string propertyName)
        {
            return element.TryGetProperty(propertyName, out var property) && property.ValueKind != JsonValueKind.Null
                        ? property.GetString()
                        : null;
        }

        /// <summary>
        /// 读取 JSON 对象上的布尔属性（缺失返回 false）。
        /// </summary>
        public static bool GetBoolOrDefault(this JsonElement element, string propertyName)
        {
            return element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.True;
        }

        /// <summary>
        /// 发送携带 JSON body 的 DELETE 请求（RFC 7231 允许 DELETE 带 body，用于批量删除接口）。
        /// </summary>
        public static async Task<HttpResponseMessage> DeleteAsyncByBody(
            this HttpClient client, string requestUri, object body)
        {
            var json = JsonSerializer.Serialize(body, body.GetType());
            using var message = new HttpRequestMessage(HttpMethod.Delete, requestUri)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            return await client.SendAsync(message);
        }

        /// <summary>
        /// 发送 JSON Patch（RFC 6902）PATCH 请求。
        /// <para>MVC 对 <c>JsonPatchDocument</c> 的输入格式化器只接受媒体类型
        /// <c>application/json-patch+json</c>，直接用 <c>PatchAsJsonAsync</c>（application/json）
        /// 会被拒为 415，故此处显式指定媒体类型以贴合真实接口契约。</para>
        /// </summary>
        public static Task<HttpResponseMessage> PatchJsonPatchAsync(
            this HttpClient client, string requestUri, object patchDocument)
        {
            var json = JsonSerializer.Serialize(patchDocument, patchDocument.GetType());
            var content = new StringContent(json, Encoding.UTF8, "application/json-patch+json");
            return client.PatchAsync(requestUri, content);
        }
    }
}


