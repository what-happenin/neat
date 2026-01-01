using System;
using System.Threading.Tasks;
using IServices;
using Model.Dtos.DataOrg;
using Model.Enums.System;
using Newtonsoft.Json;
using Services.DataOrg.SmartRefine.Processors;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Common.Infrastructure.Storage;
using Common.Infrastructure.IO.Abstractions;
using Model.Entities.System;

using Common.Infrastructure.Realtime.Abstractions;
using Common.Infrastructure.Realtime.Constants;

namespace Services.DataOrg.SmartRefine
{
    public class SmartRefineService : ISmartRefineService
    {
        private readonly IJobService _jobService;
        private readonly ILogger<SmartRefineService> _logger;
        private readonly LlmRefineProcessor _llmProcessor;
        private readonly RuleRefineProcessor _ruleProcessor;
        private readonly IFileAssetService _fileAssetService;
        private readonly IFileStorage _fileStorage;
        private readonly IDataImporter _dataImporter;
        private readonly IRealtimeService _realtimeService;

        public SmartRefineService(
            IJobService jobService,
            ILogger<SmartRefineService> logger,
            LlmRefineProcessor llmProcessor,
            RuleRefineProcessor ruleProcessor,
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IDataImporter dataImporter,
            IRealtimeService realtimeService)
        {
            _jobService = jobService;
            _logger = logger;
            _llmProcessor = llmProcessor;
            _ruleProcessor = ruleProcessor;
            _fileAssetService = fileAssetService;
            _fileStorage = fileStorage;
            _dataImporter = dataImporter;
            _realtimeService = realtimeService;
        }

        public async Task ExecuteRefineJobAsync(long jobId)
        {
            try
            {
                // 1. 获取任务 (Get Job)
                var job = await _jobService.GetAsync(jobId);
                if (job == null) return;

                if (string.IsNullOrEmpty(job.MetaJson))
                {
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "任务元数据为空");
                    return;
                }

                var meta = JsonConvert.DeserializeObject<SmartRefineJobMeta>(job.MetaJson);
                if (meta == null)
                {
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "无法解析任务元数据");
                    return;
                }

                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Running, startedAt: DateTime.Now);
                
                // 确定通知目标用户
                var userId = job.CreateId.ToString();
                // 如果 Meta 中包含 ClientId，优先使用它 (支持匿名用户)
                if (!string.IsNullOrEmpty(meta.ClientId))
                {
                    userId = meta.ClientId;
                }

                await SendLogAsync(userId, jobId, "任务开始执行");

                // 2. 选择处理器 (Select Processor)
                IRefineProcessor processor = meta.Config.ProcessorType == "Rule" ? _ruleProcessor : _llmProcessor;

                // 3. 读取源文件 (Read Source Files)
                if (meta.SourceFileIds == null || !meta.SourceFileIds.Any())
                {
                    if (meta.SourceFileId > 0)
                    {
                        meta.SourceFileIds = new List<long> { meta.SourceFileId };
                    }
                    else
                    {
                        await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "未指定源文件");
                        return;
                    }
                }

                var allDataRows = new List<Dictionary<string, object>>();

                foreach (var fileId in meta.SourceFileIds)
                {
                    // 获取文件资产记录
                    var fileAsset = await _fileAssetService.GetByIdAsync(fileId);
                    if (fileAsset == null)
                    {
                        await SendLogAsync(userId, jobId, $"警告: 源文件不存在 (ID: {fileId})，跳过");
                        continue;
                    }

                    // 获取文件流
                    using var stream = await _fileStorage.GetAsync(fileAsset.Path);
                    if (stream == null)
                    {
                        await SendLogAsync(userId, jobId, $"警告: 无法读取文件内容 (Path: {fileAsset.Path})，跳过");
                        continue;
                    }

                    var fileName = global::System.IO.Path.GetFileName(fileAsset.Path);
                    await SendLogAsync(userId, jobId, $"正在解析文件: {fileName} ...");

                    // 导入数据 (仅支持 Excel)
                    try
                    {
                        var rows = await _dataImporter.ImportDynamicAsync(stream);
                        if (rows != null && rows.Any())
                        {
                            allDataRows.AddRange(rows);
                            await SendLogAsync(userId, jobId, $"文件 {fileName} 解析成功，共 {rows.Count} 行");
                        }
                        else
                        {
                            await SendLogAsync(userId, jobId, $"文件 {fileName} 内容为空，跳过");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "数据导入失败");
                        await SendLogAsync(userId, jobId, $"文件 {fileName} 导入失败: {ex.Message}，跳过");
                    }
                }

                if (allDataRows.Count == 0)
                {
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "所有文件解析结果均为空");
                    return;
                }

                // 初始化进度
                int total = allDataRows.Count;
                await _jobService.UpdateJobProgressAsync(jobId, 0, 0, 0);
                await SendLogAsync(userId, jobId, $"开始处理数据，总计 {total} 行...");

                int succeeded = 0;
                int failed = 0;

                // 4. 逐行处理 (Process Rows)
                for (int i = 0; i < total; i++)
                {
                    var row = allDataRows[i];

                    // 创建任务项记录 (JobItem)
                    // 注意: 这里为了简单，将整行数据序列化作为 Content
                    var itemContent = JsonConvert.SerializeObject(row);
                    var items = await _jobService.CreateJobItemsAsync(jobId, new List<string> { itemContent });
                    var itemId = items[0].Id;

                    // 调用处理器
                    RefineResult result;
                    try
                    {
                        result = await processor.ProcessAsync(row, meta.Config);
                    }
                    catch (Exception ex)
                    {
                        result = new RefineResult
                        {
                            IsSuccess = false,
                            Issues = new List<RefineIssue> { new RefineIssue { Code = "ProcessError", Message = ex.Message, Severity = "Error" } }
                        };
                    }

                    // 更新任务项状态
                    var status = result.IsSuccess ? JobItemStatus.Succeeded : JobItemStatus.Failed;
                    await _jobService.UpdateJobItemAsync(itemId, status, 
                        JsonConvert.SerializeObject(result.Data), 
                        JsonConvert.SerializeObject(result.Issues), 
                        DateTime.Now);

                    if (result.IsSuccess) succeeded++;
                    else failed++;
                    
                    // 更新任务进度 (每 10 条或最后一条更新一次，减少数据库压力)
                    if ((i + 1) % 10 == 0 || i == total - 1)
                    {
                        int progress = (int)((double)(succeeded + failed) / total * 100);
                        await _jobService.UpdateJobProgressAsync(jobId, succeeded, failed, progress);

                        if (!string.IsNullOrEmpty(userId))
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
                }

                // 5. 完成任务 (Finish)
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "执行整理任务失败 {JobId}", jobId);
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, $"系统异常: {ex.Message}");
            }
        }

        public async Task<RefineResult> TestRefineAsync(object sourceData, RefineConfig config)
        {
            IRefineProcessor processor = config.ProcessorType == "Rule" ? _ruleProcessor : _llmProcessor;
            return await processor.ProcessAsync(sourceData, config);
        }

        private async Task SendLogAsync(string userId, long jobId, string message)
        {
            if (string.IsNullOrEmpty(userId)) return;
            await _realtimeService.SendToUserAsync(userId, "job.log", new
            {
                jobId,
                msg = message,
                time = DateTime.Now.ToString("HH:mm:ss")
            });
        }
    }
}
