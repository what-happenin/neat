---
title: 智能精炼 (Smart Refine) 综合requirements分析与技术方案 (V2.0)
---

# 智能精炼 (Smart Refine) 综合requirements分析与技术方案 (V2.0)

## 1. 产品定义与核心价值

### 1.1 产品定义
**智能精炼 (Smart Refine)** 是一个**非结构化资料到结构化数据的转换引擎**。
它不局限于简单的文件导入，而是致力于解决“从杂乱的人类文档到标准的系统数据”这一核心痛点。

### 1.2 核心价值
对于小团队而言，我们不追求大而全的文档管理，而是聚焦于**“数据提取”**：
*   **输入宽容**：不仅支持 Excel，更要支持 Word、PDF、图片等常见业务文档。
*   **过程透明**：提供“解析 -> 清洗 -> 确认”的可视化工作台，让人工介入纠错。
*   **结果标准**：无论输入是什么，最终输出的一定是符合业务系统要求的结构化数据（JSON/Excel）。

---

## 2. 业务流程设计

核心遵循 **“Any File -> Text -> AI -> Structure”** 的处理管道。

```mermaid
graph LR
    A[用户上传] --> B{文件类型路由};
    B -->|Excel/Word| C[结构化/半结构化提取];
    B -->|PDF/图片| D[OCR/文本提取];
    C & D --> E[纯文本/原始片段];
    E --> F[AI 智能清洗与结构化];
    F --> G[整理工作台 (人工校验)];
    G --> H[标准数据入库];
```

1.  **上传 (Upload)**: 支持拖拽多文件，无需预先转换格式。
2.  **提取 (Extract)**: **(新增核心)** 根据文件类型自动选择最优策略提取文字。
3.  **精炼 (Refine)**: 调用 LLM (Bailian/OpenAI) 根据目标模板进行数据清洗和映射。
4.  **校验 (Verify)**: 前端网格界面高亮差异，用户确认。
5.  **入库 (Import)**: 写入业务数据库。

---

## 3. 详细功能requirements

### 3.1 多格式支持 (Multi-format Support)
这是 V2.0 的重点。我们要建立一个统一的**文本提取层**，对上层业务屏蔽文件格式差异。

| 文件类型 | 场景描述 | 处理策略 | 技术难度 |
| :--- | :--- | :--- | :--- |
| **Excel** (.xlsx/.xls) | 传统的结构化数据，表头可能不规范 | **直接读取** (MiniExcel) | ⭐ |
| **Word** (.docx) | 试卷、合同、简历等半结构化文档 | **XML 解析** (OpenXML SDK) | ⭐⭐ |
| **PDF (文本型)** | 电子导出的 PDF，可选中文字 | **文本抽取** (PdfPig/iText) | ⭐⭐ |
| **PDF (扫描/混合)** | 纸质扫描件，本质是图片 | **OCR 识别** (云服务/本地库) | ⭐⭐⭐ |
| **Image** (.jpg/.png) | 拍照截图 | **OCR 识别** (云服务/本地库) | ⭐⭐⭐ |

**关键策略：**
*   **PDF 分级处理**：优先尝试提取文本，提取率低（如 < 100 字）或为空时，自动降级走 OCR 流程。
*   **格式无关性**：AI 模块只接收“文本”或“Markdown 表格”，不关心原始文件是 Word 还是 PDF。

### 3.2 智能解析与清洗
*   **AI 驱动**：利用 LLM 的理解能力，而非死板的正则规则。
*   **Prompt 工程**：系统需内置针对“试题”、“名单”、“发票”等不同场景的 Prompt 模板。
*   **容错处理**：对于 OCR 识别errors的字符（如 `1` 识别为 `l`），利用 AI 上下文自动纠正。

### 3.3 整理工作台 (Workspace)
*   **双屏对照**：
    *   左侧：原始文件预览（PDF/图片需支持高亮区域，Word 支持纯文本预览）。
    *   右侧：结构化数据网格（可编辑）。
*   **异常标记**：红色高亮必填缺失、格式errors的数据。

---

## 4. 技术架构与实现方案 (适合小团队)

### 4.1 后端架构 (.NET Core)

为了保持代码整洁且易于维护，我们引入 `Infrastructure.Parsing` 层。

