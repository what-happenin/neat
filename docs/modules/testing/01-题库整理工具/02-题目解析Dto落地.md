---
title: P1 题目解析响应 DTO 落地 - requirements理解与优化方案:BEGIN
---

# P1 题目解析响应 DTO 落地 - requirements理解与优化方案:BEGIN

目标解读：

- 现状：AI 返回字符串 JSON；ProcessQoJob 全流程都把“字符串 JSON”在各环节传递；QualityChecker 以字符串入参做质检。
- 问题：字符串直传可读性差、缺少强类型约束；字段差异/格式不一时容错与演进困难；下游（导出/入库）重复解析、逻辑分散。
- 期望：定义“强类型 DTO + 规范化与校验管道”，用对象承载解析结果；集中质检入口；最终再映射到现有 QuestionReqDto/Question 实体，降低对前端/现有接口的影响。

约束与兼容：

- 数据库已有实体 Question、现有 API DTO 为 QuestionReqDto/QuestionDto，不希望大规模重构前端与接口。
- AI 输出字段与库字段不完全一致（如 options、knowledgePoints、score 等）；需要一层映射。


【推荐总体方案（分层与职责）】

- 新增“AI 解析层”强类型 DTO（仅用于内部任务管道，不暴露给前端）
  - 命名避免冲突：QoRecognizedQuestionDto（或 QoAiQuestionDto）
  - 结构（示意，最终以代码定义为准）：
    - type: string（原始题型，支持“单选/多选/判断/填空/简答/同义词”）
    - stem: string（题干）
    - options: List<string> 或 Dictionary<string,string>（兼容 options 数组 与 optionA-D）
    - answer: string（A/B/C…；多选为 A,B；判断为 对/错 或 true/false）
    - analysis: string?
    - difficulty: string?（原始字符串，如 “中等/简单/困难”）
    - knowledgePoints: List<string>?（按“,”或“、”拆分）
    - score: decimal?
    - meta: { rawText: string, rawJson: string, fileAssetId?: long, segmentIndex?: int, schemaVersion: "qo.v1" }
- 标准化（Normalization）与质检（Validation）“集中入口”
  - Parser：从 AI 返回的 content 字符串中 ExtractJson → 反序列化为 QoRecognizedQuestionDto。尽可能兼容：
    - options 数组 vs optionA/optionB…；题型别名映射（single/multi/truefalse → 单选/多选/判断 等）
    - 判断答案对齐（对/错 ↔ true/false ↔ √/×）
  - Normalizer：将字段转换到“规范形态”
    - 统一 options 为 Dictionary<string,string>（A-F）
    - 统一 answer 格式（多选排序规范 A,B,C；大小写统一；去空格/全角半角）
    - 难度映射到枚举或统一字典（如 简单/中等/困难）
    - knowledgePoints 统一为 List<string>
  - QualityChecker（重载）：Check(QoRecognizedQuestionDto normalized) / IsMinimallyValid(QoRecognizedQuestionDto)
    - 由对象判定，替代在 JSON 上重复解析；现有 Check(string) 不要“兼容入口”，


- 这个暂时不需要把。。 因为 前端 目前就是 任务详情里面 需要修正题目的时候用到 也是使用 QoRecognizedQuestionDto 这里面的字段来处理的。 映射到现有 QuestionReqDto（保持前端/接口稳定）
  - 映射层：QoRecognizedQuestionMapper
    - Type: string → QuestionType（枚举），规则集中维护
    - Content: stem
    - Options: 将 Dictionary<string,string> 序列化为 JSON 字符串（与现有 Question.Options 字段兼容）
    - Answer → QuestionReqDto.Answer（A,B 形式）
    - Explanation ← analysis
    - Difficulty: 映射到 QuestionDifficulty?（若找不到精准映射，可先置空或做字典转换）
    - Score: 传入 QuestionReqDto.Score
    - knowledgePoints：当前 Question 无对应字段，可考虑映射到 Tags（以逗号拼接）或暂存到扩展 Meta，不作为入库阻断
    - 其他：IsActive/IsVisible/SortOrder 使用默认值
