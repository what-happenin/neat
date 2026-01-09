using System.Collections.Generic;

namespace Common.Infrastructure.AI.Abstractions.Chat
{
    /// <summary>
    /// 表示一个通用的聊天请求。
    /// </summary>
    public class ChatRequest
    {
        /// <summary>
        /// 指定使用的模型名称（例如 "qwen-max", "gpt-4"）。
        /// </summary>
        public string? Model { get; set; }

        /// <summary>
        /// 对话消息历史列表。
        /// </summary>
        public List<ChatMessage> Messages { get; set; } = new();

        /// <summary>
        /// 是否启用流式输出。
        /// </summary>
        public bool Stream { get; set; }

        /// <summary>
        /// 其他特定于平台的配置选项（如 Temperature, TopP 等）。
        /// </summary>
        public Dictionary<string, object>? Options { get; set; }
    }
}
