namespace Model.Dtos.DataOrg
{
    public class RefineConfig
    {
        /// <summary>
        /// 处理器类型 (LLM, Rule)
        /// </summary>
        public string ProcessorType { get; set; } = "LLM";

        /// <summary>
        /// 提示词模板 (如果使用 LLM)
        /// </summary>
        public string? PromptTemplate { get; set; }

        /// <summary>
        /// 是否开启严格模式 (开启后若校验失败则标记为 Failed)
        /// </summary>
        public bool StrictMode { get; set; } = false;
    }
}
