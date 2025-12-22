using System.Collections.Generic;
using System.Linq;

namespace Common.Infrastructure.IO.Excel.Models
{
    /// <summary>
    /// Excel 导入结果
    /// 设计说明：
    /// 1. 收集所有错误，不要一行报错就停
    /// 2. 区分成功和失败的数据
    /// 3. 提供详细的错误信息（行号、字段、错误原因）
    /// 4. 可选生成错误文件，便于用户修正
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class ImportResult<T>
    {
        /// <summary>
        /// 成功导入的条数
        /// </summary>
        public int SuccessCount { get; set; }

        /// <summary>
        /// 失败的条数
        /// </summary>
        public int FailureCount { get; set; }

        /// <summary>
        /// 成功导入的数据列表
        /// </summary>
        public List<T> SuccessData { get; set; } = new();

        /// <summary>
        /// 错误详情列表
        /// </summary>
        public List<ImportError> Errors { get; set; } = new();

        /// <summary>
        /// 错误文件（可选，包含所有失败的行）
        /// </summary>
        public byte[]? ErrorFile { get; set; }

        /// <summary>
        /// 是否有错误
        /// </summary>
        public bool HasErrors => Errors.Any();

        /// <summary>
        /// 总处理行数
        /// </summary>
        public int TotalCount => SuccessCount + FailureCount;
    }

    /// <summary>
    /// 导入错误详情
    /// </summary>
    public class ImportError
    {
        /// <summary>
        /// Excel 行号（从 2 开始，1 是表头）
        /// </summary>
        public int RowNumber { get; set; }

        /// <summary>
        /// 错误字段名
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="rowNumber">行号</param>
        /// <param name="fieldName">字段名</param>
        /// <param name="errorMessage">错误信息</param>
        public ImportError(int rowNumber, string fieldName, string errorMessage)
        {
            RowNumber = rowNumber;
            FieldName = fieldName;
            ErrorMessage = errorMessage;
        }

        /// <summary>
        /// 格式化错误信息（便于显示）
        /// </summary>
        /// <returns>格式化后的错误信息</returns>
        public override string ToString()
        {
            return $"第 {RowNumber} 行，字段 [{FieldName}]：{ErrorMessage}";
        }
    }
}

