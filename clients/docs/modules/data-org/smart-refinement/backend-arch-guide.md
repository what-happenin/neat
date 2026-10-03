---
title: 智能精炼服务 (Smart Refine) 架构设计与开发指南
---

# 智能精炼服务 (Smart Refine) 架构设计与开发指南

## 1. 架构概览

智能精炼服务 (`SmartRefineService`) 旨在提供一个灵活、可扩展的数据处理流水线，用于将非结构化数据（如 PDF、Excel、图片）转化为结构化的 JSON 数据。

本次重构采用了 **分层架构** 和 **组合模式**，将原本臃肿的 Service 拆分为多个职责单一的组件。

### 核心分层

1.  **接入层 (API)**: `SmartRefineController`
    *   负责接收 HTTP 请求。
    *   不做业务逻辑，仅进行简单校验和参数透传。
2.  **服务入口 (Service Facade)**: `SmartRefineService`
    *   作为对外统一门面，协调各子模块工作。
    *   负责文件预处理（如 OCR 降级策略）。
3.  **编排层 (Orchestrator)**: `RefineJobOrchestrator`
    *   负责长时任务的管理。
    *   处理批量循环、进度更新、心跳维持、结果回写。
4.  **核心处理层 (Processors)**: `LlmRefineProcessor`, `RuleRefineProcessor`
    *   执行具体的精炼逻辑（单条或批量）。
5.  **抽象与组件 (Abstractions & Components)**
    *   `IPromptBuilder`: 构建 AI 提示词。
    *   `IRefineResultParser`: 解析 AI 返回结果。
    *   `TemplateAnalyzer`: 模板分析与语义提取。

---

## 2. 目录结构说明

代码位于 `server/src/Services/DataOrg/SmartRefine/`，结构如下：

```text
SmartRefine/
├── Abstractions/            # [接口定义] 核心抽象接口
│   ├── IPromptBuilder.cs        # Prompt 构建接口
│   └── IRefineResultParser.cs   # 结果解析接口
├── Analyzers/               # [分析器] 独立业务分析逻辑
│   └── TemplateAnalyzer.cs      # 模板文件分析（读取 Excel 批注等）
├── Constants/               # [常量]
│   └── RefineConstants.cs       # 统一管理魔法值
├── Loaders/                 # [加载器] 数据读取与预处理
│   └── SourceDataLoader.cs      # 负责从 OSS/本地读取文件并转为对象列表
├── Orchestrators/           # [编排器] 任务调度
│   └── RefineJobOrchestrator.cs # 负责批量任务的循环、进度和状态管理
├── Processors/              # [处理器] 核心业务策略
│   ├── Llm/                     # LLM 相关实现
│   │   ├── LlmRefineProcessor.cs    # 大模型处理器（组合了 Builder 和 Parser）
│   │   ├── DefaultPromptBuilder.cs  # 默认 Prompt 构建逻辑
│   │   └── JsonResponseParser.cs    # 默认 JSON 清洗与解析逻辑
│   ├── RuleRefineProcessor.cs   # 规则处理器（清洗、去噪）
│   └── IRefineProcessor.cs      # 处理器统一接口
├── ISmartRefineService.cs   # 服务接口
└── SmartRefineService.cs    # 服务入口实现
```

---

## 3. 核心逻辑流程

### 3.1 任务创建与执行

1.  **用户上传**：前端上传文件，调用 `AnalyzeTemplate` 分析模板。
2.  **创建任务**：调用 `CreateTask`，保存 `SmartRefineJobMeta`（包含文件 ID、配置等）。
3.  **异步执行**：Hangfire 触发 `SmartRefineJob` -> `SmartRefineService.ExecuteRefineJobAsync`。
4.  **数据加载**：`SourceDataLoader` 读取源文件。若为 PDF，自动判断是否需要 OCR。
5.  **任务编排**：`RefineJobOrchestrator` 接管主循环：
    *   分批次（Batch）取出数据。
    *   调用 `IRefineProcessor.ProcessBatchAsync`。
    *   实时推送进度 (SignalR)。
    *   保存结果到数据库。

### 3.2 LLM 处理流程 (`LlmRefineProcessor`)

该处理器不再包含硬编码逻辑，而是通过组合实现：

1.  **Input**: 原始数据对象 (Object)。
2.  **Prompt**: 调用 `IPromptBuilder.Build` 生成提示词（支持模板注入）。
3.  **LLM Call**: 调用 `IChatClient` 发送请求。
4.  **Parse**: 调用 `IRefineResultParser.Parse` 将非标准 JSON 文本清洗为强类型对象。
5.  **Output**: 返回 `RefineResult`。

---

## 4. 扩展指南

### 如何添加新的 Prompt 策略？

1.  新建类实现 `IPromptBuilder` 接口。
2.  在 `DataOrgExtensions.cs` 中注册你的实现（替换默认的 `DefaultPromptBuilder` 或通过工厂模式选择）。

### 如何支持新的文件格式？

1.  修改 `SourceDataLoader.cs` 中的 `LoadAsync` 方法。
2.  引入相应的解析库（如 NPOI, PdfSharp 等）。

### 如何增加新的处理模式（如混合模式）？

1.  新建 `HybridRefineProcessor` 实现 `IRefineProcessor`。
2.  在构造函数中注入 `LlmRefineProcessor` 和 `RuleRefineProcessor`。
3.  在 `ProcessAsync` 中编写编排逻辑（例如：先用规则清洗，再用 LLM 补全）。

---

## 5. 依赖注入配置

所有服务注册均集中在 `API/Extensions/DataOrgExtensions.cs` 中。

*   **Scoped**: 大部分服务（Processor, Orchestrator, Builder）都注册为 Scoped，跟随 HTTP 请求或 Job Scope 生命周期。
*   **Transient**: `SmartRefineJob` 注册为 Transient。

---

## 6. 常见问题 (FAQ)

*   **Q: 为什么会有 `WriteRoRead` errors？**
    *   A: 这是数据库上下文工厂的枚举，需引用 `Common.Enums` 命名空间。
*   **Q: 编译报错找不到 DTO？**
    *   A: DTO 已移动到 `Model/Dtos/DataOrg/SmartRefine/`，请确保引用了 `Model.Dtos.DataOrg.SmartRefine` 命名空间。
