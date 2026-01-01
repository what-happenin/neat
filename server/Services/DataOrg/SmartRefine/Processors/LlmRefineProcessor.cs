using System;
using System.Threading.Tasks;
using Model.Dtos.DataOrg;
using System.Collections.Generic;
using Common.Infrastructure.AI.Bailian;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Linq;
using Common.Infrastructure.Bailian;

namespace Services.DataOrg.SmartRefine.Processors
{
    /// <summary>
    /// 基于大模型 (LLM) 的数据整理处理器
    /// </summary>
    public class LlmRefineProcessor : IRefineProcessor
    {
        private readonly IBailianClient _bailianClient;
        private readonly ILogger<LlmRefineProcessor> _logger;

        public LlmRefineProcessor(IBailianClient bailianClient, ILogger<LlmRefineProcessor> logger)
        {
            _bailianClient = bailianClient;
            _logger = logger;
        }

        public async Task<RefineResult> ProcessAsync(object rawData, RefineConfig config)
        {
            var result = new RefineResult();

            try
            {
                // 1. 构建 Prompt
                string prompt = BuildPrompt(rawData, config);

                // 2. 调用百炼大模型
                var request = new BailianRequestDto
                {
                    Messages = new List<BailianMessageDto>
                    {
                        new() { Role = "system", Content = "你是一个专业的数据处理助手。请按要求处理数据并仅输出 JSON 格式的结果。" },
                        new() { Role = "user", Content = prompt }
                    }
                };

                var response = await _bailianClient.ChatAsync(request);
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
                // 1. 构建 Prompt
                string dataJson = JsonConvert.SerializeObject(rawDataList);
                string? prompt = config.PromptTemplate;

                if (string.IsNullOrWhiteSpace(prompt))
                {
                    prompt = $"请批量整理以下数据，纠正错误并标准化的格式。直接返回 JSON 数组，数组长度必须与输入一致。\n数据: {dataJson}";
                }
                else
                {
                    if (prompt.Contains("{data}"))
                        prompt = prompt.Replace("{data}", dataJson);
                    else
                        prompt = $"{prompt}\n数据: {dataJson}";
                }

                // 2. 调用百炼大模型
                var request = new BailianRequestDto
                {
                    Messages = new List<BailianMessageDto>
                    {
                        new() { Role = "system", Content = "你是一个专业的数据处理助手。请按要求处理数据并仅输出 JSON 格式的结果 (JSON Array)。确保返回的数组长度与输入数据一致。" },
                        new() { Role = "user", Content = prompt }
                    }
                };

                var response = await _bailianClient.ChatAsync(request);
                var content = response.Choices?.FirstOrDefault()?.Message?.Content;

                if (string.IsNullOrWhiteSpace(content))
                {
                    // 全部标记为失败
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
                    return CreateFailedResults(rawDataList.Count, "JsonParseError", "无法解析大模型返回的 JSON 数组");
                }

                if (processedList == null)
                {
                     return CreateFailedResults(rawDataList.Count, "NullResponse", "解析结果为空");
                }

                // 4. 映射结果
                // 如果长度不一致，尝试对齐 (Min length)
                int count = Math.Min(rawDataList.Count, processedList.Count);
                for (int i = 0; i < count; i++)
                {
                    results.Add(new RefineResult { IsSuccess = true, Data = processedList[i] });
                }
                
                // 处理缺失的项
                if (processedList.Count < rawDataList.Count)
                {
                    for (int i = processedList.Count; i < rawDataList.Count; i++)
                    {
                         results.Add(new RefineResult { IsSuccess = false, Issues = { new RefineIssue { Message = "Batch processing mismatch: Item missing in response", Severity = "Error" } } });
                    }
                }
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
            var dataJson = JsonConvert.SerializeObject(rawData);
            var template = config.PromptTemplate;

            if (string.IsNullOrWhiteSpace(template))
            {
                // 默认 Prompt
                return $"请整理以下数据，纠正错误并标准化的格式。直接返回 JSON 对象。\n数据: {dataJson}";
            }

            // 简单的模板替换
            // 假设模板中包含 {data} 占位符，或者直接拼接
            if (template.Contains("{data}"))
            {
                return template.Replace("{data}", dataJson);
            }

            return $"{template}\n数据: {dataJson}";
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
