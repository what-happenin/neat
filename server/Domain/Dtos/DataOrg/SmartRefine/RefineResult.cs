using System.Collections.Generic;

namespace Domain.Dtos.DataOrg.SmartRefine
{
    /// <summary>
    /// 单条数据整理结果
    /// </summary>
    public class RefineResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 结构化数据 (整理后的结果)
        /// </summary>
        public object? Data { get; set; } 

        /// <summary>
        /// 问题列表 (警告/错误)
        /// </summary>
        public List<RefineIssue> Issues { get; set; } = new();
    }

    /// <summary>
    /// 整理过程中的问题
    /// </summary>
    public class RefineIssue
    {
        /// <summary>
        /// 问题代码
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// 问题描述
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 严重程度 (Warning, Error)
        /// </summary>
        public string Severity { get; set; } = "Warning"; 
    }
}
