---
title: 智能精炼服务后端重构方案
---

# 智能精炼服务后端重构方案

## 1. 重构背景与目标

当前后端代码在快速迭代中积累了一定的复杂性，主要体现在 `SmartRefineService` 职责过重、处理器逻辑耦合、以及 DTO 定义混乱等方面。为了满足团队“代码洁癖”及高可维护性的要求，本方案旨在通过合理的**分层解耦**和**职责单一化**，提升代码的可读性、可测试性和扩展性。

**核心目标：**
*   **单一职责 (SRP)**：每个类/方法只做一件事。
*   **可读性 (Readability)**：代码即文档，通过清晰的命名和结构减少对注释的依赖。
*   **扩展性 (Extensibility)**：新增处理器、解析策略或导出格式时，无需修改核心流程。
*   **消除魔法值**：将硬编码的逻辑配置化或常量化。

---

## 2. 现有问题分析

| 模块 | 问题描述 | 违反原则 |
| :--- | :--- | :--- |
| **SmartRefineService** | 包含文件加载、OCR 降级策略、批量处理循环、心跳日志、进度计算、结果回写等所有逻辑。`LoadSourceDataAsync` 方法过长且包含具体的业务规则（如 PDF 转 OCR）。 | 单一职责原则 (SRP) |
| **LlmRefineProcessor** | 混合了 Prompt 构建、LLM 调用、JSON 解析、异常处理。Prompt 拼接逻辑硬编码在类中。 | 关注点分离 (SoC) |
| **SmartRefineDto.cs** | 一个文件包含 `TemplateAnalysisResult`, `SmartRefineJobMeta`, `RefineConfig` 等多个不相关的类。 | 接口隔离原则 (ISP) |
| **LoadSourceDataAsync** | PDF 文本过短自动转 OCR 的逻辑硬编码在 Service 中，难以复用和测试。 | 开闭原则 (OCP) |

---

## 3. 详细重构方案

### 3.1 目录结构调整

建议采用以下目录结构进行物理分离（已根据实际实施情况更新）：

```text
Services/DataOrg/SmartRefine/
├── Abstractions/            <-- 接口定义
│   ├── IPromptBuilder.cs
│   └── IRefineResultParser.cs
├── Analyzers/               <-- 专用分析器
│   └── TemplateAnalyzer.cs
├── Constants/               <-- 常量定义
│   └── RefineConstants.cs
├── Loaders/                 <-- 数据加载
│   └── SourceDataLoader.cs
├── Orchestrators/           <-- 任务编排
│   └── RefineJobOrchestrator.cs
├── Processors/              <-- 处理器实现
│   ├── Llm/
│   │   ├── LlmRefineProcessor.cs
│   │   ├── DefaultPromptBuilder.cs
│   │   └── JsonResponseParser.cs
│   ├── RuleRefineProcessor.cs
│   └── IRefineProcessor.cs
├── ISmartRefineService.cs
└── SmartRefineService.cs
```
*(注：DTOs 位于 `server/Model/Dtos/DataOrg/SmartRefine/` 目录下)*

### 3.2 核心模块重构

#### A. DTO 拆分 (SmartRefineDto.cs)
**状态**：已完成。
**说明**：`SmartRefineDto.cs` 已拆分为 `RefineConfig.cs`, `RefineResult.cs`, `SmartRefineJobMeta.cs` 等独立文件，位于 Model 项目中。

#### B. 服务层解耦 (SmartRefineService)
**状态**：已完成。
**操作**：
1.  **提取 `SourceDataLoader`**：文件加载和 OCR 策略已移至 `Loaders/SourceDataLoader.cs`。
2.  **提取 `RefineJobOrchestrator`**：任务编排逻辑已移至 `Orchestrators/RefineJobOrchestrator.cs`。
3.  **提取 `TemplateAnalyzer`**：模板分析逻辑已移至 `Analyzers/TemplateAnalyzer.cs`。

#### C. 处理器重构 (LlmRefineProcessor)
**状态**：已完成。
**操作**：
1.  **提取 `IPromptBuilder`**：实现为 `DefaultPromptBuilder`。
2.  **提取 `IRefineResultParser`**：实现为 `JsonResponseParser`。
3.  **LlmRefineProcessor**：已重构为组合模式，依赖上述接口。

#### D. 规则处理器 (RuleRefineProcessor)
**操作**：工具类化。
*   `CleanString`, `ToHalfWidth` 等静态方法移动到 `Common.Helpers.StringHelper` 或 `DataCleaningUtils` 中，以便其他模块复用。

### 3.3 代码规范与细节建议

1.  **使用 Region 的最佳实践**：
    *   不要为了 Region 而 Region。Region 应该用于折叠大块的逻辑（如 Interface 实现、私有辅助方法），而不是把几个属性包起来。
    *   如果是新文件，属性少于 20 行，不需要 Region。

2.  **注释规范**：
    *   **Public 接口/类**：必须有 `<summary>` XML 注释。
    *   **复杂逻辑**（如 OCR 自动拆分）：必须有行内注释解释 *为什么* 这么做，而不仅仅是 *做了什么*。

3.  **常量管理**：
    *   将 `"LLM"`, `"Rule"`, `"temp/ocr/"`, `"job.log"` 等字符串提取到 `RefineConstants` 类中。

---

## 4. 实施步骤 (Action Plan) & 进度

**Phase 1: 物理拆分 (已完成)**
1.  [x] DTO 拆分 (在 Model 项目中完成)。
2.  [x] 提取常量到 `RefineConstants`。
3.  [x] 移动处理器到 `Processors` 目录。

**Phase 2: 逻辑抽取 (已完成)**
1.  [x] 创建 `SourceDataLoader`，将文件加载和解析逻辑从 Service 移入。
2.  [x] 创建 `DefaultPromptBuilder` 和 `JsonResponseParser`，重构 `LlmRefineProcessor`。
3.  [x] 提取 `TemplateAnalyzer` 用于模板分析。

**Phase 3: 编排层重构 (已完成)**
1.  [x] 创建 `RefineJobOrchestrator`，接管批量处理、心跳、进度更新逻辑。
2.  [x] `SmartRefineService` 瘦身，仅保留入口和调度逻辑。
3.  [ ] 完善单元测试 (待进行)。

---

## 5. 示例代码片段 (重构后的 LlmRefineProcessor)

```csharp
public class LlmRefineProcessor : IRefineProcessor
{
    private readonly IChatClient _chatClient;
    private readonly IPromptBuilder _promptBuilder;
    private readonly IRefineResultParser _resultParser;
    private readonly ILogger<LlmRefineProcessor> _logger;

    public LlmRefineProcessor(
        IChatClient chatClient,
        IPromptBuilder promptBuilder,
        IRefineResultParser resultParser,
        ILogger<LlmRefineProcessor> logger)
    {
        _chatClient = chatClient;
        _promptBuilder = promptBuilder;
        _resultParser = resultParser;
        _logger = logger;
    }

    public async Task<List<RefineResult>> ProcessBatchAsync(List<object> rawDataList, RefineConfig config)
    {
        // 1. 构建 Prompt (职责分离)
        var prompt = _promptBuilder.BuildBatch(rawDataList, config);

        // 2. 调用 LLM
        var request = new ChatRequest { /* ... */ };
        var response = await _chatClient.ChatAsync(request);

        // 3. 解析结果 (职责分离)
        var content = response.Choices?.FirstOrDefault()?.Message?.Content;
        var processedList = _resultParser.ParseBatch(content, rawDataList.Count);

        // 4. 结果映射
        return MapResults(rawDataList, processedList);
    }

    // ... MapResults 逻辑 ...
}
```
