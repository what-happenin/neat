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
using Model.Enums.System;
using Model.Entities.System;
using Model.Dtos.Testing;
using Common.Infrastructure.Urls;
using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Constants;
using Model.Entities.Testing;
using Services.Testing.Qo;

namespace Services.BackgroundJobs.Jobs.Testing
{
    /// <summary>
    /// QO 题目整理任务后台处理器
    /// 流程：读取 FileAsset → DocumentParser 解析 → AI 识别 → 质量检查 → 生成 JobItem → 更新进度
    /// </summary>
    public partial class ProcessQoJob
    {
        private readonly ILogger<ProcessQoJob> _logger;
        private readonly IJobService _jobService;
        private readonly IFileAssetService _fileAssetService;
        private readonly IFileStorage _fileStorage;
        private readonly IEnumerable<IDocumentParser> _parsers;
        private readonly IBailianClient _bailianClient;
        private readonly IRealtimeService _realtimeService;

        public ProcessQoJob(
            ILogger<ProcessQoJob> logger,
            IJobService jobService,
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IEnumerable<IDocumentParser> parsers,
            IBailianClient bailianClient,
            IRealtimeService realtimeService)
        {
            _logger = logger;
            _jobService = jobService;
            _fileAssetService = fileAssetService;
            _fileStorage = fileStorage;
            _parsers = parsers;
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

                var jobInfo = await _jobService.GetAsync(jobId);
                var userId = jobInfo?.CreateId.ToString() ?? "";

                // 发送开始通知
                if (!string.IsNullOrEmpty(userId))
                {
                    await _realtimeService.SendToUserAsync(userId, RealtimeConstants.EventJobStarted, new { jobId, status = "Running" });
                }

                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Running, startedAt: DateTime.Now);

                // 1. 读取并解析所有文件
                var allSegments = await ParseAllFilesAsync(fileAssetIds);
                
                var total = allSegments.Count;
                if (total == 0)
                {
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, finishedAt: DateTime.Now);
                    _logger.LogWarning("任务 {JobId} 无有效段落，标记为失败", jobId);
                    return;
                }

                await _jobService.SetJobTotalAsync(jobId, total);
                await _jobService.UpdateJobProgressAsync(jobId, 0, 0, 0);

                // 2. 批量创建 JobItem
                var items = await CreateJobItemsAsync(jobId, allSegments);

                // 3. 逐个处理段落
                var (succeeded, failed) = await ProcessItemsAsync(jobId, userId, items, allSegments);

                // 4. 更新最终状态
                var finalStatus = failed == 0 ? JobStatus.Succeeded :
                                 succeeded > 0 ? JobStatus.PartiallySucceeded :
                                 JobStatus.Failed;

                await _jobService.UpdateJobStatusAsync(jobId, finalStatus, finishedAt: DateTime.Now);
                await _jobService.UpdateJobProgressAsync(jobId, succeeded, failed, 100);

                // 发送完成通知
                if (!string.IsNullOrEmpty(userId))
                {
                    await _realtimeService.SendToUserAsync(userId, RealtimeConstants.EventJobCompleted, new
                    {
                        jobId,
                        status = finalStatus.ToString(),
                        succeeded,
                        failed,
                        total
                    });
                }

