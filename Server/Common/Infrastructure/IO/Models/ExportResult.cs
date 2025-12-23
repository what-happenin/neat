using System.IO;

namespace Common.Infrastructure.IO.Models
{
    /// <summary>
    /// 通用导出结果
    /// </summary>
    public class ExportResult
    {
        /// <summary>
        /// 文件流
        /// </summary>
        public MemoryStream Stream { get; set; }

        /// <summary>
        /// 内容类型（MIME Type）
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// 文件名（含扩展名）
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="stream">文件流</param>
        /// <param name="fileName">文件名</param>
        /// <param name="contentType">内容类型</param>
        public ExportResult(MemoryStream stream, string fileName, string contentType)
        {
            Stream = stream;
            FileName = fileName;
            ContentType = contentType;
        }
    }
}

