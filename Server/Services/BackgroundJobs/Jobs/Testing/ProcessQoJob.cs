using System;
using Common.Infrastructure.Cache;
using Common.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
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
using Model.ViewModels.Testing;
using Common.Infrastructure.Urls;
using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Constants;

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
        private readonly IRealtimeService _realtimeService;

        public ProcessQoJob(
            ILogger<ProcessQoJob> logger,
            IJobService jobService,
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IDocxParser docxParser,
            IBailianClient bailianClient,
            IRealtimeService realtimeService)
        {
            _logger = logger;
            _jobService = jobService;
            _fileAssetService = fileAssetService;
            _fileStorage = fileStorage;
            _docxParser = docxParser;
            _bailianClient = bailianClient;
            _realtimeService = realtimeService;
        }

        /// <summary>
        /// 执行任务处理（Hangfire 调用入口）
        /// </summary>
        public async Task ExecuteAsync(long jobId, List<long> fileAssetIds)
        {
            await SafeJobRunner.RunAsync(async () =>
            {
                _logger.LogInformation("开始处理 QO 任务 {JobId}，文件数量：{Count}", jobId, fileAssetIds.Count);

                // 获取任务信息以获取 UserId
                var jobInfo = await _jobService.GetAsync(jobId);
                var userId = jobInfo?.CreateId.ToString() ?? "";

                // 发送开始通知
                if (!string.IsNullOrEmpty(userId))
                {
                    _logger.LogInformation("Sending job.started event to user {UserId} for Job {JobId}", userId, jobId);
                    await _realtimeService.SendToUserAsync(userId, RealtimeConstants.EventJobStarted, new { jobId, status = "Running" });
                }

                // 1. 更新任务状态为 Running
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Running, startedAt: DateTime.Now);

                var allSegments = new List<(long FileAssetId, string Segment)>();
                var succeeded = 0;
                var failed = 0;

                try
                {
                    // 2. 读取并解析所有文件
                    // TODO[P1]: 并发与速率限制（MVP：串行处理；后续可引入 SemaphoreSlim 限制并发、或在OSS端施加QPS阈值并加指数退避重试）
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

                        // 发送进度通知
                        if (!string.IsNullOrEmpty(userId))
                        {
                            // 仅每 5% 或完成时记录一次日志，避免刷屏
                            if (progress % 5 == 0 || i == items.Count - 1)
                            {
                                _logger.LogInformation("Sending job.progress event to user {UserId} for Job {JobId}: {Progress}%", userId, jobId, progress);
                            }
                            await _realtimeService.SendToUserAsync(userId, RealtimeConstants.EventJobProgress, new
                            {
                                jobId,
                                progress,
                                succeeded,
                                failed,
                                total = items.Count
                            });
                        }
                    }

                    // 6. 更新任务最终状态
                    var finalStatus = failed == 0 ? JobStatus.Succeeded :
                                     succeeded > 0 ? JobStatus.PartiallySucceeded :
                                     JobStatus.Failed;

                    await _jobService.UpdateJobStatusAsync(jobId, finalStatus, finishedAt: DateTime.Now);
                    await _jobService.UpdateJobProgressAsync(jobId, succeeded, failed, 100);

                    _logger.LogInformation("任务 {JobId} 处理完成，成功：{Succeeded}，失败：{Failed}，状态：{Status}",
                        jobId, succeeded, failed, finalStatus);

                    // 发送完成通知
                    if (!string.IsNullOrEmpty(userId))
                    {
                        _logger.LogInformation("Sending job.completed event to user {UserId} for Job {JobId}", userId, jobId);
                        await _realtimeService.SendToUserAsync(userId, RealtimeConstants.EventJobCompleted, new
                        {
                            jobId,
                            status = finalStatus.ToString(),
                            succeeded,
                            failed,
                            total = items.Count
                        });
                    }

                    // 7. 清理源文件与资产记录（最简策略：任务结束即删除）
                    foreach (var assetId in fileAssetIds)
                    {
                        try
                        {
                            var asset = await _fileAssetService.GetByIdAsync(assetId);
                            if (asset == null) continue;
                            // 解析对象键（兼容绝对URL），按对象键删除存储文件
                            var key = PathKeyHelper.ToObjectKey(asset.Path);
                            await _fileStorage.DeleteAsync(key);
                            // 删除资产记录（幂等）
                            await _fileAssetService.DeleteAsync(asset.Id);
                            _logger.LogInformation("任务 {JobId} 已清理资产 {AssetId}（{Key}）", jobId, assetId, key);
                        }
                        catch (Exception cleanEx)
                        {
                            _logger.LogWarning(cleanEx, "任务 {JobId} 清理资产 {AssetId} 失败，稍后可人工处理", jobId, assetId);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "任务 {JobId} 处理异常", jobId);
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, finishedAt: DateTime.Now);

                    // 发送失败通知
                    // 注意：这里假设 userId 在作用域内。如果因为作用域问题无法访问，需要重新获取
                    var jobFail = await _jobService.GetAsync(jobId);
                    var userIdFail = jobFail?.CreateId.ToString();

                    if (!string.IsNullOrEmpty(userIdFail))
                    {
                        await _realtimeService.SendToUserAsync(userIdFail, RealtimeConstants.EventJobFailed, new { jobId, error = ex.Message });
                    }

                    throw;
                }
                // TODO:这里需要jobname后续优化
            }, _logger, jobId.ToString());

        }

        /// <summary>
        /// 解析文件为段落列表
        /// </summary>
        private async Task<List<string>> ParseFileAsync(long fileAssetId)
        {
            var asset = await _fileAssetService.GetByIdAsync(fileAssetId) 
                ?? throw new Exception($"文件资产 {fileAssetId} 不存在");
            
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
        /// AI 识别题目（调用百炼），返回“规范化后的对象 JSON”
        /// TODO: [P3] 提示词优化：强约束仅输出纯 JSON、必填字段（type/answer），减少代码块与说明文本 
        /// </summary>
        private async Task<string> RecognizeQuestionAsync(string segment)
        {
            try
            {
                var request = new BailianRequestDto
                {
                    Model = "qwen-max",
                    Messages = new List<BailianMessageDto>
                    {
                        new BailianMessageDto { Role = "system", Content = BuildSystemPrompt() },
                        new BailianMessageDto { Role = "user",   Content = $"请识别以下题目：\n\n{segment}" }
                    }
                };

                var response = await _bailianClient.ChatAsync(request);

                var content = response.Choices?.FirstOrDefault()?.Message?.Content;
                if (string.IsNullOrWhiteSpace(content))
                    throw new Exception("AI 返回内容为空");

                // 1) 提取 JSON（容错）→ 2) 标准化对象 → 3) 序列化为规范 JSON
                var extracted = ExtractJsonFromResponse(content);
                var normalized = RecognizedQuestionNormalizer.Normalize(extracted, rawText: segment);
                var resultJson = RecognizedQuestionNormalizer.ToNormalizedJson(normalized);
                return resultJson;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 识别失败，段落：{Segment}", segment.Substring(0, Math.Min(100, segment.Length)));
                // 返回与前端同构的“失败占位”结构
                var fallback = new QoRecognizedQuestionDto
                {
                    type = "",
                    stem = segment,
                    options = null,
                    answer = "",
                    analysis = null,
                    difficulty = null,
                    knowledgePoints = null,
                    score = null,
                    meta = new QoRecognizedMeta { schemaVersion = "qo.v1", rawText = segment }
                };
                return JsonConvert.SerializeObject(fallback);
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
        /// 从 AI 响应中提取 JSON（兼容 markdown 代码块、带前后缀说明、嵌套大括号）
        /// </summary>
        private string ExtractJsonFromResponse(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new Exception("AI 返回内容为空");

            // 1) 快速路径：去除首尾空白后直接判断是否为 JSON 文本
            var trimmed = content.Trim();
            if (trimmed.StartsWith("{") || trimmed.StartsWith("["))
            {
                TryEnsureJson(trimmed, out var okJson);
                return okJson; // 如果失败会抛异常
            }

            // 2) 提取 ```json ... ``` 或 ``` ... ``` 代码块
            var codeBlock = Regex.Match(trimmed, "```(?:json)?\\s*([\\s\\S]*?)```", RegexOptions.IgnoreCase);
            if (codeBlock.Success)
            {
                var jsonBlock = codeBlock.Groups[1].Value.Trim();
                // 某些情况下代码块内仍可能带说明行，尝试从代码块内再做一次提取
                var maybe = TryExtractBalancedJson(jsonBlock) ?? jsonBlock;
                TryEnsureJson(maybe, out var okJson);
                return okJson;
            }

            // 3) 在全文中寻找首个平衡的大括号/方括号块
            var balanced = TryExtractBalancedJson(trimmed);
            if (!string.IsNullOrEmpty(balanced))
            {
                TryEnsureJson(balanced!, out var okJson);
                return okJson;
            }

            throw new Exception("无法从 AI 响应中提取有效 JSON");
        }

        /// <summary>
        /// 尝试解析 JSON，若成功返回压缩后的 JSON 字符串
        /// TODO:简化一下json识别方法 或者封装为通用的帮助类。
        /// </summary>
        private static void TryEnsureJson(string jsonText, out string normalized)
        {
            try
            {
                var token = JToken.Parse(jsonText);
                normalized = token.ToString(Formatting.None);
            }
            catch (Exception ex)
            {
                throw new Exception($"JSON 解析失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 扫描文本，提取首个平衡的 { ... } 或 [ ... ] 片段（支持嵌套）
        /// </summary>
        private static string? TryExtractBalancedJson(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;

            // 先找对象 { ... }
            var obj = ExtractBalancedByDelimiters(text, '{', '}');
            if (!string.IsNullOrEmpty(obj)) return obj;

            // 再找数组 [ ... ]
            var arr = ExtractBalancedByDelimiters(text, '[', ']');
            return arr;
        }

        private static string? ExtractBalancedByDelimiters(string text, char open, char close)
        {
            int depth = 0;
            int start = -1;
            for (int i = 0; i < text.Length; i++)
            {
                var ch = text[i];
                if (ch == open)
                {
                    if (depth == 0) start = i;
                    depth++;
                }
                else if (ch == close)
                {
                    if (depth > 0)
                    {
                        depth--;
                        if (depth == 0 && start >= 0)
                        {
                            var candidate = text.Substring(start, i - start + 1).Trim();
                            // 粗略过滤，必须以 open 开头、以 close 结尾
                            if (candidate.Length >= 2 && candidate[0] == open && candidate[^1] == close)
                            {
                                return candidate;
                            }
                        }
                    }
                }
            }
            return null;
        }
    }
}

