using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Common.Infrastructure.Bailian
{
    /// <summary>
    /// 聊天消息（OpenAI 兼容 messages 结构）
    /// </summary>
    public class BailianMessageDto
    {
        /// <summary>
        /// 角色：system | user | assistant
        /// - system：系统提示词（指导模型行为）
        /// - user：用户输入
        /// - assistant：模型回复（可作为上下文）
        /// </summary>
        [Required]
        public string Role { get; set; } = "user";

        /// <summary>
        /// 文本内容（纯文本）。如需结构化内容（tool 调用等）请在客户端层扩展 payload。
        /// </summary>
        [Required]
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// 聊天请求（通用 DTO；具体端点映射由客户端内部适配）
    /// </summary>
    public class BailianRequestDto
    {
        /// <summary>
        /// 模型标识。为空则由客户端使用默认模型（例如：qwen-max）。
        /// </summary>
        public string? Model { get; set; }

        /// <summary>
        /// 对话消息序列（至少包含一条 user 或 system）。
        /// </summary>
        [Required]
        public List<BailianMessageDto> Messages { get; set; } = [];
    }

    /// <summary>
    /// 聊天响应（最小兼容 OpenAI 的字段）
    /// </summary>
    public class BailianResponseDto
    {
        /// <summary>
        /// 响应 Id（可能为空）
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// 创建时间（Unix 秒）
        /// </summary>
        public long Created { get; set; }

        /// <summary>
        /// 备选回复列表（至少一个）
        /// </summary>
        public List<BailianChoiceDto> Choices { get; set; } = [];

        /// <summary>
        /// Token 使用情况
        /// </summary>
        public BailianUsageDto? Usage { get; set; }
    }

    public class BailianUsageDto
    {
        [JsonProperty("input_tokens")]
        public int InputTokens { get; set; }

        [JsonProperty("output_tokens")]
        public int OutputTokens { get; set; }

        [JsonProperty("total_tokens")]
        public int TotalTokens { get; set; }
    }

    /// <summary>
    /// 单个备选回复
    /// </summary>
    public class BailianChoiceDto
    {
        /// <summary>
        /// 位置索引（从 0 开始）
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 模型回复消息体（assistant）。
        /// </summary>
        public BailianMessageDto? Message { get; set; }

        /// <summary>
        /// 结束原因：stop/length/content_filter 等（可能为空）。
        /// </summary>
        public string? FinishReason { get; set; }
    }

    
}
