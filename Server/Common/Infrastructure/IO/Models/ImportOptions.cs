using System.Collections.Generic;

namespace Common.Infrastructure.IO.Models
{
    /// <summary>
    /// 数据导入选项
    /// </summary>
    public class ImportOptions
    {
        /// <summary>
        /// 列映射（文件列标题 -> 属性名）
        /// </summary>
        public Dictionary<string, string> ColumnMapping { get; set; } = new Dictionary<string, string>();
    }
}
