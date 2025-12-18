using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// Docx 解析抽象：将 Word 文档解析为题目分段（字符串段落集合）。
    /// </summary>
    public interface IDocxParser
    {
        /// <summary>
        /// 解析 docx 输入流，输出字符串分段集合。
        /// 允许解析失败但不抛出，失败时返回包含 rawText 的集合作为兜底。
        /// </summary>
        Task<IList<string>> ParseToSegmentsAsync(Stream docxStream);
    }
}

