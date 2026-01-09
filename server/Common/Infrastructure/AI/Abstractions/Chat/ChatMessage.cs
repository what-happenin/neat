namespace Common.Infrastructure.AI.Abstractions.Chat
{
    /// <summary>
    /// 表示聊天对话中的一条消息。
    /// </summary>
    public class ChatMessage
    {
        /// <summary>
        /// 消息的角色（例如 "system", "user", "assistant"）。
        /// </summary>
        public string Role { get; set; } = "user";

        /// <summary>
        /// 消息的内容文本。
        /// </summary>
        public string Content { get; set; } = string.Empty;
    }
}
