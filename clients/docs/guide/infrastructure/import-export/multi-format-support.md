---
title: 多格式导出支持
order: 4
lastUpdated: true
---

> [!TIP]
> 多格式扩展策略已沉淀至方舟知识库：[.NET 导入导出实践](../../../../../ark/knowledge/backend/data-access/import-export/DotNet导入导出实践.md) 的第 5 章节。
> 本文档保留 Neat 项目的未来扩展规划。

# 多格式导出支持

## 概述

本文档描述如何扩展现有的 Excel 导出功能，支持多种文件格式（CSV、PDF、Word、JSON/XML）的导出。

### 核心设计思路

- **接口抽象**：使用 `IDataExporter` 统一所有格式
- **工厂模式**：根据格式字符串选择对应导出器
- **职责分离**：导出器负责生成，压缩服务负责打包
- **向后兼容**：保留旧接口，逐步迁移
- **易于扩展**：新增格式只需实现接口并注册服务

---

## 实现步骤

### 步骤 1：定义统一接口

#### 1.1 数据导出器接口

**文件**：`Common/Infrastructure/IO/Abstractions/IDataExporter.cs`

```csharp
public interface IDataExporter
{
    Task<byte[]> ExportAsync<T>(IEnumerable<T> data, ExportOptions options);
    string FileExtension { get; }
    string MimeType { get; }
}
```

#### 1.2 导出选项类

**文件**：`Common/Infrastructure/IO/Models/ExportOptions.cs`

```csharp
public class ExportOptions
{
    public string FileName { get; set; }
    public Dictionary<string, string> ColumnMapping { get; set; }
    public object FormatSpecificOptions { get; set; }
}
```

---

### 步骤 2：实现各格式导出器

#### 2.1 Excel 导出器（已有）

**文件**：`Common/Infrastructure/IO/Services/ExcelExportService.cs`

**调整**：实现 `IDataExporter` 接口，保持现有功能不变

#### 2.2 CSV 导出器

**文件**：`Common/Infrastructure/IO/Services/CsvExportService.cs`

**实现要点**：

- 实现 `IDataExporter` 接口
- 使用 `CsvHelper` 库
- 支持自定义分隔符和编码

#### 2.3 PDF 导出器

**文件**：`Common/Infrastructure/IO/Services/PdfExportService.cs`

**实现要点**：

- 实现 `IDataExporter` 接口
- 使用 `QuestPDF` 库
- 定义表格布局模板
- 处理中文字体和分页

#### 2.4 Word 导出器

**文件**：`Common/Infrastructure/IO/Services/WordExportService.cs`

**实现要点**：

- 实现 `IDataExporter` 接口
- 使用 `DocX` 库
- 支持模板替换

#### 2.5 JSON/XML 导出器

**文件**：`Common/Infrastructure/IO/Services/JsonExportService.cs`

**实现要点**：

- 实现 `IDataExporter` 接口
- 使用 .NET 内置序列化器
- 配置序列化选项

---

### 步骤 3：创建导出器工厂

#### 3.1 导出器工厂

**文件**：`Common/Infrastructure/IO/Factories/DataExporterFactory.cs`

**职责**：

- 根据格式字符串返回对应导出器
- 支持格式别名（如 `xlsx` = `excel`）
- 格式验证

**核心方法**：

- `GetExporter(string format)` - 获取单个导出器
- `GetSupportedFormats()` - 返回支持的格式列表
- `IsFormatSupported(string format)` - 检查格式是否支持

---

### 步骤 4：创建压缩服务

#### 4.1 压缩服务接口

**文件**：`Common/Infrastructure/IO/Abstractions/ICompressionService.cs`

**方法**：

- `CompressAsync(files, zipFileName)` - 压缩多个文件
- `CompressStreamAsync(streams, zipFileName)` - 压缩多个流
- `AddToArchiveAsync(archive, file)` - 向已有压缩包添加文件

#### 4.2 ZIP 压缩服务

**文件**：`Common/Infrastructure/IO/Services/ZipCompressionService.cs`

**实现要点**：

- 使用 `System.IO.Compression.ZipArchive`
- 流式压缩（避免内存溢出）
- 文件名去重

---

### 步骤 5：更新服务注册

#### 5.1 Autofac 注册

**文件**：`API/Program.cs` 或 Autofac 模块

**注册内容**：

- 所有导出器（Scoped）
- 导出器工厂（Scoped）
- 压缩服务（Scoped）

**向后兼容**：

- 保留 `IExcelExporter` 的注册
- 映射到 `ExcelExportService`

---

### 步骤 6：更新 Controller

#### 6.1 添加格式参数

**文件**：`API/Controllers/Testing/QuestionController.cs`

**修改内容**：

- `Export` 方法添加 `format` 参数（默认 `xlsx`）
- 使用工厂获取导出器
- errors处理（不支持的格式）

#### 6.2 新增批量导出接口

**新接口**：`ExportMultiFormat`

**功能**：

- 接收多个格式参数
- 调用多个导出器
- 使用压缩服务打包
- 返回 ZIP 文件

---

### 步骤 7：配置类扩展

#### 7.1 格式特定配置

**文件**：`Model/ViewModels/Testing/QuestionDto.cs`（配置类部分）

**新增方法**：

- `QuestionExportConfig.GetPdfLayout()` - PDF 布局配置
- `QuestionExportConfig.GetWordTemplate()` - Word 模板配置
- `QuestionExportConfig.GetCsvOptions()` - CSV 选项配置

#### 7.2 格式映射配置

**新增类**：`QuestionExportConfig.FormatMapping`

**内容**：

- 定义不同格式的列映射差异
- PDF 可能需要简化列
- CSV 可能需要展平嵌套数据

