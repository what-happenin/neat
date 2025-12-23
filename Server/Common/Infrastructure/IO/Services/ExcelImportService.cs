using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Models;
using Common.Infrastructure.IO.Abstractions;
using MiniExcelLibs;

namespace Common.Infrastructure.IO.Services
{
    /// <summary>
    /// Excel 导入服务（基于 MiniExcel）
    /// 核心功能：
    /// 1. 从 Excel 读取数据并映射为实体对象
    /// 2. 自动验证数据（基于 DataAnnotations）
    /// 3. 收集所有错误，不要一行报错就停
    /// 4. 生成导入模板
    /// </summary>
    public class ExcelImportService : IDataImporter
    {
        /// <summary>
        /// 从 Excel 导入数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="stream">Excel 文件流</param>
        /// <param name="columnMapping">列映射（Excel 列标题 -> 属性名）</param>
        /// <returns>导入结果</returns>
        public async Task<ImportResult<T>> ImportAsync<T>(
            Stream stream,
            Dictionary<string, string> columnMapping) where T : class, new()
        {
            // 参数验证
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (columnMapping == null || !columnMapping.Any())
            {
                throw new ArgumentNullException(nameof(columnMapping), "列映射不能为空");
            }

            var result = new ImportResult<T>();

            try
            {
                // 使用 MiniExcel 读取数据（第一行作为表头）
                // 注意：使用 Dictionary<string, object> 避免类型映射问题
                var rows = stream.Query(useHeaderRow: true).ToList();

                // 遍历每一行数据
                for (int i = 0; i < rows.Count; i++)
                {
                    var row = rows[i] as IDictionary<string, object>;
                    if (row == null) continue;

                    var rowNumber = i + 2; // Excel 行号（从 2 开始，1 是表头）

                    try
                    {
                        // 将 Excel 行数据映射为实体对象
                        var entity = MapRowToEntity<T>(row, columnMapping);

                        // 数据验证（基于 DataAnnotations）
                        var validationResults = new List<ValidationResult>();
                        var validationContext = new ValidationContext(entity);

                        if (Validator.TryValidateObject(entity, validationContext, validationResults, validateAllProperties: true))
                        {
                            // 验证通过，添加到成功列表
                            result.SuccessData.Add(entity);
                            result.SuccessCount++;
                        }
                        else
                        {
                            // 验证失败，收集错误信息
                            foreach (var validationResult in validationResults)
                            {
                                var fieldName = validationResult.MemberNames.FirstOrDefault() ?? "Unknown";
                                var errorMessage = validationResult.ErrorMessage ?? "验证失败";

                                result.Errors.Add(new ImportError(rowNumber, fieldName, errorMessage));
                            }
                            result.FailureCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        // 映射或其他异常，记录错误
                        result.Errors.Add(new ImportError(rowNumber, "Unknown", ex.Message));
                        result.FailureCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                // 文件读取失败
                throw new InvalidOperationException($"读取 Excel 文件失败：{ex.Message}", ex);
            }

            return await Task.FromResult(result);
        }

        /// <summary>
        /// 生成导入模板（只有表头）
        /// </summary>
        /// <param name="columnMapping">列映射（Excel 列标题 -> 属性名）</param>
        /// <returns>模板文件</returns>
        public async Task<ExportResult> GenerateTemplateAsync(Dictionary<string, string> columnMapping)
        {
            var stream = new MemoryStream();
            await stream.SaveAsAsync(new[] { columnMapping.Keys.ToArray() });
            stream.Position = 0;
            return new ExportResult(stream, "模板.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        /// <summary>
        /// 将 Excel 行数据映射为实体对象
        /// </summary>
        private T MapRowToEntity<T>(
            IDictionary<string, object> row,
            Dictionary<string, string> columnMapping) where T : new()
        {
            var entity = new T();

            foreach (var (excelColumn, propName) in columnMapping)
            {
                if (!row.TryGetValue(excelColumn, out var cellValue) || cellValue == null)
                {
                    continue;
                }

                var prop = typeof(T).GetProperty(propName);
                if (prop == null || !prop.CanWrite)
                {
                    continue;
                }

                try
                {
                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                    var convertedValue = Convert.ChangeType(cellValue, targetType);
                    prop.SetValue(entity, convertedValue);
                }
                catch (Exception ex)
                {
                    throw new InvalidCastException($"字段 [{propName}] 类型转换失败：{ex.Message}");
                }
            }

            return entity;
        }
    }
}
