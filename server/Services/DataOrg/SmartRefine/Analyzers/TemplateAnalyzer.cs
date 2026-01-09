using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Common.Infrastructure.AI.Abstractions.Chat;
using Common.Infrastructure.AI.Constants;
using Common.Infrastructure.Storage;
using DBFactory.Database;
using Common.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Model.Dtos.DataOrg.SmartRefine;
using Model.Entities.System;
using Newtonsoft.Json;

namespace Services.DataOrg.SmartRefine.Analyzers
{
    /// <summary>
    /// 模板分析器
    /// 负责解析 Excel 模板，提取字段结构和批注，并利用 AI 进行语义分析
    /// </summary>
    public class TemplateAnalyzer
    {
        private readonly IDbContextFactory _contextFactory;
        private readonly IFileStorage _fileStorage;
        private readonly IChatClient _chatClient;
        private readonly ILogger<TemplateAnalyzer> _logger;

        public TemplateAnalyzer(
            IDbContextFactory contextFactory,
            IFileStorage fileStorage,
            IChatClient chatClient,
            ILogger<TemplateAnalyzer> logger)
        {
            _contextFactory = contextFactory;
            _fileStorage = fileStorage;
            _chatClient = chatClient;
            _logger = logger;
        }

        /// <summary>
        /// 分析模板文件
        /// </summary>
        public async Task<TemplateAnalysisResult> AnalyzeAsync(long fileId)
        {
            var result = new TemplateAnalysisResult { IsValid = true };

            try
            {
                // 1. 获取文件
                using var context = _contextFactory.CreateContext(WriteRoRead.Read);
                var fileAsset = await context.Set<FileAsset>().FirstOrDefaultAsync(x => x.Id == fileId);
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
                var ext = Path.GetExtension(fileAsset.Path).ToLower();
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
                    Model = AiConstants.BailianModels.QwenFlash,
                    Messages = new List<ChatMessage>
                    {
                        new ChatMessage { Role = AiConstants.ChatRoles.System, Content = prompt },
                        new ChatMessage { Role = AiConstants.ChatRoles.User, Content = context }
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
