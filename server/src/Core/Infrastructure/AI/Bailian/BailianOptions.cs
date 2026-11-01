namespace Core.Infrastructure.AI.Bailian
{
    /// <summary>
    /// 百炼（Model Studio / DashScope）客户端配置项（仅基础设施密钥与端点，模型选择走数据库动态配置）。
    /// 建议在 appsettings.json 中配置：
    /// {
    ///   "Bailian": {
    ///     "BaseUrl": "https://dashscope.aliyuncs.com",
    ///     "ApiKey": "sk-xxxxx"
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
    }
}