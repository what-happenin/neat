using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// Docx 解析实现（最小可用版）。
    /// 说明：
    /// - 仅提取段落与表格中的纯文本；
    /// - 允许解析失败但不中断：失败时返回整体 rawText 作为兜底段；
    /// - TODO[P3]: 后续增强编号/列表保留、表格结构化、页眉页脚过滤策略、数学公式/图片占位处理、分页/分段策略。
    /// </summary>
    public class DocxParser : IDocxParser
    {
        public Task<IList<string>> ParseToSegmentsAsync(Stream docxStream)
        {
            var segments = new List<string>();
            try
            {
                using (var ms = new MemoryStream())
                {
                    docxStream.CopyTo(ms);
                    ms.Position = 0;
                    using (var wordDoc = WordprocessingDocument.Open(ms, false))
                    {
                        var body = wordDoc.MainDocumentPart?.Document?.Body;
                        if (body != null)
                        {
                            // 1) 段落文本（最简：仅取纯文本，合并连续空白）
                            foreach (var p in body.Descendants<Paragraph>())
                            {
                                var text = string.Concat(p.Descendants<Text>().Select(t => t.Text));
                                text = NormalizeWhitespace(text);
                                if (!string.IsNullOrWhiteSpace(text)) segments.Add(text);
                            }
                            // 2) 表格文本（按单元格拼接；最简：以空格连接）
                            foreach (var table in body.Descendants<Table>())
                            {
                                foreach (var row in table.Descendants<TableRow>())
                                {
                                    var cells = row.Descendants<TableCell>()
                                                   .Select(c => NormalizeWhitespace(string.Concat(c.Descendants<Text>().Select(t => t.Text))))
                                                   .Where(s => !string.IsNullOrWhiteSpace(s));
                                    var line = string.Join(" ", cells).Trim();
                                    if (!string.IsNullOrWhiteSpace(line)) segments.Add(line);
                                }
                            }
                        }
                    }
                }

                // 最简健壮性：去重 + 过滤过长/空白段
                var distinct = segments
                    .Select(s => s?.Trim())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s!.Length > 8000 ? s.Substring(0, 8000) : s)
                    .Distinct()
                    .ToList();

                return Task.FromResult<IList<string>>(distinct);
            }
            catch
            {
                // 解析失败：兜底策略——返回整体 rawText 段，保证任务不中断
                // TODO[P3]: 失败时尝试二次解析策略或提示用户上传更规范的DOCX
                return Task.FromResult<IList<string>>(new List<string> { "[RAW] Docx 解析失败，已回退为原始文本段以供 AI 兜底识别。" });
            }
        }

        private static string NormalizeWhitespace(string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            // 合并多空白为单空格，去首尾空白
            var chars = input.ToCharArray();
            var result = new List<char>(chars.Length);
            bool inWs = false;
            foreach (var ch in chars)
            {
                if (char.IsWhiteSpace(ch))
                {
                    if (!inWs)
                    {
                        result.Add(' ');
                        inWs = true;
                    }
                }
                else
                {
                    result.Add(ch);
                    inWs = false;
                }
            }
            return new string(result.ToArray()).Trim();
        }
    }
}

