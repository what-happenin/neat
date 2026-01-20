using System.Collections.Generic;

namespace Domain.Dtos.DataOrg.SmartRefine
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
        /// 目标字段结构 (用于指导 AI 映射)
        /// </summary>
        public List<TemplateField> TargetFields { get; set; } = new();

        /// <summary>
        /// 是否开启严格模式 (开启后若校验失败则标记为 Failed)
        /// </summary>
        public bool StrictMode { get; set; } = false;

        /// <summary>
        /// 模板名称 (快照)
        /// </summary>
        public string? TemplateName { get; set; }
    }
}
