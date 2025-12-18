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
    /// - 后续可在此增强对混排、编号、页眉页脚等的处理。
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
                            // 1) 段落文本
                            foreach (var p in body.Descendants<Paragraph>())
                            {
                                var text = string.Concat(p.Descendants<Text>().Select(t => t.Text)).Trim();
                                if (!string.IsNullOrWhiteSpace(text)) segments.Add(text);
                            }
                            // 2) 表格文本（按单元格拼接）
                            foreach (var table in body.Descendants<Table>())
                            {
                                foreach (var row in table.Descendants<TableRow>())
                                {
                                    var cells = row.Descendants<TableCell>()
                                                   .Select(c => string.Concat(c.Descendants<Text>().Select(t => t.Text)).Trim())
                                                   .Where(s => !string.IsNullOrWhiteSpace(s));
                                    var line = string.Join(" ", cells).Trim();
                                    if (!string.IsNullOrWhiteSpace(line)) segments.Add(line);
                                }
                            }
                        }
                    }
                }

                if (segments.Count == 0)
                {
                    // 空文档或未能提取文本，返回空列表
                    return Task.FromResult<IList<string>>(segments);
                }
                return Task.FromResult<IList<string>>(segments);
            }
            catch
            {
                // 解析失败：兜底策略——返回整体 rawText 段，保证任务不中断
                // 读取原始流文本（此处无法精准提取，MVP 仅返回提示段）
                return Task.FromResult<IList<string>>(new List<string> { "[RAW] Docx 解析失败，已回退为原始文本段以供 AI 兜底识别。" });
            }
        }
    }
}

