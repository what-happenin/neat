using System.Collections.Generic;

namespace Common.Infrastructure.IO.Models
{
    /// <summary>
    /// 数据导出选项
    /// </summary>
    public class ExportOptions
    {

        public string Title { get; set; } = string.Empty;
        /// <summary>
        /// 文件名（不含扩展名）
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// 列映射
        /// </summary>
        public Dictionary<string, string> ColumnMapping { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 特定格式的选项
        /// </summary>
        public object? FormatSpecificOptions { get; set; } = new object();
    }
}

