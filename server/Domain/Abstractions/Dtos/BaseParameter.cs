using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Abstractions.Dtos
{
    /// <summary>
    /// 基本参数
    /// </summary>
    public class BaseParameter
    {
        /// <summary>
        /// 所属站点
        /// </summary>
        public int SiteId { get; set; }
        /// <summary>
        /// 查询关健字
        /// </summary>
        public string? Keyword { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; } = -1;
        /// <summary>
        /// 排序
        /// </summary>
        public string? OrderBy { get; set; }
        /// <summary>
        /// 显示字段,以逗号分隔
        /// </summary>
        public string? Fields { get; set; }

        /// <summary>
        /// 列表数据导出文件格式 导出格式（xlsx, csv, pdf, docx），默认 xlsx
        /// </summary>
        public string? Format { get; set; } = "xlsx";
    }
}
