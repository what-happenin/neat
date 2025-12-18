using System.ComponentModel.DataAnnotations;

namespace Common.Infrastructure.Bailian
{
    /// <summary>
    /// AIGC 对接配置项（通过 Options 绑定 appsettings）
    /// </summary>
    public class BailianOptions
    {
        /// <summary>
        /// 基础地址，如：https://dashscope.aliyuncs.com/ 或 https://bailian.aliyun.com/api/
        /// </summary>
        [Required]
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// API Key（阿里云百炼访问令牌）
        /// </summary>
        [Required]
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// 默认模型标识（按实际百炼模型名填，如 qwen-turbo 等）
        /// </summary>
        public string? DefaultModel { get; set; }

        /// <summary>
        /// 工作空间/租户等（如有）
        /// </summary>
        public string? Workspace { get; set; }

        /// <summary>
        /// 超时秒数
        /// </summary>
        public int TimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// 聊天接口路径（允许配置覆盖，默认兼容 /v1/chat/completions 风格）
        /// </summary>
        public string ChatPath { get; set; } = "/v1/chat/completions";
    }
}