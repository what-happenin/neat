using System;
using System.Collections.Generic;

namespace Common.Infrastructure.IO.Models
{
    /// <summary>
    /// 模板生成选项
    /// </summary>
    public class TemplateOptions
    {
        /// <summary>
        /// 列映射（Excel 列标题 -> 属性名）
        /// </summary>
        public Dictionary<string, string> ColumnMapping { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// 字段说明获取函数（属性名 -> 说明文本）
        /// </summary>
        public Func<string, string>? GetFieldDescription { get; set; }

        /// <summary>
        /// 最小列宽
        /// </summary>
        public int MinColumnWidth { get; set; } = 15;

        /// <summary>
        /// 最大列宽
        /// </summary>
        public int MaxColumnWidth { get; set; } = 60;

        /// <summary>
        /// 特定列的最大宽度限制（列索引 -> 最大宽度）
        /// </summary>
        public Dictionary<int, int> ColumnMaxWidths { get; set; } = new Dictionary<int, int>();
    }
}