                // 5. 清理资源
                await CleanupAssetsAsync(jobId, fileAssetIds);

            }, _logger, jobId.ToString());
        }

        private async Task<List<(long FileAssetId, string Segment)>> ParseAllFilesAsync(List<long> fileAssetIds)
        {
            var allSegments = new List<(long FileAssetId, string Segment)>();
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
                }
            }
            return allSegments;
        }

        private async Task<List<JobItem>> CreateJobItemsAsync(long jobId, List<(long FileAssetId, string Segment)> allSegments)
        {
            var payloads = allSegments.Select(s => JsonConvert.SerializeObject(new
            {
                fileAssetId = s.FileAssetId,
                segment = s.Segment
            })).ToList();

            var items = await _jobService.CreateJobItemsAsync(jobId, payloads);
            _logger.LogInformation("任务 {JobId} 创建了 {Count} 个明细项", jobId, items.Count);
            return items;
        }

        private async Task<(int Succeeded, int Failed)> ProcessItemsAsync(long jobId, string userId, List<JobItem> items, List<(long FileAssetId, string Segment)> allSegments)
        {
            int succeeded = 0;
            int failed = 0;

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

                    await _jobService.UpdateJobItemAsync(item.Id, status, resultJson, issuesJson, DateTime.Now);

                    if (isValid) succeeded++; else failed++;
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
                if (!string.IsNullOrEmpty(userId) && (progress % 5 == 0 || i == items.Count - 1))
                {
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

            return (succeeded, failed);
        }

        private async Task CleanupAssetsAsync(long jobId, List<long> fileAssetIds)
        {
            foreach (var assetId in fileAssetIds)
            {
                try
                {
                    var asset = await _fileAssetService.GetByIdAsync(assetId);
                    if (asset == null) continue;
                    
                    var key = PathKeyHelper.ToObjectKey(asset.Path);
                    await _fileStorage.DeleteAsync(key);
                    await _fileAssetService.DeleteAsync(asset.Id);
                    
                    _logger.LogInformation("任务 {JobId} 已清理资产 {AssetId}", jobId, assetId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "任务 {JobId} 清理资产 {AssetId} 失败", jobId, assetId);
                }
            }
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

            // Resolve parser
            var ext = Path.GetExtension(asset.Path);
            var parser = _parsers.FirstOrDefault(p => p.CanHandle(ext));
            if (parser == null)
            {
                throw new Exception($"不支持的文件格式: {ext}");
            }

            var results = await parser.ParseAsync(stream);
            var segments = new List<string>();

            foreach (var item in results)
            {
                if (item is string str && !string.IsNullOrWhiteSpace(str))
                {
                    segments.Add(str);
                }
                else if (item != null)
                {
                    segments.Add(JsonConvert.SerializeObject(item));
                }
            }

            return segments;
        }

        /// <summary>
        /// AI 识别题目（调用百炼），返回“规范化后的对象 JSON”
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
                
                // 1. 简化提取
                var extracted = ExtractJsonFromResponse(content ?? "");
                
                // 2. 标准化
                var normalized = RecognizedQuestionNormalizer.Normalize(extracted, rawText: segment);
                return RecognizedQuestionNormalizer.ToNormalizedJson(normalized);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 识别失败");
                var fallback = new QoRecognizedQuestionDto
                {
                    type = "",
                    stem = segment,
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
            return @"你是一个题目识别助手。请识别用户输入的题目，并返回纯 JSON 格式。
不要包含 markdown 标记（如 ```json），不要包含任何说明文字。

JSON 结构如下：
{
  ""type"": ""单选/多选/判断/填空/简答"",
  ""stem"": ""题干"",
  ""options"": [""选项A"", ""选项B""],
  ""answer"": ""答案(单选用字母,多选用逗号分隔,判断用对/错)"",
  ""analysis"": ""解析(可选)"",
  ""difficulty"": ""简单/中等/困难(可选)"",
  ""knowledgePoints"": ""知识点(可选)"",
  ""score"": 5
}";
        }

        /// <summary>
        /// 从 AI 响应中提取 JSON
        /// </summary>
        private string ExtractJsonFromResponse(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) throw new Exception("AI 返回内容为空");

            // 简单提取首个 {...}
            var match = JsonMatcher().Match(content);
            if (match.Success)
            {
                return match.Value;
            }

            throw new Exception("无法从 AI 响应中提取有效 JSON");
        }

        [GeneratedRegex(@"\{[\s\S]*\}")]
        private static partial Regex JsonMatcher();
    }
}
