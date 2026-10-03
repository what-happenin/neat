using Core.Infrastructure.Parsing;
using Core.Infrastructure.Realtime.Abstractions;
using Core.Infrastructure.Storage;
using Core.Infrastructure.Urls;
using Contracts;
using Microsoft.Extensions.Logging;
using Domain.Dtos.DataOrg.SmartRefine;

namespace Services.Modules.DataOrg.SmartRefine.Loaders
{
    public class SourceDataLoader
    {
        private readonly IFileAssetService _fileAssetService;
        private readonly IFileStorage _fileStorage;
        private readonly IEnumerable<IDocumentParser> _parsers;
        private readonly IRealtimeService _realtimeService;
        private readonly IFileUrlProvider _urlProvider;
        private readonly ILogger<SourceDataLoader> _logger;

        public SourceDataLoader(
            IFileAssetService fileAssetService,
            IFileStorage fileStorage,
            IEnumerable<IDocumentParser> parsers,
            IRealtimeService realtimeService,
            IFileUrlProvider urlProvider,
            ILogger<SourceDataLoader> logger)
        {
            _fileAssetService = fileAssetService;
            _fileStorage = fileStorage;
            _parsers = parsers;
            _realtimeService = realtimeService;
            _urlProvider = urlProvider;
            _logger = logger;
        }

        public async Task<List<Dictionary<string, object>>> LoadSourceDataAsync(long jobId, SmartRefineJobMeta meta, string? userId)
        {
            if (meta.SourceFileIds == null || !meta.SourceFileIds.Any())
            {
                if (meta.SourceFileId > 0)
                {
                    meta.SourceFileIds = new List<long> { meta.SourceFileId };
                }
                else
                {
                    return new List<Dictionary<string, object>>();
                }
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

                var fileName = Path.GetFileName(fileAsset.Path);

                try
                {
                    var extension = Path.GetExtension(fileName);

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
                        if (p is PdfParser)
                        {
                            statusMsg += " (PDF 文本提取中)";
                        }
                        else if (p is AliyunOcrParser)
                        {
                            statusMsg += " (OCR 识别中，请稍候)";
                        }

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
                                if (stream.CanSeek)
                                {
                                    stream.Position = 0;
                                }

                                await _fileStorage.SaveAsync(stream, tempOcrKey, "application/octet-stream");
                                contextUrl = _urlProvider.ToPublicUrl(tempOcrKey);
                            }

                            // 3. 执行解析
                            if (stream.CanSeek)
                            {
                                stream.Position = 0;
                            }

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
                            if (item is string s)
                            {
                                totalCharCount += s.Length;
                            }
                            else if (item is Dictionary<string, object> d && d.TryGetValue("Content", out object? value))
                            {
                                totalCharCount += value?.ToString()?.Length ?? 0;
                            }

                            if (totalCharCount > 100)
                            {
                                break;
                            }
                        }
                        if (totalCharCount < 100)
                        {
                            isContentTooShort = true;
                        }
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

        private async Task SendLogAsync(string? userId, long jobId, string message)
        {
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("[SourceDataLoader] SendLogAsync Skip: userId is null/empty. JobId={JobId}, Msg={Msg}", jobId, message);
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
                _logger.LogError(ex, "[SourceDataLoader] SendLogAsync Failed. UserId={UserId}, JobId={JobId}", userId, jobId);
            }
        }
    }
}
