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

        /// <summary>
        /// 模型思考过程（推理内容），模型不支持时为空
        /// </summary>
        public string? Reasoning { get; set; }

        /// <summary>
        /// 本次实际使用的模型名
        /// </summary>
        public string? Model { get; set; }
    }

    /// <summary>
    /// AI 对话流式事件（SSE）：Type 决定事件名，其余字段按类型择一填充
    /// </summary>
    public class AiChatStreamEventDto
    {
        /// <summary>
        /// 事件类型：reasoning（思考增量）/ content（正文增量）/ done（结束）/ error（错误）
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// 增量文本（reasoning / content 事件）
        /// </summary>
        public string? Delta { get; set; }

        /// <summary>
        /// 本次实际使用的模型名（done 事件）
        /// </summary>
        public string? Model { get; set; }

        /// <summary>
        /// 流式总耗时毫秒（done 事件）
        /// </summary>
        public long? ElapsedMs { get; set; }

        /// <summary>
        /// 错误码（error 事件）
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 错误提示（error 事件）
        /// </summary>
        public string? Message { get; set; }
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
        /// 生成的图片地址列表（已转存到站内存储，转存失败时为供应商原始地址）
        /// </summary>
        public List<string>? Urls { get; set; }
    }
}
