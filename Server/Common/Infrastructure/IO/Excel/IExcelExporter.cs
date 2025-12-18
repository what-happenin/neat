using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Common.Infrastructure.IO.Excel
{
    /// <summary>
    /// 通用 Excel 导出抽象
    /// </summary>
    public interface IExcelExporter
    {
        /// <summary>
        /// 通用导出：将数据行导出为 Excel 流。
        /// - data: 行数据（字典），由业务层决定字段内容与含义；
        /// - sheetName: 工作表名称；
        /// - columns: 可选列顺序，null 则以第一行的键集合为列头。
        /// </summary>
        Task<Stream> ExportAsync(IEnumerable<IDictionary<string, object?>> data, string sheetName = "Sheet1", string[]? columns = null);
    }
}

