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
using Model.Dtos.System;
using Model.Abstractions.Dtos;
using DBFactory.Database;
using Common.Enums;
using Microsoft.EntityFrameworkCore;
using DBFactory.Extensions;
using Common.Helpers;

namespace Services.DataOrg.SmartRefine
{
    public class SmartRefineService : ISmartRefineService
    {
        private readonly IJobService _jobService;
        private readonly IDbContextFactory _contextFactory;
        private readonly ILogger<SmartRefineService> _logger;
        private readonly LlmRefineProcessor _llmProcessor;
        private readonly RuleRefineProcessor _ruleProcessor;
        private readonly IFileAssetService _fileAssetService;
        private readonly IFileStorage _fileStorage;
        private readonly IDataImporter _dataImporter;
        private readonly IRealtimeService _realtimeService;

        public SmartRefineService(
            IJobService jobService,
            IDbContextFactory contextFactory,
            ILogger<SmartRefineService> logger,
            LlmRefineProcessor llmProcessor,
            RuleRefineProcessor ruleProcessor,
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IDataImporter dataImporter,
            IRealtimeService realtimeService)
        {
            _jobService = jobService;
            _contextFactory = contextFactory;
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
            string? userId = null;
            try
            {
                // 1. 获取并验证任务
                var (job, meta, uid) = await GetAndValidateJobAsync(jobId);
                if (job == null || meta == null) return;
                userId = uid;

                if (!string.IsNullOrEmpty(userId))
                    await SendLogAsync(userId, jobId, "任务开始执行");

                // 2. 选择处理器
                IRefineProcessor processor = meta.Config.ProcessorType == "Rule" ? _ruleProcessor : _llmProcessor;

                // 3. 读取源文件
                var allDataRows = await LoadSourceDataAsync(jobId, meta, userId);
                if (allDataRows == null || allDataRows.Count == 0)
                {
                    await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "所有文件解析结果均为空");
                    return;
                }

                // 4. 批量处理数据
                await ProcessDataInBatchesAsync(jobId, meta, allDataRows, processor, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "执行整理任务失败 {JobId}", jobId);
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, $"系统异常: {ex.Message}");
            }
        }

        #region 私有辅助方法 (Private Helper Methods)

        /// <summary>
        /// 获取并验证任务元数据
        /// </summary>
        private async Task<(Job? job, SmartRefineJobMeta? meta, string? userId)> GetAndValidateJobAsync(long jobId)
        {
            var job = await _jobService.GetAsync(jobId);
            if (job == null) return (null, null, null);

            if (string.IsNullOrEmpty(job.MetaJson))
            {
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "任务元数据为空");
                return (job, null, null);
            }

            var meta = JsonConvert.DeserializeObject<SmartRefineJobMeta>(job.MetaJson);
            if (meta == null)
            {
                await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Failed, "无法解析任务元数据");
                return (job, null, null);
            }

            await _jobService.UpdateJobStatusAsync(jobId, JobStatus.Running, startedAt: DateTime.Now);

            // 确定用户 ID (支持匿名 ClientId)
            var userId = job.CreateId.ToString();
            if (!string.IsNullOrEmpty(meta.ClientId))
            {
                userId = meta.ClientId;
            }

            return (job, meta, userId);
        }

        /// <summary>
        /// 加载源文件数据
        /// </summary>
        private async Task<List<Dictionary<string, object>>> LoadSourceDataAsync(long jobId, SmartRefineJobMeta meta, string? userId)
        {
            if (meta.SourceFileIds == null || !meta.SourceFileIds.Any())
            {
                if (meta.SourceFileId > 0)
                    meta.SourceFileIds = new List<long> { meta.SourceFileId };
                else
                    return new List<Dictionary<string, object>>();
            }

            var allDataRows = new List<Dictionary<string, object>>();

            foreach (var fileId in meta.SourceFileIds)
            {
                var fileAsset = await _fileAssetService.GetByIdAsync(fileId);
                if (fileAsset == null)
                {
                    await SendLogAsync(userId, jobId, $"警告: 源文件不存在 (ID: {fileId})，跳过");
                    continue;
                }

                using var stream = await _fileStorage.GetAsync(fileAsset.Path);
                if (stream == null)
                {
                    await SendLogAsync(userId, jobId, $"警告: 无法读取文件内容 (Path: {fileAsset.Path})，跳过");
                    continue;
                }

                var fileName = global::System.IO.Path.GetFileName(fileAsset.Path);
                await SendLogAsync(userId, jobId, $"正在解析文件: {fileName} ...");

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

            return allDataRows;
        }

        /// <summary>
        /// 批量处理数据核心流程
        /// </summary>
        private async Task ProcessDataInBatchesAsync(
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
            int batchSize = 20; // 批处理大小，调整为 20

            // 分批处理
            for (int i = 0; i < total; i += batchSize)
            {
                var batchRows = allDataRows.Skip(i).Take(batchSize).ToList();
                var currentBatchSize = batchRows.Count;

                // 1. 创建任务项 (JobItems)
                var itemContents = batchRows.Select(r => JsonConvert.SerializeObject(r)).ToList();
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
                        "正在分析数据结构...", 
                        "正在解析数据...",
                        "正在处理数据...",
                        "正在合并数据...",
                        "正在清理数据...",
                        "正在合并数据...",
                        "正在进行深度理解...", 
                        "正在生成标准化结果..." ,
                        "正在完成处理..."
                    };
                    int msgIndex = 0;
                    
                    try 
                    {
                        while (!cts.Token.IsCancellationRequested)
                        {
                            await Task.Delay(3000, cts.Token); // 每3秒更新一次
                            if (cts.Token.IsCancellationRequested) break;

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
                // 确保结果数量与输入一致 (防御性编程)
                int resultCount = Math.Min(batchResults.Count, itemIds.Count);
                
                for (int j = 0; j < resultCount; j++)
                {
                    var result = batchResults[j];
                    var itemId = itemIds[j];

                    var status = result.IsSuccess ? JobItemStatus.Succeeded : JobItemStatus.Failed;
                    
                    await _jobService.UpdateJobItemAsync(itemId, status, 
                        JsonConvert.SerializeObject(result.Data), 
                        JsonConvert.SerializeObject(result.Issues), 
                        DateTime.Now);

                    if (result.IsSuccess) succeeded++;
                    else failed++;
                }

                // 处理结果数量不匹配的情况 (通常不应发生)
                if (resultCount < itemIds.Count)
                {
                    for (int j = resultCount; j < itemIds.Count; j++)
                    {
                        await _jobService.UpdateJobItemAsync(itemIds[j], JobItemStatus.Failed, 
                            null, 
                            JsonConvert.SerializeObject(new List<RefineIssue> { new RefineIssue { Message = "Result missing" } }), 
                            DateTime.Now);
                        failed++;
                    }
                }

                // 4. 更新进度 (每批次更新一次)
                int processedCount = i + currentBatchSize;
                int progress = (int)((double)processedCount / total * 100);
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

        #endregion

        public async Task<RefineResult> TestRefineAsync(object sourceData, RefineConfig config)
        {
            IRefineProcessor processor = config.ProcessorType == "Rule" ? _ruleProcessor : _llmProcessor;
            return await processor.ProcessAsync(sourceData, config);
        }

        private async Task SendLogAsync(string? userId, long jobId, string message)
        {
            if (string.IsNullOrEmpty(userId)) return;
            await _realtimeService.SendToUserAsync(userId, "job.log", new
            {
                jobId,
                msg = message,
                time = DateTime.Now.ToString("HH:mm:ss")
            });
        }

        /// <summary>
        /// 获取任务结果预览 (分页)
        /// </summary>
        public async Task<SmartRefineResultDto?> GetPagedResultAsync(long jobId, SmartRefineResultQuery query)
        {
            var job = await _jobService.GetAsync(jobId);
            if (job == null) return null;

            // 使用 EF Core 直接查询，避免 Service 间的横向调用
            using var context = _contextFactory.CreateContext(WriteRoRead.Read);
            var q = context.Set<JobItem>()
                           .WhereJobId(jobId)
                           .WhereStatus(query.Status);

            // 排序 (默认按 Id)
            q = q.OrderBy(x => x.Id);

            var pagedList = await PaginationList<JobItem>.CreateAsync(query.PageIndex, query.PageSize, q);
            
            var rows = new List<Dictionary<string, object>>();
            var columns = new List<Dictionary<string, string>>();
            bool columnsInferred = false;
            
            // 包含 "Issues" 列如果状态是 Failed 或 All
            bool includeIssues = query.Status <= 0 || query.Status == (int)JobItemStatus.Failed;

            foreach (var item in pagedList.Items)
            {
                var rowData = ParseJobItem(item);
                if (rowData != null)
                {
                    // 添加状态列以便在混合视图中查看
                    rowData["_Status"] = item.Status.ToString();
                    rows.Add(rowData);

                    if (!columnsInferred && rowData.Keys.Count > 0)
                    {
                        foreach (var key in rowData.Keys)
                        {
                            if (key == "_Error" || key == "_Status") continue; // 跳过系统列

                            columns.Add(new Dictionary<string, string> 
                            { 
                                { "prop", key }, 
                                { "label", key } 
                            });
                        }
                        
                        // 添加系统列
                        columns.Add(new Dictionary<string, string> { { "prop", "_Status" }, { "label", "状态" } });
                        if (includeIssues)
                        {
                            columns.Add(new Dictionary<string, string> { { "prop", "_Error" }, { "label", "错误信息" } });
                        }

                        columnsInferred = true;
                    }
                }
            }

            return new SmartRefineResultDto
            {
                Total = job.Total,
                Success = job.Succeeded,
                Failed = job.Failed,
                Status = job.Status.ToString(),
                Progress = job.Progress,
                PagedTotal = pagedList.TotalCount,
                Columns = columns,
                Rows = rows
            };
        }

        /// <summary>
        /// 获取任务结果用于导出 (全量)
        /// </summary>
        public async Task<List<Dictionary<string, object>>> GetExportDataAsync(long jobId)
        {
            // 使用 EF Core 直接查询，避免 Service 间的横向调用
            using var context = _contextFactory.CreateContext(WriteRoRead.Read);
            var successItems = await context.Set<JobItem>()
                                            .WhereJobId(jobId)
                                            .WhereSucceeded()
                                            .OrderBy(x => x.Id)
                                            .ToListAsync();

            var exportRows = new List<Dictionary<string, object>>();
            foreach (var item in successItems)
            {
                if (!string.IsNullOrEmpty(item.ResultJson))
                {
                    try
                    {
                        var row = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.ResultJson);
                        if (row != null)
                        {
                            exportRows.Add(row);
                        }
                    }
                    catch { }
                }
            }
            return exportRows;
        }

        private Dictionary<string, object>? ParseJobItem(JobItem item)
        {
            Dictionary<string, object>? rowData = null;

            if (item.Status == JobItemStatus.Succeeded && !string.IsNullOrEmpty(item.ResultJson))
            {
                try 
                {
                    rowData = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.ResultJson);
                }
                catch { /* Ignore parse error */ }
            }
            else if (item.Status == JobItemStatus.Failed)
            {
                // 对于失败的项，尝试显示原始 payload + 错误
                try
                {
                    if (!string.IsNullOrEmpty(item.PayloadJson))
                    {
                        rowData = JsonConvert.DeserializeObject<Dictionary<string, object>>(item.PayloadJson);
                    }
                }
                catch { }

                if (rowData == null) rowData = new Dictionary<string, object>();
                
                // 添加错误信息
                if (!string.IsNullOrEmpty(item.IssuesJson))
                {
                    rowData["_Error"] = item.IssuesJson; 
                }
            }
            return rowData;
        }
        public async Task<TemplateAnalysisResult> AnalyzeTemplateAsync(long fileId)
        {
            var result = new TemplateAnalysisResult { IsValid = true };

            try
            {
                // 1. 获取文件
                var _context = _contextFactory.CreateContext(WriteRoRead.Read);
                var fileAsset = await _context.Set<FileAsset>().FirstOrDefaultAsync(x => x.Id == fileId);
                if (fileAsset == null)
                {
                    result.IsValid = false;
                    result.Message = "文件不存在";
                    return result;
                }

                // 2. 读取文件
                using var stream = await _fileStorage.GetAsync(fileAsset.Path);
                if (stream == null)
                {
                    result.IsValid = false;
                    result.Message = "无法读取文件内容";
                    return result;
                }

                // 3. 尝试解析 (读取首行作为列头)
                // 确保流从头开始
                if (stream.Position != 0) stream.Position = 0;

                // 使用 MiniExcel 获取列名
                // 用户调整：不要读取表头。就直接读取 第一行。
                List<string> columns = new List<string>();
                try
                {
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    ms.Position = 0;

                    // 直接读取第一行，不使用 Header 模式，避免 MiniExcel 对表头格式的严格限制
                    var firstRow = MiniExcelLibs.MiniExcel.Query(ms, useHeaderRow: false)
                                            .Cast<IDictionary<string, object>>()
                                            .FirstOrDefault();

                    if (firstRow != null && firstRow.Count > 0)
                    {
                        // 提取值作为列名
                        columns = firstRow.Values
                                          .Select(v => v?.ToString())
                                          .Where(v => !string.IsNullOrWhiteSpace(v))
                                          .Cast<string>()
                                          .ToList();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "MiniExcel Query failed");
                    result.IsValid = false;
                    result.Message = $"读取Excel列头失败: {ex.Message}。请确保文件格式正确。";
                    return result;
                }

                if (columns.Count == 0)
                {
                    result.IsValid = false;
                    result.Message = "未检测到有效的列头（第一行数据为空）。请确保Excel文件的第一行是标题行。";
                    return result;
                }

                foreach (var col in columns)
                {
                    result.Fields.Add(new TemplateField
                    {
                        Name = col,
                        DataType = "String", // 默认为 String
                        IsRequired = false
                    });
                }

                // 简单的规则检查
                if (result.Fields.Count == 0)
                {
                    result.IsValid = false;
                    result.Message = "模板文件列为空";
                }
                else
                {
                    result.Message = $"成功解析 {result.Fields.Count} 个字段";
                    
                    if (result.Fields.Count < 2)
                    {
                        result.Warnings.Add("列数过少，建议提供更多上下文信息以提高整理准确度");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "模板分析失败");
                result.IsValid = false;
                result.Message = $"模板解析异常: {ex.Message}";
            }

            return result;
        }
    }
}
