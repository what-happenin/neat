namespace Domain.Dtos.Ai
{
    /// <summary>
    /// AI 对话消息（role: system/user/assistant）
    /// </summary>
    public class AiChatMessageDto
    {
        /// <summary>
        /// 消息角色（缺省 user）
        /// </summary>
        public string? Role { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string? Content { get; set; }
    }

    /// <summary>
    /// AI 对话请求
    /// </summary>
    public class AiChatRequestDto
    {
        /// <summary>
        /// 模型名称（缺省用服务端默认模型）
        /// </summary>
        public string? Model { get; set; }

        /// <summary>
        /// 对话消息历史（最后一条为用户输入）
        /// </summary>
        public List<AiChatMessageDto>? Messages { get; set; }
    }

    /// <summary>
    /// AI 对话响应
    /// </summary>
    public class AiChatResponseDto
    {
        /// <summary>
        /// 助手回复内容
        /// </summary>
        public string? Content { get; set; }
    }

    /// <summary>
    /// AI 文生图请求
    /// </summary>
    public class AiImageRequestDto
    {
        /// <summary>
        /// 图片描述（必填）
        /// </summary>
        public string? Prompt { get; set; }

        /// <summary>
        /// 图片尺寸（如 1024*1024，缺省服务端决定）
        /// </summary>
        public string? Size { get; set; }
    }

    /// <summary>
    /// AI 文生图响应
    /// </summary>
    public class AiImageResponseDto
    {
        /// <summary>
        /// 生成的图片 URL 列表
        /// </summary>
        public List<string>? Urls { get; set; }
    }
}