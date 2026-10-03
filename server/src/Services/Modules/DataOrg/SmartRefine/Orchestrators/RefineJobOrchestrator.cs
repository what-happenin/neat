using Core.Infrastructure.Realtime.Abstractions;
using Core.Infrastructure.Realtime.Constants;
using Contracts;
using Microsoft.Extensions.Logging;
using Domain.Dtos.DataOrg.SmartRefine;
using Domain.Enums.System;
using Newtonsoft.Json;
using Services.Modules.DataOrg.SmartRefine.Processors;

namespace Services.Modules.DataOrg.SmartRefine.Orchestrators
{
    public class RefineJobOrchestrator
    {
        private readonly IJobService _jobService;
        private readonly IRealtimeService _realtimeService;
        private readonly ILogger<RefineJobOrchestrator> _logger;

        public RefineJobOrchestrator(
            IJobService jobService,
            IRealtimeService realtimeService,
            ILogger<RefineJobOrchestrator> logger)
        {
            _jobService = jobService;
            _realtimeService = realtimeService;
            _logger = logger;
        }

        public async Task ProcessDataInBatchesAsync(
            long jobId,
            SmartRefineJobMeta meta,
            List<Dictionary<string, object>> allDataRows,
            IRefineProcessor processor,
            string? userId)
        {
            int total = allDataRows.Count;
            await _jobService.UpdateJobProgressAsync(jobId, 0, 0, 0);
            await SendLogAsync(userId, jobId, $"开始处理数据，总计 {total} 行 (批量模式)...");

            int succeeded = 0;
            int failed = 0;
            int batchSize = 100; // 批处理大小，调整为 100

            // 分批处理
            for (int i = 0; i < total; i += batchSize)
            {
                var batchRows = allDataRows.Skip(i).Take(batchSize).ToList();
                var currentBatchSize = batchRows.Count;

                // 1. 创建任务项 (JobItems)
                var itemContents = batchRows.Select(JsonConvert.SerializeObject).ToList();
                var jobItems = await _jobService.CreateJobItemsAsync(jobId, itemContents);

                // 映射 ID 以便更新
                var itemIds = jobItems.Select(x => x.Id).ToList();

                // 2. 调用处理器 (批量)
                List<RefineResult> batchResults;

                // 启动心跳任务，提升等待期间的用户感知
                var cts = new CancellationTokenSource();
                var heartbeatTask = Task.Run(async () =>
                {
                    var messages = new[] {
                        "正在解析数据结构...",
                        "正在分析字段关系...",
                        "正在执行数据精炼...",
                        "正在构建结果模型...",
                        "正在等待智能分析返回...",
                        "正在整理中间结果...",
                        "正在进行多轮校验..."
                    };
                    int msgIndex = 0;

                    try
                    {
                        while (!cts.Token.IsCancellationRequested)
                        {
                            await Task.Delay(3000, cts.Token); // 每3秒更新一次
                            if (cts.Token.IsCancellationRequested)
                            {
                                break;
                            }

                            var currentMsg = messages[msgIndex++ % messages.Length];
                            await SendLogAsync(userId, jobId, $"{currentMsg} (第 {i + 1} - {Math.Min(i + batchSize, total)} 条)");
                        }
                    }
                    catch (TaskCanceledException) { /* 忽略取消异常 */ }
                }, cts.Token);

                try
                {
                    // 发送实时日志，提升用户感知
                    await SendLogAsync(userId, jobId, $"正在智能分析第 {i + 1} - {Math.Min(i + batchSize, total)} 条数据...");

                    // 将 Dictionary<string, object> 转为 object 列表
                    var inputList = batchRows.Cast<object>().ToList();
                    batchResults = await processor.ProcessBatchAsync(inputList, meta.Config);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "批量处理异常");
                    // 构造全失败结果
                    batchResults = new List<RefineResult>();
                    for (int k = 0; k < currentBatchSize; k++)
                    {
                        batchResults.Add(new RefineResult
                        {
                            IsSuccess = false,
                            Issues = { new RefineIssue { Code = "BatchSystemError", Message = ex.Message } }
                        });
                    }
                }
                finally
                {
                    // 停止心跳
                    cts.Cancel();
                    try { await heartbeatTask; } catch { } // 确保任务结束
                    cts.Dispose();
                }

                // 3. 更新结果
                // 注意：batchResults 的数量可能多于 itemIds (OCR 1对多拆分场景)
                int inputCount = itemIds.Count;
                int resultCount = batchResults.Count;

                for (int j = 0; j < resultCount; j++)
                {
                    var result = batchResults[j];
                    long itemId;

                    if (j < inputCount)
                    {
                        // 场景A: 标准 1对1 或 1对多 的前 N 个结果
                        // 将结果更新回原始创建的 JobItem 中
                        // 例如: 输入 3 个文件，返回 3 个结果，则依次更新 Item 1, 2, 3
                        itemId = itemIds[j];
                    }
                    else
                    {
                        // 场景B: 结果膨胀 (1对多，且超出输入数量)
                        // 典型场景: OCR 识别一张图片 (1个 Input Item) 但解析出 10 道题目 (10个 Result)
                        // 前 1 个结果会更新到原 Item，剩余 9 个结果需要创建新的 JobItem 来存储
                        // 这样可以确保所有解析出的题目都能作为独立的数据行入库

                        // 使用第一个 Item 的内容作为参考，或标记为自动拆分
                        var newItemContents = new List<string> { JsonConvert.SerializeObject(new { _Note = "AutoSplit", RefIndex = j }) };
                        var newItems = await _jobService.CreateJobItemsAsync(jobId, newItemContents);
                        itemId = newItems[0].Id;
                    }

                    // 序列化结果
                    string? resultJson = result.IsSuccess && result.Data != null
                        ? JsonConvert.SerializeObject(result.Data)
                        : null;

                    string? issuesJson = result.Issues != null && result.Issues.Any()
                        ? JsonConvert.SerializeObject(result.Issues)
                        : null;

                    // 确定状态
                    var status = result.IsSuccess ? JobItemStatus.Succeeded : JobItemStatus.Failed;
                    if (result.IsSuccess)
                    {
                        succeeded++;
                    }
                    else
                    {
                        failed++;
                    }

                    await _jobService.UpdateJobItemAsync(itemId, status, resultJson, issuesJson, DateTime.Now);
                }

                // 更新进度
                double progress = (double)(i + Math.Min(currentBatchSize, resultCount)) / total * 100;
                if (progress > 100)
                {
                    progress = 100;
                }

                await _jobService.UpdateJobProgressAsync(jobId, succeeded, failed, (int)progress);

                if (((i + batchSize) < total || resultCount > 0) && !string.IsNullOrEmpty(userId))
                {
                    await _realtimeService.SendToUserAsync(userId, RealtimeConstants.EventJobProgress, new
                    {
                        jobId,
                        progress,
                        succeeded,
                        failed,
                        total
                    });
                }
            }

            // 5. 完成任务
            var finalStatus = failed == 0 ? JobStatus.Succeeded : (succeeded > 0 ? JobStatus.PartiallySucceeded : JobStatus.Failed);
            await _jobService.UpdateJobStatusAsync(jobId, finalStatus, finishedAt: DateTime.Now);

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
        }

        private async Task SendLogAsync(string? userId, long jobId, string message)
        {
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("[RefineJobOrchestrator] SendLogAsync Skip: userId is null/empty. JobId={JobId}, Msg={Msg}", jobId, message);
                return;
            }

            try
            {
                await _realtimeService.SendToUserAsync(userId, "job.log", new
                {
                    jobId,
                    msg = message,
                    time = DateTime.Now.ToString("HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[RefineJobOrchestrator] SendLogAsync Failed. UserId={UserId}, JobId={JobId}", userId, jobId);
            }
        }
    }
}
