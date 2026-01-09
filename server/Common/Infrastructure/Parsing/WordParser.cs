using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
// using NPOI.HWPF; // 暂时注释，因命名空间解析问题
// using NPOI.HWPF.UserModel; 

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// Word (.docx, .doc) 解析器
    /// </summary>
    public class WordParser : IDocumentParser
    {
        static WordParser()
        {
            // 确保支持旧版编码 (GB2312 等)
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        public bool CanHandle(string fileExtension)
        {
            var ext = fileExtension?.ToLower();
            return ext == ".docx" || ext == ".doc";
        }

        public Task<List<object>> ParseAsync(Stream stream, object? context = null)
        {
            var segments = new List<object>();
            var position = stream.Position;

            // 1. 尝试解析 .docx (OpenXML)
            try
            {
                using var ms = new MemoryStream();
                stream.CopyTo(ms);
                ms.Position = 0;

                try 
                {
                    using var wordDoc = WordprocessingDocument.Open(ms, false);
                    var body = wordDoc.MainDocumentPart?.Document?.Body;
                    if (body != null)
                    {
                        // 段落文本
                        foreach (var p in body.Descendants<Paragraph>())
                        {
                            var text = string.Concat(p.Descendants<Text>().Select(t => t.Text));
                            if (!string.IsNullOrWhiteSpace(text))
                            {
                                segments.Add(text.Trim());
                            }
                        }

                        // 表格文本
                        foreach (var table in body.Descendants<Table>())
                        {
                            foreach (var row in table.Descendants<TableRow>())
                            {
                                var cellTexts = row.Descendants<TableCell>()
                                    .Select(c => string.Concat(c.Descendants<Text>().Select(t => t.Text)).Trim())
                                    .Where(t => !string.IsNullOrEmpty(t));
                                
                                var rowText = string.Join(" | ", cellTexts);
                                if (!string.IsNullOrWhiteSpace(rowText))
                                {
                                    segments.Add(rowText);
                                }
                            }
                        }
                        return Task.FromResult(segments);
                    }
                }
                catch
                {
                    // 如果 OpenXML 失败，重置流尝试其他格式
                    stream.Position = position;
                }
            }
            catch {}

            // 2. 尝试解析 .doc (NPOI)
            // TODO: 解决 NPOI.HWPF 命名空间缺失问题，暂时禁用 .doc 支持
            /*
            try
            {
                if (stream.CanSeek) stream.Position = position;
                
                var doc = new NPOI.HWPF.HWPFDocument(stream);
                var range = doc.GetRange();
                
                for (int i = 0; i < range.NumParagraphs; i++)
                {
                    var p = range.GetParagraph(i);
                    var text = p.Text().Trim();
                    text = text.Replace("\r", "").Replace("\a", "").Trim();

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        segments.Add(text);
                    }
                }
            }
            catch (Exception ex)
            {
                 segments.Add($"[Error] Word 解析失败: {ex.Message}");
            }
            */
            
            // 如果走到这里且是 .doc，说明不支持
            // 为了用户体验，如果是 .doc 且上面没处理，返回提示
            segments.Add("[Warning] .doc 格式解析暂未完全启用 (仅支持 .docx)。");

            return Task.FromResult(segments);
        }
    }
}
