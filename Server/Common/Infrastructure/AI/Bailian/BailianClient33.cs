using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web;

namespace Pi.Utility.AIGC
{
    /// <summary>
    /// 通用的 Bailian 代理调用帮助类，既支持 SSE 流式，也支持非流式一次性返回。
    /// 独立用于：
    /// 1) 直连“模型端点”（DashScope 代理服务：文本/多模态）
    /// 2) 调用“应用/智能体端点”（如 Utility.AigcCompletionUrl + AppRoleId）
    /// 3) 调用“OpenAI 兼容端点”（如 DashScope compatible-mode/v1/chat/completions 或公司网关的 aliyunOpenAIUsingPOST）
    ///
    /// 统一调用理念：
    /// - 差异主要体现在“请求地址 + 请求体结构 + 是否需要 AppRoleId/特殊头”。
    /// - 流式与非流式仅是是否启用 SSE（x-dashscope-sse 或上游要求的 stream=true）。
    /// - 本助手提供：
    ///   a) 直连模型的统一入口 InvokeGeneration(kind, stream, ...)
    ///   b) 任意 URL 的通用流式方法 StreamSse(context, url, payload, headers)
    ///   c) 非流式的通用实现 RequestJson(url, payload, headers)（private，如需可改 public）
    ///
    /// 配置来源（web.config）：
    /// - AigcProxyBaseUrl   示例：http://192.168.31.34:8100（用于直连“模型端点”的基地址）
    /// - AigcProxyAuth      可选；若未配置则回退到 Utility.AigcAuth
    ///
    /// OpenAI 兼容模式说明：
    /// - DashScope 的 OpenAI 兼容接口（如 https://dashscope.aliyuncs.com/compatible-mode/v1/chat/completions）
    ///   或公司中转文档 http://192.168.31.34:8100/doc.html#/default/LLM调用服务/aliyunOpenAIUsingPOST
    ///   与直连模型相比，主要差异是“地址不同、请求体遵循 OpenAI 风格（model/messages/stream 等）”。
    /// - 流式：OpenAI 风格通常在请求体中传入 stream=true；某些网关也支持 x-dashscope-sse=enable。
    ///   本类 StreamSse 默认会加 x-dashscope-sse=enable；若上游不识别，可在 extraHeaders 中传入同名键以覆盖，例如：
    ///     extraHeaders["x-dashscope-sse"] = "" // 或 "disable"（取决于网关约定）
    /// - 非流式：使用 RequestJson(url, payload, headers) 即可（不加 SSE 头）。
    ///
    /// 应用/智能体端点说明：
    /// - 参考同事在 aigc.cs / aigcsse.cs 的用法：调用 Utility.AigcCompletionUrl，并在请求头附加 AppRoleId，
    ///   即可触达“应用/智能体”。
    /// - 流式：可用本类 StreamSse(context, Utility.AigcCompletionUrl, payload, headers)
    /// - 非流式：参考 RequestJson 的实现（当前为 private，如需对外可改 public）。
    ///
    /// 相关参考文档：
    /// - 模型直连（本类常量路径 TextGenerationPath / MultimodalGenerationPath）
    /// - 应用端点（公司网关文档）：http://192.168.31.34:8100/doc.html#/default/LLM调用服务/aliyunAppUsingPOST
    /// - OpenAI 兼容端点（公司网关文档）：http://192.168.31.34:8100/doc.html#/default/LLM调用服务/aliyunOpenAIUsingPOST
    /// </summary>
    public static class BailianClient33
    {
        #region 接口端点
        // 直连模型端点（DashScope 模型代理服务）
        // 与“应用/智能体”端点不同：模型直连不需要 AppRoleId，通常只需 Authorization + x-dashscope-sse（流式时）。

        //阿里云百炼模型代理服务DashScope
        public const string TextGenerationPath = "/proxy/llm/services/aigc/text-generation/generation";

        //阿里云百炼多模态模型代理服务DashScope
        public const string MultimodalGenerationPath = "/proxy/llm/services/aigc/multimodal-generation/generation";

        #endregion

        #region 模型枚举
        // 通用文本高性能大模型（中文/英文等多语言）
        public const string ModelQwenMax = "qwen-max";
        // 长上下文、思考/非思考模式切换，性价比高、支持1M上下文
        public const string ModelQwenFlash = "qwen-flash";
        // 轻量级视觉理解模型，响应快，支持图像/视频等多模态
        public const string ModelQwen3VlFlash = "qwen3-vl-flash";
        // 高能力视觉理解模型，视觉感知与多模态思考更强
        public const string ModelQwen3VlPlus = "qwen3-vl-plus";
        #endregion

        /// <summary>
        /// 生成类型：文本 or 多模态（直连模型端点）
        /// </summary>
        public enum AigcGenerationKind
        {
            /// <summary>
            /// 文本
            /// </summary>
            Text,
            /// <summary>
            /// 多模态
            /// </summary>
            Multimodal
        }

