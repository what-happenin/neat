using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos.Config
{
    /// <summary>
    /// AI 配置（Config 表 Type='Ai'）
    /// <para>模型选择（默认模型 + 可选白名单）为业务动态配置：后台可改、保存后立即生效。</para>
    /// <para>ApiKey / BaseUrl 等基础设施密钥仍走 appsettings / 环境变量（密钥分离红线），不在此存储。</para>
    /// <para>各模型组内置默认白名单：即使种子未执行/配置行缺失，读取也不会为空，避免后台与调用方拿到空列表。</para>
    /// </summary>
    public class AiConfig
    {
        /// <summary>
        /// 聊天模型组（文本对话，走 Chat Completions）
        /// </summary>
        [Display(Name = "聊天模型组")]
        public AiModelGroupConfig ChatSettings { get; set; } = new()
        {
            DefaultModel = "qwen3.8-flash",
            Models = ["qwen3.8-flash", "qwen3.8-max", "qwen-vl-max"],
        };

        /// <summary>
        /// 视觉理解模型组（图片/视频/OCR/文档理解，走 Chat Completions 多模态）
        /// </summary>
        [Display(Name = "视觉理解模型组")]
        public AiModelGroupConfig VisionSettings { get; set; } = new()
        {
            DefaultModel = "qwen-vl-max",
            Models = ["qwen-vl-max", "qwen3.8-omni"],
        };

        /// <summary>
        /// 文生图模型组
        /// </summary>
        [Display(Name = "生图模型组")]
        public AiModelGroupConfig ImageSettings { get; set; } = new()
        {
            DefaultModel = "qwen-image-2.1-pro",
            Models = ["qwen-image-2.1-pro"],
        };

        /// <summary>
        /// 白名单严格校验开关：true 时请求级 model 不在对应组 Models 返回 400；false 时白名单仅作前端下拉提示
        /// </summary>
        [Display(Name = "白名单严格校验")]
        public bool StrictModelCheck { get; set; }
    }

    /// <summary>
    /// AI 模型组（默认模型 + 可选模型白名单；默认模型必须属于白名单，保存时校验）
    /// </summary>
    public class AiModelGroupConfig
    {
        /// <summary>
        /// 默认模型（必须属于 <see cref="Models"/>；请求级未传 model 时使用）
        /// </summary>
        [Display(Name = "默认模型")]
        public string DefaultModel { get; set; } = string.Empty;

        /// <summary>
        /// 可选模型白名单（前端下拉来源；请求级 model 传参优先于默认模型）
        /// </summary>
        [Display(Name = "可选模型")]
        public List<string> Models { get; set; } = new();
    }
}