#### 4.1.1 核心接口设计
建议在 `Common.Infrastructure.Parsing` 下定义统一接口：

```csharp
// 统一的文本提取接口
public interface ITextExtractor
{
    // 判断该提取器是否支持此文件
    bool CanHandle(string fileExtension, string mimeType);
    
    // 核心方法：提取纯文本或 Markdown
    Task<string> ExtractTextAsync(Stream fileStream);
}
```

#### 4.1.2 提取器实现策略
*   **OfficeExtractor**: 使用  `DocumentFormat.OpenXml` 处理 Word/Excel。
    *   *优势*：无需安装 Office，运行速度快，免费。
*   **PdfTextExtractor**: 使用 `PdfPig` (推荐，MIT协议) 或 `iText7` (需注意AGPL协议)。
    *   *策略*：先尝试读取 Text，若失败则抛出异常或返回特定标识供上层切换 OCR。
*   **OcrExtractor**: 
    *   *推荐方案 (生产级)*：**阿里云 OCR /**。
        *   理由：识别率远超开源方案，支持复杂表格，维护成本低。小团队首选。
    *   *备选方案 (本地/免费)*：`Tesseract` (.NET Wrapper)。
        *   理由：作为兜底，或者在离线环境下使用，但需自行处理复杂的版面分析。

#### 4.1.3 服务层编排 (`SmartRefineService`)
在 `Services/DataOrg/SmartRefine` 中编排流程：

```csharp
public async Task ExecuteRefineJobAsync(long jobId)
{
    // 1. 获取文件流
    // 2. 路由：选择合适的 Extractor
    //    Excel -> ExcelParser
    //    Word -> WordParser
    //    PDF -> PdfParser (失败则 -> OcrParser)
    //    Image -> OcrParser
    
    // 3. 获取文本结果 (rawText)
    
    // 4. 构建 AI Prompt (传入 rawText + 目标 Template 结构)
    
    // 5. 调用 LLM (Bailian/OpenAI)
    
    // 6. 保存结果到数据库
}
```

### 4.2 前端架构 (Vue 3)

*   **复用现有组件**: 继续使用 `useSmartImport.js` 中的状态管理。
*   **增强上传组件**: 
    *   在 `c:\Users\hongj\source\my-projects\edua\web\pages\data-org\import\index.vue` 中，扩展文件类型限制，允许 `.pdf, .doc, .docx, .jpg, .png`。
*   **预览组件**:
    *   集成 `vue-pdf-embed` 或类似库用于 PDF 预览。
    *   图片直接使用 `el-image`。
    *   Word 文档建议后端转 HTML 或前端只展示提取后的纯文本。

---

## 5. 实施路线图 (Roadmap)

### 第一阶段：架构升级与 Word 支持 (当前重点)
1.  **基础设施**: 定义 `ITextExtractor` 接口，实现 `WordExtractor` (OpenXML)。
2.  **后端集成**: 改造 `SmartRefineService`，使其不再假设输入只有 Excel。
3.  **前端适配**: 放开文件上传限制，支持 `.docx` 上传。

### 第二阶段：PDF 与 OCR 集成
1.  **PDF 解析**: 引入 `PdfPig`，实现 `PdfTextExtractor`。
2.  **OCR 接入**: 申请阿里云 OCR 账号，封装 `AliyunOcrAdapter`。
3.  **混合策略**: 实现“先文本后 OCR”的自动降级逻辑。

### 第三阶段：体验优化
1.  **流式反馈**: 利用 SignalR/SSE 实时告知用户当前是在“解析PDF”还是“OCR识别中”（OCR通常较慢）。
2.  **预览对照**: 实现左图右表的对照编辑功能。

---

## 6. 附录：技术选型推荐表

| 组件 | 推荐库/服务 | 理由 |
| :--- | :--- | :--- |
| Word 解析 | **NPOI** / Open XML SDK | 纯 .NET 实现，稳定高效 |
| PDF 文本 | **PdfPig** | 开源友好 (Apache 2.0)，功能够用 |
| OCR 识别 | **阿里云/腾讯云 OCR** | 识别率高，尤其是中文表格，开发成本低 |
| AI 模型 | **通义千问 (Bailian)** | 中文理解强，Token 价格极低，适合批量处理 |
