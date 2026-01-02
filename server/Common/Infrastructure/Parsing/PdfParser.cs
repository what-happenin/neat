using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// PDF 解析器 (基于 PdfPig)
    /// </summary>
    public class PdfParser : IDocumentParser
    {
        public bool CanHandle(string fileExtension)
        {
            return fileExtension?.ToLower() == ".pdf";
        }

        public Task<List<object>> ParseAsync(Stream stream, object? context = null)
        {
            var segments = new List<object>();

            try
            {
                // PdfPig 需要 Seekable stream
                using var document = PdfDocument.Open(stream);
                
                foreach (var page in document.GetPages())
                {
                    // 简单按行获取文本 (或者使用 page.Text)
                    // Words 包含坐标信息，可以用于更复杂的布局分析
                    var text = page.Text;

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        // 简单处理：按换行符分割，或者整页作为一个段落
                        // 这里选择按换行符分割，模拟段落
                        var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var line in lines)
                        {
                            var trimmed = line.Trim();
                            if (!string.IsNullOrWhiteSpace(trimmed))
                            {
                                segments.Add(trimmed);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                segments.Add($"[Error] PDF 解析失败: {ex.Message}");
            }

            return Task.FromResult(segments);
        }
    }
}
