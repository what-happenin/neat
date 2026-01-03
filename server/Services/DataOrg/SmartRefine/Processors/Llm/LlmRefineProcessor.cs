using System;
using System.Threading.Tasks;
using Model.Dtos.DataOrg;
using Model.Dtos.DataOrg.SmartRefine;
using System.Collections.Generic;
using Common.Infrastructure.AI.Abstractions.Chat;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Linq;
using Services.DataOrg.SmartRefine.Constants;
using Common.Infrastructure.AI.Constants;
using Services.DataOrg.SmartRefine.Abstractions;

namespace Services.DataOrg.SmartRefine.Processors.Llm
{
    /// <summary>
    /// 基于大模型 (LLM) 的数据整理处理器
    /// </summary>
    public class LlmRefineProcessor : IRefineProcessor
    {
        private readonly IChatClient _chatClient;
        private readonly ILogger<LlmRefineProcessor> _logger;
        private readonly IPromptBuilder _promptBuilder;
        private readonly IRefineResultParser _resultParser;

        public LlmRefineProcessor(
            IChatClient chatClient, 
            ILogger<LlmRefineProcessor> logger,
            IPromptBuilder promptBuilder,
            IRefineResultParser resultParser)
        {
            _chatClient = chatClient;
            _logger = logger;
            _promptBuilder = promptBuilder;
            _resultParser = resultParser;
        }

        public async Task<RefineResult> ProcessAsync(object rawData, RefineConfig config)
        {
            var result = new RefineResult();

            try
            {
                // 1. 构建 Prompt
                string prompt = _promptBuilder.Build(rawData, config);

                // 2. 调用大模型
                var request = new ChatRequest
                {
                    Messages = new List<ChatMessage>
                    {
                        new() { Role = AiConstants.ChatRoles.System, Content = "你是一个专业的数据处理助手。请按要求处理数据并仅输出 JSON 格式的结果。" },
                        new() { Role = AiConstants.ChatRoles.User, Content = prompt }
                    }
                };

                var response = await _chatClient.ChatAsync(request);
                var content = response.Choices?.FirstOrDefault()?.Message?.Content;

                if (string.IsNullOrWhiteSpace(content))
                {
                    result.IsSuccess = false;
                    result.Issues.Add(new RefineIssue { Code = RefineConstants.IssueCodes.EmptyResponse, Message = "大模型返回内容为空", Severity = "Error" });
                    return result;
                }

                // 3. 解析结果
                try
                {
                    result.Data = _resultParser.Parse(content);
                    result.IsSuccess = true;
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "JSON 解析失败。原始内容: {Content}", content);
                    result.IsSuccess = false;
                    result.Issues.Add(new RefineIssue { Code = RefineConstants.IssueCodes.JsonParseError, Message = "无法解析大模型返回的 JSON 数据", Severity = "Error" });
                    // 保留原始内容以便调试
                    result.Data = content; 
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LLM 处理异常");
                result.IsSuccess = false;
                result.Issues.Add(new RefineIssue { Code = RefineConstants.IssueCodes.SystemError, Message = ex.Message, Severity = "Error" });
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
                string prompt = _promptBuilder.BuildBatch(rawDataList, config);

                // 2. 调用大模型 (使用 Flash 模型提升速度)
                var request = new ChatRequest
                {
                    Model = AiConstants.BailianModels.QwenFlash, 
                    Messages = new List<ChatMessage>
                    {
                        new() { Role = AiConstants.ChatRoles.System, Content = "你是一个专业的数据清洗和标准化专家。请严格按照要求处理数据，并仅输出符合要求的 JSON 数组。" },
                        new() { Role = AiConstants.ChatRoles.User, Content = prompt }
                    }
                };

                var response = await _chatClient.ChatAsync(request);
                var content = response.Choices?.FirstOrDefault()?.Message?.Content;

                if (string.IsNullOrWhiteSpace(content))
                {
                    return CreateFailedResults(rawDataList.Count, RefineConstants.IssueCodes.EmptyResponse, "大模型返回内容为空");
                }

                // 3. 解析结果
                List<object>? processedList = null;
                try
                {
                    processedList = _resultParser.ParseBatch(content, rawDataList.Count);
                }
                catch (Exception ex) // ParseBatch throws Exception if it fails completely
                {
                    _logger.LogWarning(ex, "Batch JSON 解析失败。原始内容: {Content}", content);
                    return CreateFailedResults(rawDataList.Count, RefineConstants.IssueCodes.JsonParseError, "无法解析大模型返回的 JSON 数组");
                }

                if (processedList == null || !processedList.Any())
                {
                     return CreateFailedResults(rawDataList.Count, RefineConstants.IssueCodes.NullResponse, "解析结果为空");
                }

                // 4. 映射结果
                foreach (var item in processedList)
                {
                    results.Add(new RefineResult { IsSuccess = true, Data = item });
                }
                
                // 处理缺失的项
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
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LLM Batch 处理异常");
                return CreateFailedResults(rawDataList.Count, RefineConstants.IssueCodes.SystemError, ex.Message);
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
    }
}
