using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Common.Infrastructure.IO.Excel.Models;
using Common.Infrastructure.IO.Excel.Abstractions;
using MiniExcelLibs;

namespace Common.Infrastructure.IO.Excel.Services
{
    /// <summary>
    /// Excel 导入服务（基于 MiniExcel）
    /// 核心功能：
    /// 1. 从 Excel 读取数据并映射为实体对象
    /// 2. 自动验证数据（基于 DataAnnotations）
    /// 3. 收集所有错误，不要一行报错就停
    /// 4. 生成导入模板
    /// </summary>
    public class ExcelImportService : IExcelImporter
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
        /// 生成导入模板（只有表头，带字段说明和示例数据）
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="columnMapping">列映射（Excel 列标题 -> 属性名）</param>
        /// <returns>模板文件</returns>
        public async Task<ExportResult> GenerateTemplateAsync<T>(
            Dictionary<string, string> columnMapping)
        {
            // 参数验证
            if (columnMapping == null || !columnMapping.Any())
            {
                throw new ArgumentNullException(nameof(columnMapping), "列映射不能为空");
            }

            // 生成模板数据：表头 + 字段说明行 + 示例数据行
            var templateData = new List<Dictionary<string, object>>();

            // 第1行：字段说明（灰色背景）
            var descriptionRow = new Dictionary<string, object>();
            foreach (var (excelColumn, propName) in columnMapping)
            {
                // 获取字段说明（从 DataAnnotations 的 Display 特性）
                var description = GetFieldDescription<T>(propName);
                descriptionRow[excelColumn] = $"说明：{description}";
            }
            templateData.Add(descriptionRow);

            // 第2行：示例数据
            var exampleRow = new Dictionary<string, object>();
            foreach (var (excelColumn, propName) in columnMapping)
            {
                var example = GetFieldExample<T>(propName);
                exampleRow[excelColumn] = example;
            }
            templateData.Add(exampleRow);

            // 使用 MiniExcel 生成模板
            var stream = new MemoryStream();
            await stream.SaveAsAsync(templateData);
            stream.Position = 0;

            return new ExportResult(stream, "题目导入模板");
        }

        /// <summary>
        /// 获取字段说明（从 Display 特性）
        /// </summary>
        private string GetFieldDescription<T>(string propName)
        {
            var prop = typeof(T).GetProperty(propName);
            if (prop == null)
                return "请填写";

            // 获取 Display 特性
            var displayAttr = prop.GetCustomAttributes(typeof(DisplayAttribute), false)
                .FirstOrDefault() as DisplayAttribute;

            if (displayAttr != null)
            {
                return displayAttr.Name ?? "请填写";
            }

            // 获取 Required 特性
            var requiredAttr = prop.GetCustomAttributes(typeof(RequiredAttribute), false)
                .FirstOrDefault() as RequiredAttribute;

            return requiredAttr != null ? "必填" : "选填";
        }

        /// <summary>
        /// 获取字段示例值
        /// </summary>
        private string GetFieldExample<T>(string propName)
        {
            var prop = typeof(T).GetProperty(propName);
            if (prop == null)
                return "";

            var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            // 根据类型返回示例值
            if (propType.IsEnum)
            {
                var enumValues = Enum.GetValues(propType);
                return enumValues.Length > 0 ? enumValues.GetValue(0)?.ToString() ?? "" : "";
            }
            else if (propType == typeof(string))
            {
                if (propName.Contains("Content"))
                    return "这是一道示例题目";
                else if (propName.Contains("Answer"))
                    return "A";
                else if (propName.Contains("Title"))
                    return "示例标题";
                else
                    return "示例";
            }
            else if (propType == typeof(int) || propType == typeof(long))
            {
                return "1";
            }
            else if (propType == typeof(decimal) || propType == typeof(double))
            {
                return "5.0";
            }
            else if (propType == typeof(bool))
            {
                return "是";
            }

            return "";
        }

        /// <summary>
        /// 将 Excel 行数据映射为实体对象
        /// </summary>
        /// <typeparam name="T">实体类型</typeparam>
        /// <param name="row">Excel 行数据（列标题 -> 单元格值）</param>
        /// <param name="columnMapping">列映射（Excel 列标题 -> 属性名）</param>
        /// <returns>实体对象</returns>
        private T MapRowToEntity<T>(
            IDictionary<string, object> row,
            Dictionary<string, string> columnMapping) where T : new()
        {
            var entity = new T();

            // 遍历列映射
            foreach (var (excelColumn, propName) in columnMapping)
            {
                // 检查 Excel 行中是否有该列
                if (!row.TryGetValue(excelColumn, out var cellValue))
                {
                    continue; // 该列不存在，跳过
                }

                // 获取实体属性
                var prop = typeof(T).GetProperty(propName);
                if (prop == null || !prop.CanWrite)
                {
                    continue; // 属性不存在或只读，跳过
                }

                try
                {
                    // 处理空值
                    if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                    {
                        // 如果属性是值类型且不可空，跳过
                        if (prop.PropertyType.IsValueType && Nullable.GetUnderlyingType(prop.PropertyType) == null)
                        {
                            continue;
                        }
                        prop.SetValue(entity, null);
                        continue;
                    }

                    // 类型转换
                    var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                    // 特殊处理枚举类型
                    if (targetType.IsEnum)
                    {
                        // 尝试按名称解析
                        if (Enum.TryParse(targetType, cellValue.ToString(), true, out var enumValue))
                        {
                            prop.SetValue(entity, enumValue);
                        }
                        // 尝试按数值解析
                        else if (int.TryParse(cellValue.ToString(), out var intValue))
                        {
                            prop.SetValue(entity, Enum.ToObject(targetType, intValue));
                        }
                    }
                    // 特殊处理布尔类型
                    else if (targetType == typeof(bool))
                    {
                        var strValue = cellValue.ToString()?.ToLower();
                        var boolValue = strValue == "true" || strValue == "是" || strValue == "1" || strValue == "yes";
                        prop.SetValue(entity, boolValue);
                    }
                    // 其他类型使用 Convert.ChangeType
                    else
                    {
                        var convertedValue = Convert.ChangeType(cellValue, targetType);
                        prop.SetValue(entity, convertedValue);
                    }
                }
                catch (Exception ex)
                {
                    // 类型转换失败，抛出异常由外层捕获
                    throw new InvalidCastException($"字段 [{propName}] 类型转换失败：{ex.Message}");
                }
            }

            return entity;
        }
    }
}

