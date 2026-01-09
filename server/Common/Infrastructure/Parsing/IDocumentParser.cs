using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.Parsing
{
    /// <summary>
    /// 统一文档解析接口 (Strategy Pattern)
    /// </summary>
    public interface IDocumentParser
    {
        /// <summary>
        /// 是否支持该文件格式
        /// </summary>
        bool CanHandle(string fileExtension);

        /// <summary>
        /// 解析文档内容
        /// </summary>
        /// <param name="stream">文件流 (本地解析使用)</param>
        /// <param name="context">上下文信息 (如 OCR 需要的公网 URL)</param>
        /// <returns>返回解析后的数据片段列表 (Excel为行，Word为段落)</returns>
        Task<List<object>> ParseAsync(Stream stream, object? context = null);
    }
}