- 任务处理流程最小改动（兼容现有 ResultJson/IssuesJson 存储）
  - ProcessQoJob 中：
    1) AI 返回 content → ExtractJson → 反序列化 QoRecognizedQuestionDto → Normalize
    2) issues = QualityChecker.Check(dto)；isValid = IsMinimallyValid(dto)
    3) ResultJson 持久化“规范化后的对象 JSON”（而不是 AI 原样字符串）+ 可附带 meta
    4) IssuesJson 存储质检问题列表
    5) 后续导出/入库：直接读取 ResultJson → 反序列化为 QoRecognizedQuestionDto → 映射到 QuestionReqDto → 入库
- 字段演进与版本控制
  - 在 dto.meta.schemaVersion 标注 "qo.v1"；未来扩展字段（如 tips、images、step-by-step）不破坏旧逻辑
  - Normalizer 做向后兼容处理（缺字段/别名/大小写/全半角）

【为何不直接用现有 QuestionReqDto 承接 AI 输出】

- QuestionReqDto 绑定的是“系统数据结构”，字段含义与约束较强（如 Type 枚举、Options 为 JSON 字符串、Score 类型等）
- AI 的原始输出会包含非库字段（knowledgePoints/source）与更“松散”的格式，需要“规范化/校验/兜底”步骤，不宜直接写入 QuestionReqDto
- 因此，建议“AI DTO（识别结果）→ 规范化与校验 → 映射到系统 DTO（QuestionReqDto）”，更安全、更可维护

【命名与目录建议】

- Model/ViewModels/Testing/QoRecognizedQuestionDto.cs（新）
  - 包含：QoRecognizedQuestionDto、RecognizedQuestionType?（可选）、DifficultyRaw（原始难度枚举/字典）等
- Services/Testing/Qo/RecognizedQuestionNormalizer.cs（新）
  - Normalize/MapType/BuildOptions/NormalizeAnswer/ParseKnowledgePoints…
- Services/Testing/Qo/RecognizedQuestionMapper.cs（这个可以不用 映射 建议Model/Profiles/Testing/TestingProfile.cs 里面）
  - ToQuestionReqDto(QoRecognizedQuestionDto, mapOptions)
- Services/Testing/Qo/QualityChecker.cs
  - 保留现有入口 Check(string)，内部：反序列化→调用 Check(QoRecognizedQuestionDto)
  - 新增重载 Check(QoRecognizedQuestionDto)、IsMinimallyValid(QoRecognizedQuestionDto)

【与现有导入/导出/前端的关系】

- 对外 API 与前端保留现状（使用 QuestionReqDto/QuestionDto），不引入新结构
- 后台任务与导出/导入内部流程使用 QoRecognizedQuestionDto，最终映射到现有 DTO/实体，减少前端改动
- Excel 导出：可以导出“规范化后的字段”，便于人工校对（保持对齐现有模板）

【落地优先级（建议迭代）】

- V1（当前任务即可完成）
  1) 定义 QoRecognizedQuestionDto + Normalizer + Mapper（最小集合）
  2) QualityChecker 重载到对象版，字符串入口内部转换
  3) ProcessQoJob 产物改为“规范化对象 JSON + IssuesJson”

【小结】

- 使用“AI 识别 DTO（内部）→ 规范化/质检（对象）→ 映射系统 DTO（QuestionReqDto/实体）”的三段式方案，避免字符串直传、提升可维护性与可靠性。
- 对现有前端与接口零侵入；入库时再映射到现有 Question 结构，平衡演进与稳定。
- 命名避开 QuestionDto 重名（使用 QoRecognizedQuestionDto），集中逻辑于 Qo 子命名空间，后续扩展方便。

- 选项表单当前始终显示且 required，但“判断/填空/简答”并不需要选项：
  - 建议：仅当 type ∈ { '单选','多选' } 时显示“选项”表单项及答案的单/多选控件；其余题型隐藏选项表单。
- 判断题的答案：
  - 目前只对“单选/多选”提供了答案控件；判断题没有专用 UI。建议新增：
    - v-else-if="state.type==='判断'"：el-radio-group，取值建议'对'/'错'（或 'A'/'B'），与后端 Normalize 保持一致。
- 填空/简答：
  - 可将答案作为 textarea 显示与编辑（当 type==='填空' || type==='简答'）；避免用户去改字母。
- 验证一致性：
  - 前端 rules 已校验“单选/多选”的答案合法性与选项重复/为空；建议保持与后端 QualityChecker 规则一致（minOptions=2、答案在选项内、去重）。
