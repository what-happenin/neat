using System;
using System.Threading.Tasks;
using Model.Dtos.DataOrg;
using System.Collections.Generic;
using Common.Infrastructure.AI.Abstractions.Chat;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Linq;
using System.Text;

namespace Services.DataOrg.SmartRefine.Processors
{
    /// <summary>
    /// 基于大模型 (LLM) 的数据整理处理器
    /// </summary>
    public class LlmRefineProcessor : IRefineProcessor
    {
        private readonly IChatClient _chatClient;
        private readonly ILogger<LlmRefineProcessor> _logger;

        public LlmRefineProcessor(IChatClient chatClient, ILogger<LlmRefineProcessor> logger)
        {
            _chatClient = chatClient;
            _logger = logger;
        }

        public async Task<RefineResult> ProcessAsync(object rawData, RefineConfig config)
        {
            var result = new RefineResult();

            try
            {
                // 1. 构建 Prompt
                string prompt = BuildPrompt(rawData, config);

                // 2. 调用大模型
                var request = new ChatRequest
                {
                    Messages = new List<ChatMessage>
                    {
                        new() { Role = "system", Content = "你是一个专业的数据处理助手。请按要求处理数据并仅输出 JSON 格式的结果。" },
                        new() { Role = "user", Content = prompt }
                    }
                };

                var response = await _chatClient.ChatAsync(request);
                var content = response.Choices?.FirstOrDefault()?.Message?.Content;

                if (string.IsNullOrWhiteSpace(content))
                {
                    result.IsSuccess = false;
                    result.Issues.Add(new RefineIssue { Code = "EmptyResponse", Message = "大模型返回内容为空", Severity = "Error" });
                    return result;
                }

                // 3. 解析结果 (尝试提取 JSON)
                var jsonContent = ExtractJson(content);
                try
                {
                    result.Data = JsonConvert.DeserializeObject<object>(jsonContent);
                    result.IsSuccess = true;
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "JSON 解析失败。原始内容: {Content}", content);
                    result.IsSuccess = false;
                    result.Issues.Add(new RefineIssue { Code = "JsonParseError", Message = "无法解析大模型返回的 JSON 数据", Severity = "Error" });
                    // 保留原始内容以便调试
                    result.Data = content; 
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LLM 处理异常");
                result.IsSuccess = false;
                result.Issues.Add(new RefineIssue { Code = "SystemError", Message = ex.Message, Severity = "Error" });
            }

            return result;
        }

        public async Task<List<RefineResult>> ProcessBatchAsync(List<object> rawDataList, RefineConfig config)
        {
            var results = new List<RefineResult>();
            if (rawDataList == null || !rawDataList.Any()) return results;

            try
            {
                // 1. 构建 Batch Prompt
                string prompt = BuildBatchPrompt(rawDataList, config);

                // 2. 调用大模型 (使用 Flash 模型提升速度)
                var request = new ChatRequest
                {
                    Model = "qwen-flash", 
                    Messages = new List<ChatMessage>
                    {
                        new() { Role = "system", Content = "你是一个专业的数据清洗和标准化专家。请严格按照要求处理数据，并仅输出符合要求的 JSON 数组。" },
                        new() { Role = "user", Content = prompt }
                    }
                };

                var response = await _chatClient.ChatAsync(request);
                var content = response.Choices?.FirstOrDefault()?.Message?.Content;

                if (string.IsNullOrWhiteSpace(content))
                {
                    return CreateFailedResults(rawDataList.Count, "EmptyResponse", "大模型返回内容为空");
                }

                // 3. 解析结果
                var jsonContent = ExtractJson(content);
                List<object>? processedList;
                try
                {
                    processedList = JsonConvert.DeserializeObject<List<object>>(jsonContent);
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Batch JSON 解析失败。原始内容: {Content}", content);
                    // 尝试作为单个对象解析（应对 LLM 偶尔只返回一个对象的情况）
                    try 
                    {
                         var singleObj = JsonConvert.DeserializeObject<object>(jsonContent);
                         if (singleObj != null)
                         {
                             processedList = new List<object> { singleObj };
                         }
                         else 
                         {
                             throw;
                         }
                    }
                    catch
                    {
                        return CreateFailedResults(rawDataList.Count, "JsonParseError", "无法解析大模型返回的 JSON 数组");
                    }
                }

                if (processedList == null)
                {
                     return CreateFailedResults(rawDataList.Count, "NullResponse", "解析结果为空");
                }

                // 4. 映射结果
                // 将所有解析出的结果添加到结果集
                // 如果是 1对1，则正好对应；
                // 如果是 1对多 (OCR)，则 results 数量 > rawDataList 数量，后续 Service 层会处理新增 Item；
                // 如果是 多对多且不匹配，只能按顺序填充 (存在错位风险，建议 BatchSize=1 或要求 LLM 返回结构化映射)
                foreach (var item in processedList)
                {
                    results.Add(new RefineResult { IsSuccess = true, Data = item });
                }
                
                // 处理缺失的项 (如果 LLM 返回数量少于输入数量)
                if (processedList.Count < rawDataList.Count)
                {
                    for (int i = processedList.Count; i < rawDataList.Count; i++)
                    {
                         results.Add(new RefineResult { 
                             IsSuccess = false, 
                             Issues = { new RefineIssue { Message = "Batch processing mismatch: Item missing in response", Severity = "Error" } } 
                         });
                    }
                }
                // 如果 LLM 返回多了（极少情况），忽略多余的
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LLM Batch 处理异常");
                return CreateFailedResults(rawDataList.Count, "SystemError", ex.Message);
            }

            return results;
        }