        /// <summary>
        /// 统一入口（直连模型端点）：根据 stream 标志选择流式/非流式；根据 kind 选择文本/多模态端点。
        /// - stream=true：通过 context 以 SSE 方式透传（可选自动设置 SSE 头）并返回空字符串
        /// - stream=false：直接返回一次性 JSON 响应字符串
        /// 注意：该方法面向“直连模型端点”。若要调用“应用/智能体端点”或“OpenAI 兼容端点”，
        ///       请使用 StreamSse(context, url, payload, headers)（流式）或参考 RequestJson（非流式）。
        /// </summary>
        /// <param name="payload">请求体</param>
        /// <param name="kind">生成类型：文本 or 多模态</param>
        /// <param name="stream">是否流式</param>
        /// <param name="extraHeaders">额外请求头（如 classId/schoolId/studentId 等业务头）</param>
        /// <param name="context">HttpContext</param>
        /// <param name="autoSetSseHeaders">是否自动设置 SSE 头</param>
        /// <returns>响应字符串</returns>
        public static string InvokeGeneration(object payload,
                                              AigcGenerationKind kind,
                                              bool stream,
                                              Dictionary<string, string> extraHeaders = null,
                                              HttpContext context = null,
                                              bool autoSetSseHeaders = true)
        {
            string baseUrl = GetBaseUrl();
            string path = kind == AigcGenerationKind.Text ? TextGenerationPath : MultimodalGenerationPath;
            string url = CombineUrl(baseUrl, path);

            if (stream)
            {
                if (context == null)
                {
                    throw new ArgumentNullException(nameof(context), "SSE 流式输出需要提供 HttpContext。");
                }
                if (autoSetSseHeaders)
                {
                    EnsureSseHeaders(context);
                }
                // 流式：内部自动在请求头添加 x-dashscope-sse=enable，逐行读取上游并转发给前端。
                StreamSse(context, url, payload, extraHeaders);
                return string.Empty; // 流式场景不返回正文
            }
            else
            {
                // 非流式：不添加 x-dashscope-sse，直接返回完整字符串。
                return RequestJson(url, payload, extraHeaders);
            }
        }

        /// <summary>
        /// 统一设置 SSE 响应头；若调用方已设置，可忽略。
        /// </summary>
        public static void EnsureSseHeaders(HttpContext context)
        {
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.ContentType = "text/event-stream; charset=utf-8";
            context.Response.Headers["Cache-control"] = "no-cache";
            context.Response.Headers["Keep-alive"] = "timeout=5";
            context.Response.Expires = -1;
            context.Response.StatusCode = 200;
            context.Response.BufferOutput = false;
        }

