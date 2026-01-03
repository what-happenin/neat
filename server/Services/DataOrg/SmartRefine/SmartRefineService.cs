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
using Common.Infrastructure.AI.Abstractions.Chat;
using System.IO.Compression;
using System.Xml.Linq;
using System.Text;
using Common.Infrastructure.Urls;
using Common.Infrastructure.Parsing;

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
        private readonly IEnumerable<IDocumentParser> _parsers;
        private readonly IRealtimeService _realtimeService;
        private readonly IChatClient _chatClient;
        private readonly IFileUrlProvider _urlProvider;

        public SmartRefineService(
            IJobService jobService,
            IDbContextFactory contextFactory,
            ILogger<SmartRefineService> logger,
            LlmRefineProcessor llmProcessor,
            RuleRefineProcessor ruleProcessor,
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IEnumerable<IDocumentParser> parsers,
            IRealtimeService realtimeService,
            IChatClient chatClient,
            IFileUrlProvider urlProvider)
        {
            _jobService = jobService;
            _contextFactory = contextFactory;
            _logger = logger;
            _llmProcessor = llmProcessor;
            _ruleProcessor = ruleProcessor;
            _fileAssetService = fileAssetService;
            _fileStorage = fileStorage;
            _parsers = parsers;
            _realtimeService = realtimeService;
            _chatClient = chatClient;
            _urlProvider = urlProvider;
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
                
                try
                {
                    var extension = global::System.IO.Path.GetExtension(fileName);
                    
                    // 策略：优先寻找特定解析器 (PDF优先文本)，若无则通用查找
                    IDocumentParser? parser = null;
                    if (extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        parser = _parsers.FirstOrDefault(p => p is PdfParser);
                    }
                    if (parser == null)
                    {
                        parser = _parsers.FirstOrDefault(p => p.CanHandle(extension));
                    }

                    if (parser == null)
                    {
                        await SendLogAsync(userId, jobId, $"文件 {fileName} 格式不支持 ({extension})，跳过");
                        continue;
                    }

                    // 定义内部解析函数（封装 OCR 上传逻辑）
                    async Task<List<object>> ExecuteParseAsync(IDocumentParser p)
                    {
                        // 1. 状态反馈
                        string statusMsg = $"正在解析文件: {fileName}";
                        if (p is PdfParser) statusMsg += " (PDF 文本提取中)";
                        else if (p is AliyunOcrParser) statusMsg += " (OCR 识别中，请稍候)";
                        await SendLogAsync(userId, jobId, statusMsg);

                        // 2. 准备上下文
                        string? contextUrl = null;
                        string? tempOcrKey = null;

                        try
                        {
                            if (p is AliyunOcrParser)
                            {
                                await SendLogAsync(userId, jobId, $"正在上传文件到 OSS 以进行 OCR 识别...");
                                tempOcrKey = $"temp/ocr/{Guid.NewGuid()}{extension}";
                                if (stream.CanSeek) stream.Position = 0;
                                await _fileStorage.SaveAsync(stream, tempOcrKey, "application/octet-stream");
                                contextUrl = _urlProvider.ToPublicUrl(tempOcrKey);
                            }

                            // 3. 执行解析
                            if (stream.CanSeek) stream.Position = 0;
                            return await p.ParseAsync(stream, contextUrl);
                        }
                        finally
                        {
                            // 4. 清理临时文件
                            if (!string.IsNullOrEmpty(tempOcrKey))
                            {
                                try { await _fileStorage.DeleteAsync(tempOcrKey); } catch { }
                            }
                        }
                    }

                    // 首次解析
                    var rawData = await ExecuteParseAsync(parser);

                    // PDF 降级策略：如果 PDF 文本提取为空或极少 (< 100 字符)，尝试 OCR
                    bool isContentTooShort = rawData == null || rawData.Count == 0;
                    if (!isContentTooShort && rawData != null)
                    {
                        // 尝试计算总字符数 (针对 PDF/Word 等文本解析结果)
                        long totalCharCount = 0;
                        foreach (var item in rawData)
                        {
                            if (item is string s) totalCharCount += s.Length;
                            else if (item is Dictionary<string, object> d && d.ContainsKey("Content")) 
                                totalCharCount += d["Content"]?.ToString()?.Length ?? 0;
                            
                            if (totalCharCount > 100) break;
                        }
                        if (totalCharCount < 100) isContentTooShort = true;
                    }

                    if (parser is PdfParser && isContentTooShort)
                    {
                        var ocrParser = _parsers.FirstOrDefault(p => p is AliyunOcrParser);
                        if (ocrParser != null && ocrParser.CanHandle(extension))
                        {
                            await SendLogAsync(userId, jobId, $"PDF 文本提取内容过少，尝试自动切换 OCR 识别...");
                            rawData = await ExecuteParseAsync(ocrParser);
                        }
                    }

                    var rows = new List<Dictionary<string, object>>();

                    if (rawData != null && rawData.Any())
                    {
                        foreach (var item in rawData)
                        {
                            Dictionary<string, object>? dictItem = null;

                            if (item is Dictionary<string, object> dict)
                            {
                                dictItem = dict;
                            }
                            else if (item is string str)
                            {
                                if (!string.IsNullOrWhiteSpace(str))
                                {
                                    dictItem = new Dictionary<string, object> { { "Content", str } };
                                }
                            }
                            else if (item != null)
                            {
                                dictItem = new Dictionary<string, object> { { "Data", item } };
                            }

                            if (dictItem != null)
                            {
                                // 注入源文件元数据，用于前端对照显示
                                dictItem["_SourceFileId"] = fileId;
                                dictItem["_SourceFileName"] = fileName;
                                rows.Add(dictItem);
                            }
                        }
                    }

                    if (rows.Any())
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
            int batchSize = 100; // 批处理大小，调整为 100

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
                    if (result.IsSuccess) succeeded++;
                    else failed++;

                    await _jobService.UpdateJobItemAsync(itemId, status, resultJson, issuesJson, DateTime.Now);
                }
                
                // 更新进度
                double progress = (double)(i + Math.Min(currentBatchSize, resultCount)) / total * 100;
                if (progress > 100) progress = 100;

                await _jobService.UpdateJobProgressAsync(jobId, succeeded, failed, (int)progress);

                if ((i + batchSize) < total || resultCount > 0)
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
            if (string.IsNullOrEmpty(userId))
            {
                // 记录日志到系统日志作为兜底
                _logger.LogWarning("[SmartRefine] SendLogAsync Skip: userId is null/empty. JobId={JobId}, Msg={Msg}", jobId, message);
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
                // 避免日志发送失败影响主流程
                _logger.LogError(ex, "[SmartRefine] SendLogAsync Failed. UserId={UserId}, JobId={JobId}", userId, jobId);
            }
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

                // 复制流以支持多次读取 (MiniExcel 和 ZipArchive 都需要读取)
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                ms.Position = 0;

                // 3. 提取批注 (Excel Comments) - 仅支持 .xlsx
                // 批注通常包含字段的详细要求，对理解模板至关重要
                var comments = new Dictionary<string, string>();
                var ext = global::System.IO.Path.GetExtension(fileAsset.Path).ToLower();
                var excelType = MiniExcelLibs.ExcelType.UNKNOWN;

                if (ext == ".xls") excelType = MiniExcelLibs.ExcelType.UNKNOWN;
                else if (ext == ".xlsx") excelType = MiniExcelLibs.ExcelType.XLSX;
                else if (ext == ".csv") excelType = MiniExcelLibs.ExcelType.CSV;

                if (excelType == MiniExcelLibs.ExcelType.XLSX)
                {
                    comments = ExtractExcelComments(ms);
                    ms.Position = 0;
                }

                // 4. 读取前 100 行数据 (包括表头、示例数据等)
                var rows = MiniExcelLibs.MiniExcel.Query(ms, useHeaderRow: false, excelType: excelType)
                                        .Take(100)
                                        .Cast<IDictionary<string, object>>()
                                        .ToList();

                if (rows.Count == 0)
                {
                    result.IsValid = false;
                    result.Message = "文件内容为空";
                    return result;
                }

                // 5. 构建 AI 分析上下文
                var contextBuilder = new StringBuilder();
                contextBuilder.AppendLine("请分析以下 Excel 模板片段 (前 100 行)，识别目标数据结构。");
                contextBuilder.AppendLine("注意：");
                contextBuilder.AppendLine("1. 表头可能不在第一行。");
                contextBuilder.AppendLine("2. 批注 (Comments) 中可能包含关键的字段约束或说明。");
                contextBuilder.AppendLine("3. 后续行可能包含示例数据，有助于推断数据类型。");
                contextBuilder.AppendLine("4. 请忽略纯标题行或空行，找到真正的数据列定义。");
                contextBuilder.AppendLine();
                contextBuilder.AppendLine("--- 数据片段开始 ---");

                int rowIndex = 1;
                foreach (var row in rows)
                {
                    var lineBuilder = new List<string>();
                    foreach (var key in row.Keys) // Key is 'A', 'B', 'C'...
                    {
                        var cellRef = $"{key}{rowIndex}";
                        var value = row[key]?.ToString()?.Trim();
                        
                        // 附加批注信息
                        if (comments.TryGetValue(cellRef, out var comment))
                        {
                            value = $"{value} [批注: {comment}]";
                        }

                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            lineBuilder.Add($"{key}:{value}");
                        }
                    }
                    
                    if (lineBuilder.Any())
                    {
                        contextBuilder.AppendLine($"Row {rowIndex}: {string.Join(" | ", lineBuilder)}");
                    }
                    rowIndex++;
                }
                contextBuilder.AppendLine("--- 数据片段结束 ---");

                // 6. 调用 AI 进行分析
                var aiResult = await CallAiForTemplateAnalysis(contextBuilder.ToString());
                if (aiResult != null)
                {
                    result = aiResult;
                }
                else
                {
                    // AI 调用失败或无法解析，回退到简单逻辑 (读取第一行)
                    _logger.LogWarning("AI 分析模板失败，回退到基础模式");
                    return await FallbackAnalyzeAsync(rows);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "模板分析失败");
                result.IsValid = false;
                result.Message = $"模板文件解析异常: {ex.Message}";
            }

            return result;
        }

        /// <summary>
        /// 提取 Excel 批注 (简单实现，仅支持 .xlsx)
        /// </summary>
        private Dictionary<string, string> ExtractExcelComments(Stream stream)
        {
            var comments = new Dictionary<string, string>();
            try
            {
                using var archive = new ZipArchive(stream, ZipArchiveMode.Read, true); // keep stream open
                var commentEntry = archive.GetEntry("xl/comments1.xml"); // 假设批注在第一个 Sheet
                if (commentEntry != null)
                {
                    using var entryStream = commentEntry.Open();
                    var doc = XDocument.Load(entryStream);
                    var ns = doc.Root?.GetDefaultNamespace() ?? XNamespace.None;

                    foreach (var comment in doc.Descendants(ns + "comment"))
                    {
                        var cellRef = comment.Attribute("ref")?.Value;
                        var text = string.Join("", comment.Descendants(ns + "t").Select(t => t.Value));
                        
                        if (!string.IsNullOrEmpty(cellRef) && !string.IsNullOrEmpty(text))
                        {
                            comments[cellRef] = text;
                        }
                    }
                }
                else
                {
                    // 尝试查找其他可能的批注文件 (如 xl/comments.xml)
                    var otherEntry = archive.Entries.FirstOrDefault(e => e.FullName.StartsWith("xl/comments") && e.FullName.EndsWith(".xml"));
                    if (otherEntry != null)
                    {
                        using var entryStream = otherEntry.Open();
                        var doc = XDocument.Load(entryStream);
                        var ns = doc.Root?.GetDefaultNamespace() ?? XNamespace.None;

                        foreach (var comment in doc.Descendants(ns + "comment"))
                        {
                            var cellRef = comment.Attribute("ref")?.Value;
                            var text = string.Join("", comment.Descendants(ns + "t").Select(t => t.Value));
                            
                            if (!string.IsNullOrEmpty(cellRef) && !string.IsNullOrEmpty(text))
                            {
                                comments[cellRef] = text;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "提取批注失败 (可能不是标准 xlsx 或无批注)");
            }
            return comments;
        }

        /// <summary>
        /// 调用 AI 分析模板结构
        /// </summary>
        private async Task<TemplateAnalysisResult?> CallAiForTemplateAnalysis(string context)
        {
            try
            {
                var prompt = @"
你是一个数据专家。请根据提供的 Excel 数据片段，分析并提取目标数据模板的结构定义。
返回 JSON 格式，包含以下字段：
- isValid: boolean (是否找到有效的表格结构)
- message: string (分析结果摘要)
- fields: Array (字段列表)
  - name: string (字段名/表头)
  - dataType: string (建议类型: String, Number, Date, Boolean, Enum)
  - description: string (综合表头、批注和示例数据得出的字段说明/约束)
  - isRequired: boolean (根据上下文推断是否必填)
- warnings: Array<string> (发现的潜在问题或建议)

只返回纯 JSON，不要包含 Markdown 格式标记。
";
                var request = new ChatRequest
                {
                    // 使用 Flash 模型以提升响应速度
                    Model = "qwen-flash",
                    Messages = new List<ChatMessage>
                    {
                        new ChatMessage { Role = "system", Content = prompt },
                        new ChatMessage { Role = "user", Content = context }
                    }
                };

                var response = await _chatClient.ChatAsync(request);
                var content = response.Choices.FirstOrDefault()?.Message?.Content;

                if (!string.IsNullOrEmpty(content))
                {
                    // 清理 Markdown 标记 (```json ... ```)
                    content = content.Replace("```json", "").Replace("```", "").Trim();
                    return JsonConvert.DeserializeObject<TemplateAnalysisResult>(content);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI 模板分析请求失败");
            }
            return null;
        }

        /// <summary>
        /// 回退分析模式 (读取第一行)
        /// </summary>
        private Task<TemplateAnalysisResult> FallbackAnalyzeAsync(List<IDictionary<string, object>> rows)
        {
            var result = new TemplateAnalysisResult { IsValid = true };
            if (rows.Count == 0)
            {
                result.IsValid = false;
                result.Message = "文件为空";
                return Task.FromResult(result);
            }

            // 假设第一行是表头
            var firstRow = rows[0];
            foreach (var key in firstRow.Keys)
            {
                var val = firstRow[key]?.ToString();
                if (!string.IsNullOrWhiteSpace(val))
                {
                    result.Fields.Add(new TemplateField
                    {
                        Name = val,
                        DataType = "String",
                        Description = "自动提取 (回退模式)"
                    });
                }
            }
            
            result.Message = $"基础模式解析完成，共 {result.Fields.Count} 个字段";
            return Task.FromResult(result);
        }
    }
}
