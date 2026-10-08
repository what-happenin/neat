using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Core.Infrastructure.Serialization
{
    /// <summary>
    /// JSON 序列化/反序列化统一入口（由 Core/Helpers/JsonHelper 归位到基础设施层）。
    /// - 统一使用 System.Text.Json，采用 Web 默认选项（驼峰命名）。
    /// - 提供对称 API：SerializeJson 返回字符串、DeserializeJson 输入字符串，语义互斥不混淆。
    /// - 反序列化采用安全语义：空串或非法 JSON 返回 default，不抛异常（便于缓存/配置优雅降级）。
    /// </summary>
    public static class JsonSerialization
    {
        // 全局序列化选项：Web 默认（驼峰）+ 忽略 null + 不转义中文/特殊字符
        private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// 对象序列化为 JSON 字符串（驼峰命名 + 忽略 null）
        /// </summary>
        public static string SerializeJson<T>(this T? value)
        {
            return JsonSerializer.Serialize(value, Web);
        }

        /// <summary>
        /// JSON 字符串反序列化为 T 对象（安全：空串或非法 JSON 返回 default，不抛）
        /// </summary>
        public static T? DeserializeJson<T>(this string? json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return default;
            }

            try
            {
                return JsonSerializer.Deserialize<T>(json, Web);
            }
            catch (JsonException)
            {
                return default;
            }
        }

        /// <summary>
        /// 对象序列化为字节数组（UTF-8 编码，供原生缓存/消息场景复用）
        /// </summary>
        public static byte[] SerializeJsonToBytes<T>(this T? value)
        {
            return JsonSerializer.SerializeToUtf8Bytes(value, Web);
        }

        /// <summary>
        /// 字节数组反序列化为 T 对象（安全：空数组或非法 JSON 返回 default，不抛）
        /// </summary>
        public static T? DeserializeJson<T>(this byte[]? bytes)
        {
            if (bytes is null || bytes.Length == 0)
            {
                return default;
            }

            try
            {
                return JsonSerializer.Deserialize<T>(bytes, Web);
            }
            catch (JsonException)
            {
                return default;
            }
        }
    }
}