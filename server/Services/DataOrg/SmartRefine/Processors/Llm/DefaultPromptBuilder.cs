using System.Collections.Generic;
using System.Linq;
using System.Text;
using Domain.Dtos.DataOrg.SmartRefine;
using Newtonsoft.Json;
using Services.DataOrg.SmartRefine.Abstractions;

namespace Services.DataOrg.SmartRefine.Processors.Llm
{
    public class DefaultPromptBuilder : IPromptBuilder
    {
        public string Build(object data, RefineConfig config)
        {
            // 单条处理 Prompt 逻辑
            var dataJson = JsonConvert.SerializeObject(data);
            
            // 1. 优先使用自定义 Prompt 模板
            var template = config.PromptTemplate;
            if (!string.IsNullOrWhiteSpace(template))
            {
                if (template.Contains("{data}"))
                {
                    return template.Replace("{data}", dataJson);
                }
                return $"{template}\n数据: {dataJson}";
            }

            // 2. 结构化映射 Prompt
            if (config.TargetFields != null && config.TargetFields.Any())
            {
                var sb = new StringBuilder();
                sb.AppendLine("请将输入的原始数据映射并整理为目标结构。");
                AppendCommonRules(sb); // 复用规则
                sb.AppendLine();
                sb.AppendLine("【目标结构定义】");
                
                foreach (var field in config.TargetFields)
                {
                    var req = field.IsRequired ? "(必填)" : "(选填)";
                    var desc = string.IsNullOrWhiteSpace(field.Description) ? "" : $" - {field.Description}";
                    sb.AppendLine($"- {field.Name} [{field.DataType}] {req}{desc}");
                }

                sb.AppendLine();
                sb.AppendLine("【输入数据】");
                sb.AppendLine(dataJson);
                
                return sb.ToString();
            }

            // 3. 默认 Prompt
            return $"请整理以下数据，纠正错误并标准化的格式。直接返回 JSON 对象。\n数据: {dataJson}";
        }

        public string BuildBatch(List<object> data, RefineConfig config)
        {
            var dataJson = JsonConvert.SerializeObject(data);
            string? prompt = config.PromptTemplate;

            // 1. 自定义模板
            if (!string.IsNullOrWhiteSpace(prompt))
            {
                if (prompt.Contains("{data}"))
                    return prompt.Replace("{data}", dataJson);
                else
                    return $"{prompt}\n数据: {dataJson}";
            }
            
            // 2. 结构化映射 Prompt (核心优化点)
            if (config.TargetFields != null && config.TargetFields.Any())
            {
                var sb = new StringBuilder();
                sb.AppendLine("你是一个专业的数据清洗和标准化助手。");
                sb.AppendLine($"请将输入的【原始数据列表】(共 {data.Count} 条) 批量整理为符合【目标结构定义】的 JSON 数组。");
                sb.AppendLine();
                sb.AppendLine("【重要规则】");
                sb.AppendLine($"1. 必须返回一个 JSON 数组，且数组长度必须与输入列表长度严格一致（共 {data.Count} 条），顺序不可打乱。");
                sb.AppendLine("2. 仅返回目标结构中定义的字段，严格剔除无关字段。");
                AppendCommonRules(sb); // 插入通用清洗规则
                sb.AppendLine("4. 数据类型转换：严格按照目标字段定义的类型进行转换。");
                sb.AppendLine();
                sb.AppendLine("【目标结构定义】");
                
                foreach (var field in config.TargetFields)
                {
                    var req = field.IsRequired ? "(必填)" : "(选填)";
                    var desc = string.IsNullOrWhiteSpace(field.Description) ? "" : $" - {field.Description}";
                    sb.AppendLine($"- {field.Name} [{field.DataType}] {req}{desc}");
                }

                sb.AppendLine();
                sb.AppendLine("【输入数据列表】");
                sb.AppendLine(dataJson);
                
                return sb.ToString();
            }

            // 3. 默认 Prompt
            if (data.Count == 1)
            {
                 return $"请批量整理以下数据，纠正错误并标准化的格式。如果数据包含多个条目（如多道题目），请拆分返回。直接返回 JSON 数组。\n数据: {dataJson}";
            }
            return $"请批量整理以下数据，纠正错误并标准化的格式。直接返回 JSON 数组，数组长度必须与输入一致 (共 {data.Count} 条)。\n数据: {dataJson}";
        }

        private void AppendCommonRules(StringBuilder sb)
        {
            sb.AppendLine("3. 数据清洗标准：");
            sb.AppendLine("   - 移除所有首尾空格和不可见控制字符。");
            sb.AppendLine("   - 全角字符转换为半角字符 (如 '１' -> '1', 'Ａ' -> 'A')。");
            sb.AppendLine("   - 无效值 (如 'null', 'NULL', 'N/A', '无', '-') 统一转换为 JSON null。");
            sb.AppendLine("   - 日期格式尽量标准化为 YYYY-MM-DD 或 YYYY-MM-DD HH:mm:ss。");
        }
    }
}
