---
title: Excel 导入导出架构设计方案
---

# Excel 导入导出架构设计方案

> **文档版本**: v1.0  
> **创建日期**: 2025-12-22  
> **适用场景**: EDUA 项目及未来小团队复用  
> **设计原则**: 简单实用、易于维护、便于扩展

---

## 📋 目录

1. [核心定位](#1-核心定位)
2. [技术选型](#2-技术选型)
3. [架构设计](#3-架构设计)
4. [核心能力](#4-核心能力)
5. [实施方案](#5-实施方案)
6. [使用示例](#6-使用示例)
7. [注意事项](#7-注意事项)

---

## 1. 核心定位

### 1.1 Excel 功能的定位

**Excel = 基础设施组件（Infrastructure Component）**

- ✅ 不是随便写个工具类
- ✅ 不是独立微服务
- ✅ 应该做成"可复用模块"

### 1.2 设计目标

| 目标 | 说明 |
|------|------|
| **简单** | 个人开发能快速上手 |
| **专业** | 进公司/团队不会被推翻 |
| **可复用** | 其他项目可直接复制 |
| **可维护** | 代码清晰，易于扩展 |

---

## 2. 技术选型

### 2.1 .NET 生态下的选择

| 库 | 优点 | 缺点 | 推荐度 |
|----|------|------|--------|
| **MiniExcel** | 性能好、API简洁、完全免费 | 功能相对简单 | ⭐⭐⭐⭐⭐ |
| **ClosedXML** | MIT协议、API友好、功能全 | 大数据量性能一般 | ⭐⭐⭐⭐ |
| **EPPlus** | 性能好、功能强大 | 商用需授权 | ⭐⭐⭐⭐ |
| **NPOI** | 功能强、免费 | API复杂、偏底层 | ⭐⭐⭐ |

### 2.2 推荐方案

#### ✅ 第一推荐：MiniExcel

**理由**：

1. **完全免费**：无商业授权风险
2. **性能优秀**：流式读写，内存占用低
3. **API 简洁**：学习成本低，代码量少
4. **适合个人和小团队**：维护成本低

**适用场景**：

- ✅ 个人项目
- ✅ 小团队内部工具
- ✅ 数据量 < 100,000 条
- ✅ 不需要复杂样式

#### ⚠️ 备选方案：ClosedXML

**何时选择**：

- 需要复杂的 Excel 样式
- 需要公式支持
- 需要图表功能

---

## 3. 架构设计

### 3.1 模块结构

```
EDUA.Excel (基础设施组件)
├── Abstractions/           # 抽象接口
│   ├── IExcelExporter.cs  # 导出接口
│   └── IExcelImporter.cs  # 导入接口
├── Export/                 # 导出实现
│   └── ExcelExportService.cs
├── Import/                 # 导入实现
│   └── ExcelImportService.cs
├── Models/                 # 数据模型
│   ├── ExportRequest.cs   # 导出请求
│   ├── ImportResult.cs    # 导入结果
│   └── ColumnMapping.cs   # 列映射
└── Common/                 # 公共工具
    └── ExcelHelper.cs     # 辅助方法
```

### 3.2 调用流程

#### 导出流程

```
Controller
   ↓
ExcelExportService (封装层)
   ↓
QueryProvider (数据查询)
   ↓
MiniExcel (底层库)
   ↓
HttpResponse (文件流)
```

#### 导入流程

```
Controller
   ↓
ExcelImportService (封装层)
   ↓
RowValidator (行验证)
   ↓
ErrorCollector (errors收集)
   ↓
ImportResult (成功/失败/errors详情)
```

### 3.3 设计原则

1. **统一入口**：不允许 Controller 直接操作底层库
2. **接口抽象**：便于未来替换底层实现
3. **同步优先**：异步预留接口，但不强制使用
4. **errors友好**：导入必须有详细的errors反馈

---

## 4. 核心能力

### 4.1 统一导出入口

**目标**：Controller 不应该关心 Excel 细节

```csharp
// ❌ 不推荐：Controller 直接操作 Excel
[HttpGet("export")]
public async Task<IActionResult> Export()
{
    var data = await _service.GetAllAsync();
    var stream = new MemoryStream();
    await stream.SaveAsAsync(data);  // Controller 知道了 Excel 细节
    return File(stream, "...", "file.xlsx");
}

// ✅ 推荐：通过服务层封装
[HttpGet("export")]
public async Task<IActionResult> Export([FromQuery] QuestionParameter param)
{
    var result = await _excelExportService.ExportAsync<QuestionDto>(
        queryFunc: () => _questionService.GetAllForExportAsync(param),
        columnMapping: QuestionExportConfig.Columns,
        fileName: "题目列表"
    );
    
    return File(result.Stream, result.ContentType, result.FileName);
}
```

### 4.2 导入errors收集机制

**目标**：不要一行报错就停，要收集所有errors

```csharp
public class ImportResult<T>
{
    public int SuccessCount { get; set; }        // 成功条数
    public int FailureCount { get; set; }        // 失败条数
    public List<T> SuccessData { get; set; }     // 成功的数据
    public List<ImportError> Errors { get; set; } // errors详情
    public byte[]? ErrorFile { get; set; }       // errors文件（可选）
}

public class ImportError
{
    public int RowNumber { get; set; }           // 行号
    public string FieldName { get; set; }        // 字段名
    public string ErrorMessage { get; set; }     // errors信息
}
```

### 4.3 模板机制

**目标**：避免用户导入错列、顺序乱、少列

```csharp
// 每个导入点提供模板下载
[HttpGet("template")]
public IActionResult DownloadTemplate()
{
    var template = _excelImportService.GenerateTemplate<QuestionDto>(
        columnMapping: QuestionImportConfig.Columns
    );
    
    return File(template.Stream, template.ContentType, "题目导入模板.xlsx");
}
```

### 4.4 权限与数据范围

**目标**：导出时考虑权限和数据范围

```csharp
// 预留权限检查
public async Task<ExportResult> ExportAsync<T>(
    Func<Task<List<T>>> queryFunc,
    Dictionary<string, string> columnMapping,
    string fileName,
    ExportOptions? options = null)  // 预留选项
{
    // 检查权限
    if (options?.MaxRows.HasValue == true)
    {
        var data = await queryFunc();
        if (data.Count > options.MaxRows.Value)
        {
            throw new InvalidOperationException($"导出数据量超过限制（最大 {options.MaxRows} 条）");
        }
    }
    
    // ... 导出逻辑
}
```

### 4.5 大数据量兜底

**目标**：结构上支持异步，策略上先不用

```csharp
public enum ExportMode
{
    Sync,   // 同步（默认）
    Async   // 异步（预留）
}

// 接口设计
public interface IExcelExportService
{
    // 同步导出（当前使用）
    Task<ExportResult> ExportAsync<T>(...);
    
    // 异步导出（预留）
    Task<string> ExportAsyncWithTask<T>(...);  // 返回任务ID
    Task<ExportResult> GetExportResultAsync(string taskId);  // 获取结果
}
```

---

## 5. 实施方案

### 5.1 项目结构

```
edua/Server/
├── Common/
│   └── Infrastructure/
│       └── IO/
│           └── Excel/
│               ├── Abstractions/
│               │   ├── IExcelExporter.cs
│               │   └── IExcelImporter.cs
│               ├── Export/
│               │   └── ExcelExportService.cs
│               ├── Import/
│               │   └── ExcelImportService.cs
│               ├── Models/
│               │   ├── ExportRequest.cs
│               │   ├── ExportResult.cs
│               │   ├── ImportResult.cs
│               │   └── ImportError.cs
│               └── Common/
│                   └── ExcelHelper.cs
├── API/
│   └── Controllers/
│       └── Testing/
│           └── QuestionController.cs
└── Services/
    └── Testing/
        ├── QuestionService.cs
        └── Config/
            ├── QuestionExportConfig.cs  # 导出配置
            └── QuestionImportConfig.cs  # 导入配置
```

### 5.2 核心接口定义

#### IExcelExporter.cs

```csharp
namespace Common.Infrastructure.IO.Excel.Abstractions
{
    /// <summary>
    /// Excel 导出接口
    /// </summary>
    public interface IExcelExporter
    {
        /// <summary>
        /// 导出数据到 Excel
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据列表</param>
        /// <param name="columnMapping">列映射（属性名 -> 列标题）</param>
        /// <param name="fileName">文件名（不含扩展名）</param>
        /// <returns>导出结果</returns>
        Task<ExportResult> ExportAsync<T>(
            IEnumerable<T> data,
            Dictionary<string, string> columnMapping,
            string fileName);
    }
}
```

#### IExcelImporter.cs

```csharp
namespace Common.Infrastructure.IO.Excel.Abstractions
{
    /// <summary>
    /// Excel 导入接口
    /// </summary>
    public interface IExcelImporter
    {
        /// <summary>
        /// 从 Excel 导入数据
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="stream">Excel 文件流</param>
        /// <param name="columnMapping">列映射（列标题 -> 属性名）</param>
        /// <returns>导入结果</returns>
        Task<ImportResult<T>> ImportAsync<T>(
            Stream stream,
            Dictionary<string, string> columnMapping) where T : class, new();
        
        /// <summary>
        /// 生成导入模板
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="columnMapping">列映射</param>
        /// <returns>模板文件流</returns>
        Task<ExportResult> GenerateTemplateAsync<T>(
            Dictionary<string, string> columnMapping);
    }
}
```

### 5.3 数据模型

#### ExportResult.cs

```csharp
namespace Common.Infrastructure.IO.Excel.Models
{
    /// <summary>
    /// 导出结果
    /// </summary>
    public class ExportResult
    {
        public MemoryStream Stream { get; set; }
        public string ContentType { get; set; } = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public string FileName { get; set; }
        
        public ExportResult(MemoryStream stream, string fileName)
        {
            Stream = stream;
            FileName = fileName.EndsWith(".xlsx") ? fileName : $"{fileName}.xlsx";
        }
    }
}
```

#### ImportResult.cs

```csharp
namespace Common.Infrastructure.IO.Excel.Models
{
    /// <summary>
    /// 导入结果
    /// </summary>
    public class ImportResult<T>
    {
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<T> SuccessData { get; set; } = new();
        public List<ImportError> Errors { get; set; } = new();
        public byte[]? ErrorFile { get; set; }
        
        public bool HasErrors => Errors.Any();
    }
    
    /// <summary>
    /// 导入errors
    /// </summary>
    public class ImportError
    {
        public int RowNumber { get; set; }
        public string FieldName { get; set; }
        public string ErrorMessage { get; set; }
        
        public ImportError(int rowNumber, string fieldName, string errorMessage)
        {
            RowNumber = rowNumber;
            FieldName = fieldName;
            ErrorMessage = errorMessage;
        }
    }
}
```

### 5.4 导出服务实现

#### ExcelExportService.cs

```csharp
using Common.Infrastructure.IO.Excel.Abstractions;
using Common.Infrastructure.IO.Excel.Models;
using MiniExcelLibs;

namespace Common.Infrastructure.IO.Excel.Export
{
    /// <summary>
    /// Excel 导出服务（基于 MiniExcel）
    /// </summary>
    public class ExcelExportService : IExcelExporter
    {
        public async Task<ExportResult> ExportAsync<T>(
            IEnumerable<T> data,
            Dictionary<string, string> columnMapping,
            string fileName)
        {
            // 转换数据格式（属性名 -> 列标题）
            var exportData = data.Select(item =>
            {
                var dict = new Dictionary<string, object>();
                foreach (var (propName, displayName) in columnMapping)
                {
                    var prop = typeof(T).GetProperty(propName);
                    if (prop != null)
                    {
                        var value = prop.GetValue(item);
                        dict[displayName] = value ?? string.Empty;
                    }
                }
                return dict;
            });
            
            // 生成 Excel
            var stream = new MemoryStream();
            await stream.SaveAsAsync(exportData);
            stream.Position = 0;
            
            return new ExportResult(stream, fileName);
        }
    }
}
```

### 5.5 导入服务实现

#### ExcelImportService.cs

```csharp
using Common.Infrastructure.IO.Excel.Abstractions;
using Common.Infrastructure.IO.Excel.Models;
using MiniExcelLibs;
using System.ComponentModel.DataAnnotations;

namespace Common.Infrastructure.IO.Excel.Import
{
    /// <summary>
    /// Excel 导入服务（基于 MiniExcel）
    /// </summary>
    public class ExcelImportService : IExcelImporter
    {
        public async Task<ImportResult<T>> ImportAsync<T>(
            Stream stream,
            Dictionary<string, string> columnMapping) where T : class, new()
        {
            var result = new ImportResult<T>();
            var rows = stream.Query<Dictionary<string, object>>(useHeaderRow: true).ToList();
            
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var rowNumber = i + 2; // Excel 行号（从2开始，1是表头）
                
                try
                {
                    var entity = MapRowToEntity<T>(row, columnMapping);
                    
                    // 数据验证
                    var validationResults = new List<ValidationResult>();
                    var validationContext = new ValidationContext(entity);
                    
                    if (Validator.TryValidateObject(entity, validationContext, validationResults, true))
                    {
                        result.SuccessData.Add(entity);
                        result.SuccessCount++;
                    }
                    else
                    {
                        foreach (var validationResult in validationResults)
                        {
                            result.Errors.Add(new ImportError(
                                rowNumber,
                                validationResult.MemberNames.FirstOrDefault() ?? "Unknown",
                                validationResult.ErrorMessage ?? "验证失败"
                            ));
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
            
            return result;
        }
        
        public async Task<ExportResult> GenerateTemplateAsync<T>(
            Dictionary<string, string> columnMapping)
        {
            // 生成空模板（只有表头）
            var templateData = new List<Dictionary<string, object>>
            {
                columnMapping.ToDictionary(x => x.Value, x => (object)string.Empty)
            };
            
            var stream = new MemoryStream();
            await stream.SaveAsAsync(templateData);
            stream.Position = 0;
            
            return new ExportResult(stream, "导入模板");
        }
        
        private T MapRowToEntity<T>(Dictionary<string, object> row, Dictionary<string, string> columnMapping) where T : new()
        {
            var entity = new T();
            var reverseMapping = columnMapping.ToDictionary(x => x.Value, x => x.Key);
            
            foreach (var (excelColumn, cellValue) in row)
            {
                if (reverseMapping.TryGetValue(excelColumn, out var propName))
                {
                    var prop = typeof(T).GetProperty(propName);
                    if (prop != null && prop.CanWrite)
                    {
                        try
                        {
                            var convertedValue = Convert.ChangeType(cellValue, prop.PropertyType);
                            prop.SetValue(entity, convertedValue);
                        }
                        catch
                        {
                            // 类型转换失败，跳过
                        }
                    }
                }
            }
            
            return entity;
        }
    }
}
```

### 5.6 配置类

#### QuestionExportConfig.cs

```csharp
namespace Services.Testing.Config
{
    /// <summary>
    /// 题目导出配置
    /// </summary>
    public static class QuestionExportConfig
    {
        public static Dictionary<string, string> Columns => new()
        {
            { nameof(QuestionDto.Id), "题目ID" },
            { nameof(QuestionDto.Type), "题型" },
            { nameof(QuestionDto.Content), "题目内容" },
            { nameof(QuestionDto.OptionA), "选项A" },
            { nameof(QuestionDto.OptionB), "选项B" },
            { nameof(QuestionDto.OptionC), "选项C" },
            { nameof(QuestionDto.OptionD), "选项D" },
            { nameof(QuestionDto.Answer), "答案" },
            { nameof(QuestionDto.Analysis), "解析" },
            { nameof(QuestionDto.Difficulty), "难度" },
            { nameof(QuestionDto.Score), "分值" },
            { nameof(QuestionDto.Tags), "标签" },
            { nameof(QuestionDto.CreatedAt), "创建时间" }
        };
    }
}
```

### 5.7 依赖注入配置

#### Program.cs

```csharp
// 注册 Excel 服务
builder.Services.AddScoped<IExcelExporter, ExcelExportService>();
builder.Services.AddScoped<IExcelImporter, ExcelImportService>();
```

---

## 6. 使用示例

### 6.1 导出功能

#### QuestionController.cs

```csharp
[HttpGet("export")]
public async Task<IActionResult> Export([FromQuery] QuestionParameter param)
{
    try
    {
        // 1. 获取数据
        var questions = await _questionService.GetAllForExportAsync(param);
        
        if (!questions.Any())
        {
            return BadRequest(new { message = "没有符合条件的数据" });
        }
        
        // 2. 调用导出服务
        var result = await _excelExporter.ExportAsync(
            questions,
            QuestionExportConfig.Columns,
            $"题目列表_{DateTime.Now:yyyyMMddHHmmss}"
        );
        
        // 3. 返回文件
        return File(result.Stream, result.ContentType, result.FileName);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "导出题目失败");
        return StatusCode(500, new { message = "导出失败" });
    }
}
```

### 6.2 导入功能

#### QuestionController.cs

```csharp
[HttpPost("import")]
public async Task<IActionResult> Import(IFormFile file)
{
    try
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "请选择文件" });
        }
        
        // 1. 调用导入服务
        var result = await _excelImporter.ImportAsync<QuestionDto>(
            file.OpenReadStream(),
            QuestionImportConfig.Columns
        );
        
        // 2. 保存成功的数据
        if (result.SuccessData.Any())
        {
            await _questionService.BatchCreateAsync(result.SuccessData);
        }
        
        // 3. 返回结果
        return Ok(new
        {
            successCount = result.SuccessCount,
            failureCount = result.FailureCount,
            errors = result.Errors.Take(100) // 最多返回100条errors
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "导入题目失败");
        return StatusCode(500, new { message = "导入失败" });
    }
}
```

### 6.3 模板下载

#### QuestionController.cs

```csharp
[HttpGet("template")]
public async Task<IActionResult> DownloadTemplate()
{
    var result = await _excelImporter.GenerateTemplateAsync<QuestionDto>(
        QuestionImportConfig.Columns
    );
    
    return File(result.Stream, result.ContentType, result.FileName);
}
```

### 6.4 其他模块复用

```csharp
// 用户导出
[HttpGet("export")]
public async Task<IActionResult> ExportUsers()
{
    var users = await _userService.GetAllAsync();
    var result = await _excelExporter.ExportAsync(
        users,
        UserExportConfig.Columns,
        "用户列表"
    );
    return File(result.Stream, result.ContentType, result.FileName);
}

// 考试记录导出
[HttpGet("export")]
public async Task<IActionResult> ExportExamRecords()
{
    var records = await _examService.GetAllRecordsAsync();
    var result = await _excelExporter.ExportAsync(
        records,
        ExamRecordExportConfig.Columns,
        "考试记录"
    );
    return File(result.Stream, result.ContentType, result.FileName);
}
```

---

## 7. 注意事项

### 7.1 设计规范

**必须遵守**：

- ✅ Excel 功能属于基础设施组件
- ✅ 统一封装导入导出入口
- ✅ 不允许 Controller 直接操作底层库
- ✅ 同步优先，异步预留
- ✅ 所有导入必须有errors反馈

### 7.2 性能考虑

| 数据量 | 处理方式 | 预估时间 |
|--------|---------|---------|
| < 10,000 | 同步导出 | < 2秒 |
| 10,000 - 50,000 | 同步导出 + loading | < 10秒 |
| > 50,000 | 异步导出 + 后台任务 | 按需 |

### 7.3 安全考虑

```csharp
// 1. 限制导出数量
if (data.Count > 50000)
{
    throw new InvalidOperationException("导出数据量过大，请添加筛选条件");
}

// 2. 权限验证
[Authorize(Roles = "Teacher,Admin")]
public async Task<IActionResult> Export() { }

// 3. 文件大小限制
[RequestSizeLimit(10 * 1024 * 1024)] // 10MB
public async Task<IActionResult> Import(IFormFile file) { }
```

### 7.4 errors处理

```csharp
// 导入errors友好提示
if (result.HasErrors)
{
    return Ok(new
    {
        successCount = result.SuccessCount,
        failureCount = result.FailureCount,
        message = $"导入完成，成功 {result.SuccessCount} 条，失败 {result.FailureCount} 条",
        errors = result.Errors.Take(100) // 限制返回数量
    });
}
```

---

## 8. 总结

### 8.1 核心要点

| 方面 | 推荐做法 |
|------|---------|
| **库选择** | MiniExcel（免费、简洁、性能好） |
| **架构** | 基础设施组件，统一封装 |
| **接口** | 抽象接口，便于替换 |
| **errors处理** | 收集所有errors，不要一行报错就停 |
| **模板** | 提供模板下载，避免用户导入errors |
| **权限** | 预留权限检查，限制导出数量 |
| **异步** | 结构支持，策略不用 |

### 8.2 实施清单

- [x] 安装 MiniExcel
- [x] 定义抽象接口
- [x] 实现导出服务
- [x] 实现导入服务
- [x] 创建配置类
- [x] 注册依赖注入
- [x] Controller 调用
- [x] 前端集成测试

### 8.3 未来扩展

**短期（1-2周）**：

- [ ] 完善errors文件生成
- [ ] 添加导入进度提示

**中期（1-2月）**：

- [ ] 支持自定义列选择
- [ ] 添加导出日志

**长期（按需）**：

- [ ] 异步导出（数据量增长后）
- [ ] 多格式支持（CSV、PDF）
- [ ] 导出任务队列

---

**文档维护**：每次优化或遇到问题时，及时更新本文档。
