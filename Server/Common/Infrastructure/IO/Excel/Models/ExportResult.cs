using System.IO;

namespace Common.Infrastructure.IO.Excel.Models
{
    /// <summary>
    /// Excel 导出结果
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
        /// <param name="fileName">文件名（自动添加 .xlsx 扩展名）</param>
        public ExportResult(MemoryStream stream, string fileName)
        {
            Stream = stream;
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            FileName = fileName.EndsWith(".xlsx") ? fileName : $"{fileName}.xlsx";
        }
    }
}

