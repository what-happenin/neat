---
title: OCR 多题解析修复方案
---

# OCR 多题解析修复方案

## 1. 问题背景
在处理 OCR 识别结果（如图片包含多个题目）时，由于 OCR 解析器（`AliyunOcrParser`）使用 `RecognizeAllText` 接口，会将整页内容作为一个长文本段落（Single Segment）返回。
然而，大模型（LLM）能够正确地从这个长文本中识别并拆分出多个独立的题目（例如 20 个）。

**当前问题**：
现有逻辑（`LlmRefineProcessor` 和 `SmartRefineService`）主要针对 Excel 行对行处理设计，强制执行 **1 输入对应 1 输出** 的约束。
导致：
- LLM 返回 20 个题目。
- 系统强制取 `Math.Min(1, 20) = 1`。
- 最终数据库只保存了第 1 个题目，丢失了剩余 19 个。

## 2. 修复目标
- **解除 1 对 1 限制**：当输入源为单一大文本（如 OCR 结果）时，允许 LLM 返回多个结构化结果。
- **动态扩展 JobItem**：在 `SmartRefineService` 中检测结果数量膨胀，自动为多出的结果创建新的 `JobItem` 记录，确保所有题目都能入库。

## 3. 修改方案

### 3.1 LlmRefineProcessor.cs (Processor 层)
1.  **Prompt 调整**：
    -   在 `BuildBatchPrompt` 中，检测若 `rawDataList.Count == 1`，则修改提示词，允许模型返回“大于或等于 1”条结果，去除“长度必须一致”的强约束。
2.  **对齐逻辑调整**：
    -   在 `ProcessBatchAsync` 中，若检测到 `rawDataList.Count == 1` 且 `processedList.Count > 1`，则跳过 `Math.Min` 截断，返回所有处理结果。

### 3.2 SmartRefineService.cs (Service 层)
1.  **结果回写调整**：
    -   在 `ProcessDataInBatchesAsync` 中，遍历 `batchResults`。
    -   对于索引 `j < itemIds.Count` 的结果，更新原有 `JobItem`。
    -   对于索引 `j >= itemIds.Count` 的结果（新增的题目）：
        -   调用 `_jobService.CreateJobItemsAsync` 创建新条目（内容可标记为 "Derived from Split" 或留空）。
        -   立即更新新条目的状态和结果。

## 4. 预期效果
- 上传一张包含 20 道题的图片。
- 系统生成 1 个初始 JobItem。
- 处理完成后，系统中会有 20 个 JobItem（1 个原有的 + 19 个新增的），且均包含正确的题目数据。
