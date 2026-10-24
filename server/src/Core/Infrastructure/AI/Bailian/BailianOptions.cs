namespace Core.Infrastructure.AI.Bailian
{
    /// <summary>
    /// 百炼（Model Studio / DashScope）客户端配置项。
    /// 建议在 appsettings.json 中配置：
    /// {
    ///   "Bailian": {
    ///     "BaseUrl": "https://dashscope.aliyuncs.com",
    ///     "ApiKey": "sk-xxxxx",
    ///     "DefaultModel": "qwen-max",   // 对话模型
    ///     "ImageModel": "wanx-v1"       // 文生图模型（需支持 text2image 任务）
    ///   }
    /// }
    /// </summary>
    public class BailianOptions
    {
        /// <summary>
        /// 网关基础地址（默认：https://dashscope.aliyuncs.com）
        /// 如需自建网关/代理，可改为内部地址。
        /// </summary>
        public string? BaseUrl { get; set; }

        /// <summary>
        /// API Key（以 sk- 开头）。将以 Bearer {ApiKey} 形式放到 Authorization 头中。
        /// </summary>
        public string? ApiKey { get; set; }

        /// <summary>
        /// 默认模型（例如：qwen-max / qwen-plus / qwen-turbo 等，仅用于对话）。
        /// </summary>
        public string? DefaultModel { get; set; }

        /// <summary>
        /// 文生图模型（如 wanx-v1；未配置时生图器兜底 wanx-v1，不复用 DefaultModel——对话模型不支持 text2image）。
        /// </summary>
        public string? ImageModel { get; set; }
    }
}
