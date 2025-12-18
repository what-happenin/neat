using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Infrastructure.AI.Bailian;
using Common.Infrastructure.Bailian;
using Common.Infrastructure.BackgroundJobs;
using Common.Infrastructure.Parsing;
using Common.Infrastructure.Storage;
using IServices;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Model.Models.System.Enums;
using Services.Testing.Qo;

namespace Services.BackgroundJobs.Jobs.Testing
{
    /// <summary>
    /// QO 题目整理任务后台处理器
    /// 流程：读取 FileAsset → DocxParser 解析 → AI 识别 → 质量检查 → 生成 JobItem → 更新进度
    /// </summary>
    public class ProcessQoJob
    {
        private readonly ILogger<ProcessQoJob> _logger;
        private readonly IJobService _jobService;
        private readonly IFileAssetService _fileAssetService;
        private readonly IFileStorage _fileStorage;
        private readonly IDocxParser _docxParser;
        private readonly IBailianClient _bailianClient;

        public ProcessQoJob(
            ILogger<ProcessQoJob> logger,
            IJobService jobService,
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IDocxParser docxParser,
            IBailianClient bailianClient)
        {
            _logger = logger;
            _jobService = jobService;
            _fileAssetService = fileAssetService;
            _fileStorage = fileStorage;
            _docxParser = docxParser;
            _bailianClient = bailianClient;
        }

        /// <summary>
        /// 执行任务处理（Hangfire 调用入口）
        /// </summary>
        public async Task ExecuteAsync(long jobId, List<long> fileAssetIds)
        {
            await SafeJobRunner.RunAsync(async () =>
            {
                _logger.LogInformation("开始处理 QO 任务 {JobId}，文件数量：{Count}", jobId, fileAssetIds.Count);

                // 1. 更新任务状态为 Running
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Running, startedAt: DateTime.Now);

                var allSegments = new List<(long FileAssetId, string Segment)>();
                var succeeded = 0;
                var failed = 0;

                try
                {
                    // 2. 读取并解析所有文件
                    foreach (var assetId in fileAssetIds)
                    {
                        try
                        {
                            var segments = await ParseFileAsync(assetId);
                            allSegments.AddRange(segments.Select(s => (assetId, s)));
                            _logger.LogInformation("文件 {AssetId} 解析成功，段落数：{Count}", assetId, segments.Count);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "文件 {AssetId} 解析失败", assetId);
                            // 解析失败不中断整体流程，继续处理其他文件
                        }
                    }

                    // 3. 更新任务总数为实际段落数
                    var total = allSegments.Count;
                    if (total == 0)
                    {
                        await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, finishedAt: DateTime.Now);
                        _logger.LogWarning("任务 {JobId} 无有效段落，标记为失败", jobId);
                        return;
                    }

                    // 更新总数
                    await _jobService.SetJobTotalAsync(jobId, total);
                    await _jobService.UpdateJobProgressAsync(jobId, 0, 0, 0);

                    // 4. 批量创建 JobItem（每个段落一个）
                    var payloads = allSegments.Select(s => JsonConvert.SerializeObject(new
                    {
                        fileAssetId = s.FileAssetId,
                        segment = s.Segment
                    })).ToList();

                    var items = await _jobService.CreateJobItemsAsync(jobId, payloads);
                    _logger.LogInformation("任务 {JobId} 创建了 {Count} 个明细项", jobId, items.Count);

                    // 5. 逐个处理段落：AI 识别 → 质量检查 → 更新 JobItem
                    for (int i = 0; i < items.Count; i++)
                    {
                        var item = items[i];
                        var segment = allSegments[i].Segment;

                        try
                        {
                            // AI 识别
                            var resultJson = await RecognizeQuestionAsync(segment);

                            // 质量检查
                            var issues = QualityChecker.Check(resultJson);
                            var issuesJson = issues.Count > 0 ? JsonConvert.SerializeObject(issues) : null;

                            // 判断是否成功
                            var isValid = QualityChecker.IsMinimallyValid(resultJson);
                            var status = isValid ? JobItemStatus.Succeeded : JobItemStatus.Failed;

                            // 更新 JobItem
                            await _jobService.UpdateJobItemAsync(
                                item.Id,
                                status,
                                resultJson,
                                issuesJson,
                                DateTime.Now);

                            if (isValid)
                            {
                                succeeded++;
                            }
                            else
                            {
                                failed++;
                            }

                            _logger.LogInformation("段落 {Index}/{Total} 处理完成，状态：{Status}", i + 1, items.Count, status);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "段落 {Index}/{Total} 处理失败", i + 1, items.Count);
                            await _jobService.UpdateJobItemAsync(
                                item.Id,
                                JobItemStatus.Failed,
                                null,
                                JsonConvert.SerializeObject(new[] { $"处理异常：{ex.Message}" }),
                                DateTime.Now);
                            failed++;
                        }

                        // 更新进度
                        var progress = (int)((i + 1) * 100.0 / items.Count);
                        await _jobService.UpdateJobProgressAsync(jobId, succeeded, failed, progress);
                    }