---

## NuGet 包清单

### 必需包

| 功能 | 推荐包 | 备选方案 |
| ------ | -------- | ---------- |
| CSV 导出 | `CsvHelper` | 手动实现 |
| PDF 导出 | `QuestPDF` | `iTextSharp` / `iText7` |
| Word 导出 | `DocX` | `DocumentFormat.OpenXml` |
| JSON/XML 导出 | .NET 内置 | - |
| ZIP 压缩 | `System.IO.Compression` | - |

### 可选包

| 功能 | 推荐包 |
| ------ | -------- |
| 增强压缩（RAR、7z） | `SharpCompress` |
| HTML 转 PDF | `Puppeteer-Sharp` / `WkHtmlToPdf-DotNet` |
| 图片处理 | `SkiaSharp` / `SixLabors.ImageSharp` |

---

## 迁移策略

### 阶段性迁移计划

| 阶段 | 任务 | 预估时间 |
| ------ | ------ | ---------- |
| **阶段 A：基础设施** | 创建 `IDataExporter` 接口<br>创建 `DataExporterFactory`<br>调整 `ExcelExportService`<br>更新服务注册 | 1-2 天 |
| **阶段 B：CSV 支持** | 实现 `CsvExportService`<br>更新 Controller<br>测试 | 1 天 |
| **阶段 C：PDF 支持** | 选型并安装 PDF 库<br>实现 `PdfExportService`<br>设计表格布局模板<br>测试中文字体、分页 | 2-3 天 |
| **阶段 D：Word 支持** | 实现 `WordExportService`<br>设计模板<br>测试 | 1-2 天 |
| **阶段 E：压缩服务** | 实现 `ZipCompressionService`<br>新增批量导出接口<br>测试 | 1 天 |
| **阶段 F：清理** | 移除 `IExcelExporter` 的 `[Obsolete]` 标记<br>统一使用 `IDataExporter`<br>更新文档 | 1 天 |

**总计**：6-9 天（不含异步任务队列）

---

## 关键注意事项

### 1. 性能考虑

#### 大数据量导出

- **Excel/CSV**：使用流式写入（MiniExcel 已支持）
- **PDF**：分批渲染，避免一次性加载所有数据
- **ZIP**：流式压缩，不要先生成文件再压缩

#### 建议阈值

- 超过 10,000 行 → 异步任务 + 后台队列
- 超过 50,000 行 → 分批导出 + 多个文件

---

### 2. 内存管理

#### 常见问题

- 多个导出器同时运行会占用大量内存
- ZIP 压缩多个大文件

#### 解决方案

- 使用 `Stream` 而不是 `byte[]`
- 及时 `Dispose` 资源
- 考虑使用临时文件而不是内存流

---

### 3. 格式特性差异

#### 表格类（Excel/CSV）

- 适合结构化数据
- 列对列映射

#### 文档类（PDF/Word）

- 需要排版设计
- 可能需要不同的数据组织方式
- 考虑分页、页眉页脚

#### 数据类（JSON/XML）

- 保留数据结构
- 可能包含嵌套对象

---

### 4. errors处理

| errors类型 | HTTP 状态码 | 处理方式 |
| ---------- | ------------- | ---------- |
| 格式不支持 | 400 Bad Request | 返回支持的格式列表 |
| 数据量过大 | 413 Payload Too Large | 提示使用筛选条件或异步导出 |
| 生成失败 | 500 Internal Server Error | 记录详细日志 |

---

### 5. 安全性

#### 文件名注入

- 验证文件名，移除特殊字符
- 使用白名单字符

#### 路径遍历

- ZIP 压缩时验证文件路径
- 不允许 `../` 等路径

#### 资源限制

- 限制单次导出数量
- 限制 ZIP 文件大小

---

## 前端配合调整

### 1. 格式选择器

**UI 组件**：下拉菜单或单选按钮

**示例**：

```
导出格式：
○ Excel (.xlsx) - 推荐，支持样式和公式
○ CSV (.csv) - 纯文本，适合大数据
○ PDF (.pdf) - 打印和归档
○ Word (.docx) - 可编辑文档
```

---

### 2. 批量导出

**UI 组件**：多选框 + ZIP 打包

**示例**：

```
导出格式（可多选）：
☑ Excel (.xlsx)
☑ PDF (.pdf)
☐ CSV (.csv)

[导出为 ZIP]
```

---

### 3. 进度提示

#### 大文件导出

- 显示加载动画
- 提示预计时间

#### 异步导出

- 提交任务后返回任务 ID
- 轮询任务状态
- 完成后下载

---

## 优先级建议

### 高优先级（立即实现）

- ✅ CSV 导出（简单、常用）
- ✅ 接口重构（为后续扩展铺路）

### 中优先级（按需实现）

- 🔶 PDF 导出（打印requirements）
- 🔶 ZIP 压缩（批量导出）

### 低优先级（未来扩展）

- 🔹 Word 导出（特定场景）
- 🔹 JSON/XML 导出（API 集成）

---

## 工作量预估

| 任务 | 预估时间 |
| ------ | ---------- |
| 接口重构 | 0.5 天 |
| CSV 导出 | 1 天 |
| PDF 导出 | 2-3 天（含布局设计） |
| Word 导出 | 1-2 天 |
| ZIP 压缩 | 1 天 |
| 测试优化 | 1-2 天 |
| **总计** | **6-9 天**（不含异步任务队列） |

---

## 扩展阅读

如需详细了解以下内容，可单独展开：

- PDF 布局设计方案
- CSV 大数据流式导出
- ZIP 批量打包的内存优化
- 异步导出任务队列设计