        /// <summary>
        /// 直接以 SSE 方式调用“指定 URL”（可为直连模型端点、应用/智能体端点、或 OpenAI 兼容端点），
        /// 并把上游 SSE 数据透传给前端。
        /// 关键区别：
        /// - 本方法默认添加 x-dashscope-sse=enable 开启流式；如上游改用请求体 stream=true 控制流式（OpenAI 风格），
        ///   可在 extraHeaders 中覆盖该头：extraHeaders["x-dashscope-sse"] = "" 或 "disable"。
        /// - 调用“应用/智能体端点”（例如 Utility.AigcCompletionUrl）时，通常还需在 extraHeaders 中添加 AppRoleId。
        /// - 调用“直连模型端点”时，一般无需 AppRoleId。
        /// </summary>
        /// <param name="context">HttpContext</param>
        /// <param name="url">URL</param>
        /// <param name="payload">请求体</param>
        /// <param name="extraHeaders">额外请求头</param>
        public static void StreamSse(HttpContext context, string url, object payload, Dictionary<string, string> extraHeaders = null)
        {
            string auth = GetAuthorization();
            var serializer = new JavaScriptSerializer();
            string reqJson = serializer.Serialize(payload ?? new { });

            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Timeout = 1000 * 60 * 60; // 1 小时
            request.ContentType = "application/json";
            if (!string.IsNullOrEmpty(auth))
            {
                request.Headers.Add("Authorization", auth);
            }
            // SSE 开关：直连代理服务时使用 x-dashscope-sse=enable 开启流式；
            // 如果上游采用 OpenAI 风格通过 payload.stream=true 来控制，请在 extraHeaders 覆盖本头的值。
            request.Headers.Add("x-dashscope-sse", "enable");
            if (extraHeaders != null)
            {
                foreach (var kv in extraHeaders)
                {
                    if (!string.IsNullOrEmpty(kv.Key) && kv.Value != null)
                    {
                        request.Headers[kv.Key] = kv.Value; // 支持覆盖 x-dashscope-sse；以及 classId/schoolId/studentId/AppRoleId 等
                    }
                }
            }

            byte[] data = Encoding.UTF8.GetBytes(reqJson);
            request.ContentLength = data.Length;
            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var reader = new StreamReader(responseStream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrEmpty(line)) continue;
                        // 兼容上游已带 data: 前缀的情况：统一规范化为 data:{json}\n\n 输出
                        int index = line.IndexOf("data:", StringComparison.OrdinalIgnoreCase);
                        string newString = line;
                        if (index != -1)
                        {
                            newString = line.Substring(0, index) + line.Substring(index + 5);
                            context.Response.Write($"data:{newString}\n\n");
                        }
                        else
                        {
                            context.Response.Write($"data:{line}\n\n");
                        }
                        context.Response.Flush();
                    }
                }
            }
            catch (WebException ex)
            {
                // 统一以 SSE 错误事件返回，便于前端监听
                string errorResponse = "";
                if (ex.Response != null)
                {
                    using (var errorStream = ex.Response.GetResponseStream())
                    using (var errorReader = new StreamReader(errorStream))
                    {
                        errorResponse = errorReader.ReadToEnd();
                    }
                }
                var errPayload = new { type = "error", message = string.IsNullOrEmpty(errorResponse) ? ex.Message : errorResponse };
                context.Response.Write($"data:{serializer.Serialize(errPayload)}\n\n");
                context.Response.Flush();
            }
        }

        /// <summary>
        /// 非流式：发送 JSON 请求体，读取完整响应字符串返回（不加 x-dashscope-sse）。
        /// 关键区别：
        /// - 非流式不设置 x-dashscope-sse 头；
        /// - 可用于直连模型端点、应用/智能体端点、以及 OpenAI 兼容端点（此时请求体按 OpenAI 风格组织，如 model/messages/stream=false）。
        /// - 若调用应用/智能体端点，请在 extraHeaders 中追加 AppRoleId 等业务头。
        /// </summary>
        /// <param name="url">URL</param>
        /// <param name="payload">请求体</param>
        /// <param name="extraHeaders">额外请求头（如 classId/schoolId/studentId/AppRoleId 等）</param>
        /// <returns>响应字符串</returns>
        private static string RequestJson(string url, object payload, Dictionary<string, string> extraHeaders = null)
        {
            string auth = GetAuthorization();
            var serializer = new JavaScriptSerializer();
            string reqJson = serializer.Serialize(payload ?? new { });

            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.Timeout = 1000 * 60 * 60; // 1 小时
            request.ContentType = "application/json";
            if (!string.IsNullOrEmpty(auth))
            {
                request.Headers.Add("Authorization", auth);
            }

            // 支持覆盖 x-dashscope-sse；以及 classId/schoolId/studentId/AppRoleId 等
            if (extraHeaders != null)
            {
                foreach (var kv in extraHeaders)
                {
                    if (!string.IsNullOrEmpty(kv.Key) && kv.Value != null)
                    {
                        request.Headers[kv.Key] = kv.Value; // 支持 classId/schoolId/studentId/AppRoleId 等
                    }
                }
            }

            byte[] data = Encoding.UTF8.GetBytes(reqJson);
            request.ContentLength = data.Length;
            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            try
            {
                // 读取完整响应字符串返回
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var responseStream = response.GetResponseStream())
                using (var reader = new StreamReader(responseStream))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                // 将上游错误原样返回，方便调用方决定是否二次解析
                if (ex.Response != null)
                {
                    using (var errorStream = ex.Response.GetResponseStream())
                    using (var errorReader = new StreamReader(errorStream))
                    {
                        return errorReader.ReadToEnd();
                    }
                }
                return ex.Message;
            }
        }

        /// <summary>
        /// 从配置读取代理服务基础地址，默认 http://192.168.31.34:8100
        /// </summary>
        public static string GetBaseUrl()
        {
            var v = ConfigurationManager.AppSettings["AigcProxyBaseUrl"];
            if (!string.IsNullOrWhiteSpace(v)) return v.TrimEnd('/');
            return "http://192.168.31.34:8100";
        }

        /// <summary>
        /// 从配置读取 Authorization，若未配置则回退到 Utility.AigcAuth（兼容现有）。
        /// </summary>
        public static string GetAuthorization()
        {
            var v = ConfigurationManager.AppSettings["AigcProxyAuth"];
            if (!string.IsNullOrWhiteSpace(v)) return v;
            return "";
        }

        private static string CombineUrl(string baseUrl, string path)
        {
            if (string.IsNullOrEmpty(baseUrl)) return path ?? string.Empty;
            if (string.IsNullOrEmpty(path)) return baseUrl;
            if (baseUrl.EndsWith("/")) baseUrl = baseUrl.TrimEnd('/');
            if (!path.StartsWith("/")) path = "/" + path;
            return baseUrl + path;
        }
    }
}
