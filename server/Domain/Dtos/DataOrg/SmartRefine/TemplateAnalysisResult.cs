using System.Collections.Generic;

namespace Domain.Dtos.DataOrg.SmartRefine
{
    /// <summary>
    /// 模板分析结果
    /// </summary>
    public class TemplateAnalysisResult
    {
        /// <summary>
        /// 是否通过初步校验
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 总体校验消息
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 识别到的字段列表
        /// </summary>
        public List<TemplateField> Fields { get; set; } = new List<TemplateField>();

        /// <summary>
        /// 警告/建议列表
        /// </summary>
        public List<string> Warnings { get; set; } = new List<string>();
    }

    /// <summary>
    /// 模板字段定义
    /// </summary>
    public class TemplateField
    {
        /// <summary>
        /// 字段名 (表头)
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 建议的数据类型 (String, Number, Date, Boolean)
        /// </summary>
        public string DataType { get; set; } = "String";

        /// <summary>
        /// 描述/备注
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 是否必填 (根据是否有空值推断，或者默认非必填)
        /// </summary>
        public bool IsRequired { get; set; } = false;
    }
}
