using System.ComponentModel.DataAnnotations;

namespace Common.Infrastructure.Bailian
{
    /// <summary>
    /// 聊天消息
    /// </summary>
    public class BailianMessageDto
    {
        [Required]
        public string Role { get; set; } = "user"; // user/assistant/system

        [Required]
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>
    /// 聊天请求
    /// 说明：字段命名尽量遵循通用风格，适配时在 Client 内部做映射
    /// </summary>
    public class BailianRequestDto
    {
        /// <summary>
        /// 模型标识（可空则使用默认模型）
        /// </summary>
        public string? Model { get; set; }

        /// <summary>
        /// 对话消息序列
        /// </summary>
        [Required]
        public List<BailianMessageDto> Messages { get; set; } = [];
    }

    /// <summary>
    /// 聊天响应
    /// </summary>
    public class BailianResponseDto
    {
        public string? Id { get; set; }
        public long Created { get; set; }
        public List<BailianChoiceDto> Choices { get; set; } = [];
    }

    public class BailianChoiceDto
    {
        public int Index { get; set; }
        public BailianMessageDto? Message { get; set; }
        public string? FinishReason { get; set; }
    }
}