                    // 6. 更新任务最终状态
                    var finalStatus = failed == 0 ? JobStatus.Succeeded :
                                     succeeded > 0 ? JobStatus.PartiallySucceeded :
                                     JobStatus.Failed;

                    await _jobService.UpdateJobStatusAsync(jobId, finalStatus, finishedAt: DateTime.Now);
                    await _jobService.UpdateJobProgressAsync(jobId, succeeded, failed, 100);

                    _logger.LogInformation("任务 {JobId} 处理完成，成功：{Succeeded}，失败：{Failed}，状态：{Status}",
                        jobId, succeeded, failed, finalStatus);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "任务 {JobId} 处理异常", jobId);
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, finishedAt: DateTime.Now);
                    throw;
                }

            }, _logger, nameof(ProcessQoJob));
        }

        /// <summary>
        /// 解析文件为段落列表
        /// </summary>
        private async Task<List<string>> ParseFileAsync(long fileAssetId)
        {
            var asset = await _fileAssetService.GetByIdAsync(fileAssetId) 
                ?? throw new Exception($"文件资产 {fileAssetId} 不存在");

            // 读取文件流
            var stream = await _fileStorage.GetAsync(asset.Path);
            if (stream == null)
            {
                throw new Exception($"文件 {asset.Path} 不存在或无法读取");
            }

            // 解析 docx
            var segments = await _docxParser.ParseToSegmentsAsync(stream);
            return segments.ToList();
        }

        /// <summary>
        /// AI 识别题目（调用百炼）
        /// </summary>
        private async Task<string> RecognizeQuestionAsync(string segment)
        {
            try
            {
                var request = new BailianRequestDto
                {
                    Model = "qwen-max", // 使用高性能模型
                    Messages = new List<BailianMessageDto>
                    {
                        new BailianMessageDto
                        {
                            Role = "system",
                            Content = BuildSystemPrompt()
                        },
                        new BailianMessageDto
                        {
                            Role = "user",
                            Content = $"请识别以下题目：\n\n{segment}"
                        }
                    }
                };

                var response = await _bailianClient.ChatAsync(request);

                // 提取识别结果
                var content = response.Choices?.FirstOrDefault()?.Message?.Content;
                if (string.IsNullOrWhiteSpace(content))
                {
                    throw new Exception("AI 返回内容为空");
                }

                // 尝试解析 JSON（AI 应返回 JSON 格式）
                var result = ExtractJsonFromResponse(content);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 识别失败，段落：{Segment}", segment.Substring(0, Math.Min(100, segment.Length)));
                // 返回失败标记的 JSON
                return JsonConvert.SerializeObject(new
                {
                    type = "",
                    stem = segment,
                    answer = "",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// 构建系统提示词
        /// </summary>
        private string BuildSystemPrompt()
        {
            return @"你是一个专业的题目识别助手。请从用户提供的文本中识别题目信息，并以 JSON 格式返回。

要求：
1. 识别题型（type）：单选、多选、判断、填空、简答
2. 提取题干（stem）
3. 提取选项（options 数组或 optionA-optionD）
4. 提取答案（answer）
5. 提取解析（analysis，可选）
6. 提取难度（difficulty，可选）
7. 提取知识点（knowledgePoints，可选）
8. 提取分值（score，可选）

返回格式示例：
```json
{
  ""type"": ""单选"",
  ""stem"": ""题目内容"",
  ""options"": [""选项A"", ""选项B"", ""选项C"", ""选项D""],
  ""answer"": ""A"",
  ""analysis"": ""解析内容"",
  ""difficulty"": ""中等"",
  ""knowledgePoints"": ""知识点1,知识点2"",
  ""score"": 5
}
```

注意：
- 只返回 JSON，不要包含其他说明文字
- 如果某些字段无法识别，可以留空或省略
- 答案格式：单选用字母（A/B/C/D），多选用逗号分隔（A,B,C），判断用（正确/错误 或 对/错），填空和简答直接填写答案";
        }

        /// <summary>
        /// 从 AI 响应中提取 JSON（处理可能包含 markdown 代码块的情况）
        /// </summary>
        private string ExtractJsonFromResponse(string content)
        {
            // 尝试直接解析
            try
            {
                var jo = JObject.Parse(content);
                return content;
            }
            catch
            {
                //// 尝试提取 ```json ... ``` 中的内容
                //var jsonMatch = System.Text.RegularExpressions.Regex.Match(
                //    content,
                //    @"```(?:json)?\s*(\{[\s\S]*?\})\s*```",
                //    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                //if (jsonMatch.Success)
                //{
                //    return jsonMatch.Groups[1].Value.Trim();
                //}

                //// 尝试提取第一个 { ... } 块
                //var braceMatch = System.Text.RegularExpressions.Regex.Match(
                //    content,
                //    @"\{[\s\S]*?\}");

                //if (braceMatch.Success)
                //{
                //    return braceMatch.Value;
                //}

                throw new Exception("无法从 AI 响应中提取有效 JSON");
            }
        }
    }
}

