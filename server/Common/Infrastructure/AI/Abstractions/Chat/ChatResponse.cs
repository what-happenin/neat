using System.Collections.Generic;

namespace Common.Infrastructure.AI.Abstractions.Chat
{
    /// <summary>
    /// 表示聊天模型的响应结果。
    /// </summary>
    public class ChatResponse
    {
        /// <summary>
        /// 响应的唯一标识符。
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// 生成的选择列表（通常是一个，除非请求了多个候选）。
        /// </summary>
        public List<ChatChoice> Choices { get; set; } = new();

        /// <summary>
        /// Token 使用情况统计。
        /// </summary>
        public ChatUsage? Usage { get; set; }
    }

    /// <summary>
    /// 表示响应中的一个生成选择。
    /// </summary>
    public class ChatChoice
    {
        /// <summary>
        /// 索引位置。
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 生成的消息内容。
        /// </summary>
        public ChatMessage? Message { get; set; }

        /// <summary>
        /// 生成结束的原因（例如 "stop", "length"）。
        /// </summary>
        public string? FinishReason { get; set; }
    }

    /// <summary>
    /// Token 使用统计。
    /// </summary>
    public class ChatUsage
    {
        /// <summary>
        /// 输入/提示词的 Token 数量。
        /// </summary>
        public int PromptTokens { get; set; }

        /// <summary>
        /// 输出/生成的 Token 数量。
        /// </summary>
        public int CompletionTokens { get; set; }

        /// <summary>
        /// 总 Token 数量。
        /// </summary>
        public int TotalTokens { get; set; }
    }
}