        private List<RefineResult> CreateFailedResults(int count, string code, string message)
        {
            var list = new List<RefineResult>();
            for (int i = 0; i < count; i++)
            {
                list.Add(new RefineResult
                {
                    IsSuccess = false,
                    Issues = new List<RefineIssue> { new RefineIssue { Code = code, Message = message, Severity = "Error" } }
                });
            }
            return list;
        }

        private string BuildPrompt(object rawData, RefineConfig config)
        {
            // 单条处理 Prompt 逻辑
            var dataJson = JsonConvert.SerializeObject(rawData);
            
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

        private string BuildBatchPrompt(List<object> rawDataList, RefineConfig config)
        {
            var dataJson = JsonConvert.SerializeObject(rawDataList);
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
                sb.AppendLine($"请将输入的【原始数据列表】(共 {rawDataList.Count} 条) 批量整理为符合【目标结构定义】的 JSON 数组。");
                sb.AppendLine();
                sb.AppendLine("【重要规则】");
                sb.AppendLine($"1. 必须返回一个 JSON 数组，且数组长度必须与输入列表长度严格一致（共 {rawDataList.Count} 条），顺序不可打乱。");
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
            if (rawDataList.Count == 1)
            {
                 return $"请批量整理以下数据，纠正错误并标准化的格式。如果数据包含多个条目（如多道题目），请拆分返回。直接返回 JSON 数组。\n数据: {dataJson}";
            }
            return $"请批量整理以下数据，纠正错误并标准化的格式。直接返回 JSON 数组，数组长度必须与输入一致 (共 {rawDataList.Count} 条)。\n数据: {dataJson}";
        }

        private void AppendCommonRules(StringBuilder sb)
        {
            sb.AppendLine("3. 数据清洗标准：");
            sb.AppendLine("   - 移除所有首尾空格和不可见控制字符。");
            sb.AppendLine("   - 全角字符转换为半角字符 (如 '１' -> '1', 'Ａ' -> 'A')。");
            sb.AppendLine("   - 无效值 (如 'null', 'NULL', 'N/A', '无', '-') 统一转换为 JSON null。");
            sb.AppendLine("   - 日期格式尽量标准化为 YYYY-MM-DD 或 YYYY-MM-DD HH:mm:ss。");
        }

        private string ExtractJson(string content)
        {
            content = content.Trim();
            // 移除 Markdown 代码块标记
            if (content.StartsWith("```json"))
            {
                content = content.Substring(7);
            }
            else if (content.StartsWith("```"))
            {
                content = content.Substring(3);
            }

            if (content.EndsWith("```"))
            {
                content = content.Substring(0, content.Length - 3);
            }

            return content.Trim();
        }
    }
}
