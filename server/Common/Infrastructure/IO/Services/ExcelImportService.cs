using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Abstractions;
using Common.Infrastructure.IO.Helpers;
using Common.Infrastructure.IO.Models;
using MiniExcelLibs;

namespace Common.Infrastructure.IO.Services
{
    /// <summary>
    /// Excel 导入服务（基于 MiniExcel）
    /// </summary>
    public class ExcelImportService : IDataImporter
    {
        /// <summary>
        /// 从 Excel 导入数据
        /// </summary>
        public async Task<ImportResult<T>> ImportAsync<T>(
            Stream stream,
            Dictionary<string, string> columnMapping) where T : class, new()
        {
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
                var rows = stream.Query(useHeaderRow: true).ToList();

                // 跳过说明行（如果存在）
                var dataRows = rows.Skip(1).ToList();

                for (int i = 0; i < dataRows.Count; i++)
                {
                    var row = dataRows[i] as IDictionary<string, object>;
                    if (row == null) continue;

                    var rowNumber = i + 3; // Excel 行号（1=表头，2=说明行，3开始是数据）

                    try
                    {
                        var entity = MapRowToEntity<T>(row, columnMapping, rowNumber);

                        var validationResults = new List<ValidationResult>();
                        var validationContext = new ValidationContext(entity);

                        if (Validator.TryValidateObject(entity, validationContext, validationResults, validateAllProperties: true))
                        {
                            result.SuccessData.Add(entity);
                            result.SuccessCount++;
                        }
                        else
                        {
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
                        result.Errors.Add(new ImportError(rowNumber, "Unknown", ex.Message));
                        result.FailureCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"读取 Excel 文件失败：{ex.Message}", ex);
            }

            return await Task.FromResult(result);
        }

        /// <summary>
        /// 生成导入模板（简单版本）
        /// </summary>
        public Task<ExportResult> GenerateTemplateAsync(Dictionary<string, string> columnMapping)
        {
            var options = new TemplateOptions
            {
                ColumnMapping = columnMapping,
                GetFieldDescription = null // 不提供说明
            };
            return GenerateTemplateAsync(options);
        }

        /// <summary>
        /// 生成导入模板（完整版本）
        /// </summary>
        public async Task<ExportResult> GenerateTemplateAsync(TemplateOptions options)
        {
            if (options?.ColumnMapping == null || !options.ColumnMapping.Any())
            {
                throw new ArgumentNullException(nameof(options), "列映射不能为空");
            }

            try
            {
                var memoryStream = new MemoryStream();

                // 创建模板数据
                var templateData = new List<Dictionary<string, object>>
                {
                    // 第一行：表头
                    options.ColumnMapping.Keys.ToDictionary(k => k, k => (object)k)
                };

                // 第二行：字段说明（如果提供了说明函数）
                if (options.GetFieldDescription != null)
                {
                    var descriptionRow = new Dictionary<string, object>();
                    foreach (var (excelColumn, propertyName) in options.ColumnMapping)
                    {
                        var description = options.GetFieldDescription(propertyName) ?? "可选";
                        descriptionRow[excelColumn] = description;
                    }
                    templateData.Add(descriptionRow);
                }

                // 生成 Excel 文件
                await memoryStream.SaveAsAsync(templateData);
                memoryStream.Position = 0;

                // 调整列宽
                var adjustedStream = ExcelColumnHelper.AutoFitColumns(
                    memoryStream,
                    options.MinColumnWidth,
                    options.MaxColumnWidth,
                    options.ColumnMaxWidths
                );

                var fileName = $"导入模板_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                return new ExportResult(adjustedStream, fileName, contentType);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"生成导入模板失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 动态导入数据（不依赖特定实体类型）
        /// </summary>
        public async Task<List<Dictionary<string, object>>> ImportDynamicAsync(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));

            try
            {
                // 使用 MiniExcel 直接读取为动态对象列表
                var rows = stream.Query(useHeaderRow: true).ToList();
                var result = new List<Dictionary<string, object>>();

                foreach (IDictionary<string, object> row in rows)
                {
                    // 过滤掉空行或无效数据
                    if (row != null && row.Keys.Count > 0)
                    {
                        // 转换为 Dictionary<string, object> 以便后续处理
                        result.Add(new Dictionary<string, object>(row));
                    }
                }

                return await Task.FromResult(result);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"读取 Excel 文件失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 将单行数据映射到实体对象
        /// </summary>
        private T MapRowToEntity<T>(IDictionary<string, object> row, Dictionary<string, string> columnMapping, int rowNumber) where T : class, new()
        {
            var entity = new T();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance).ToDictionary(p => p.Name, p => p);

            foreach (var mapping in columnMapping)
            {
                var excelColumnName = mapping.Key;
                var propertyName = mapping.Value;

                if (row.TryGetValue(excelColumnName, out var cellValue) && cellValue != null && properties.TryGetValue(propertyName, out var propInfo))
                {
                    try
                    {
                        var targetType = Nullable.GetUnderlyingType(propInfo.PropertyType) ?? propInfo.PropertyType;
                        object? convertedValue;

                        if (targetType.IsEnum)
                        {
                            var stringValue = cellValue?.ToString();
                            convertedValue = ParseEnum(targetType, stringValue);
                        }
                        else
                        {
                            convertedValue = Convert.ChangeType(cellValue, targetType);
                        }

                        propInfo.SetValue(entity, convertedValue);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"行 {rowNumber} 的字段 [{excelColumnName}] 值 '{cellValue}' 转换为属性 '{propertyName}' 失败：{ex.Message}", ex);
                    }
                }
            }

            return entity;
        }

        /// <summary>
        /// 解析枚举值
        /// </summary>
        private object? ParseEnum(Type enumType, string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            try
            {
                return Enum.Parse(enumType, value, true);
            }
            catch (ArgumentException)
            {
                // 尝试按 Description 特性解析
                foreach (var field in enumType.GetFields())
                {
                    var attribute = field.GetCustomAttribute<DescriptionAttribute>();
                    if (attribute?.Description?.Equals(value, StringComparison.OrdinalIgnoreCase) == true)
                    {
                        return field.GetValue(null);
                    }
                }

                throw new ArgumentException($"无法将值 '{value}' 转换为枚举类型 {enumType.Name}。未找到匹配的名称或描述。");
            }
        }
    }
}
