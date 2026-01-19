---
title: 题目整理工具 功能实现规划（适合个人开发、可迭代、贴合当前项目）
---

# 题目整理工具 功能实现规划（适合个人开发、可迭代、贴合当前项目）

版本定位

- 定价目标：9.9 元/3000次订阅（不承诺“无限使用”，以“X 次任务或 X 道题额度”为准，见下文）
- 用户刚需闭环：Word(docx) 批量题目 → AI 识别 → 质量检查 → Excel 导出（MVP 强制）/ 一键入库（MVP 可选）
- 技术基座：后端 .NET（沿用现有 API 与 Testing 模块），前端 Vue 管理端复用现有风格

— 本文仅包含“功能实现规划”，围绕可复用基建与最短价值闭环进行分解 —

一、MVP（2 周）：docx 上传 → AI 识别 → 质量检查 → Excel 导出（强制）；一键入库（可选）

1) 用户流程（MVP）

- 上传 Word(docx) 文件（≤50MB/次，单次≤3个文件）【复用系统上传接口】
- 后台创建统一“任务”（解析→AI识别→质量检查），用户在任务列表查看进度
- 支持逐题预览与批量修正
- Excel 导出（标准模板，强制交付）
- 一键入库（可选路径；若排期紧，则挪至 V1.1）

2) 支持范围（MVP）

- 题型识别：单选/多选/判断/填空（单空）/简答
- 结构字段：题号、题干、选项、答案、解析、难度、知识点（可空）、分值（可空）
- 质量检查：缺失字段、选项重复、答案不在选项内、题号重复
- 文件格式：仅 .docx（拒绝其它格式并给出指引），后续扩展 PDF/OCR

3) 解析容错策略（关键）

- DocxParser 对复杂/异常排版允许失败但不中断任务整体流程
- 对失败段落，直接以 rawText 交给 AI 进行兜底识别（保障“有产出”与连续性）

4) 复用与通用化（关键改造点）

- 上传接口：复用 UploadController.UpLoadFile + FileService + FileHelper
  - 现状：本地落盘
  - 规划：通过“文件存储抽象 IFileStorage”适配阿里云 OSS（见“基础设施-存储”）
  - 迁移：不改控制器签名；替换 provider 即生效
- 统一任务域（供本工具及后续导入类业务复用）
  - Job：统一任务表，区分业务通过 JobCategory（本工具固定 "QO"）
  - JobItem：统一任务明细表
  - 好处：统一前后端组件、统一审计与重试逻辑
  - 字段建议：
    - Job(Id, JobCategory, UserId, Status[Pending/Running/Failed/Succeeded/PartiallySucceeded/Canceled], Total, Succeeded, Failed, Progress, StartedAt, FinishedAt, CreatedTime, MetaJson)
    - JobItem(Id, JobId, Status[Pending/Running/Succeeded/Failed/Skipped/Canceled], PayloadJson, ResultJson, IssuesJson, CreatedTime, FinishedTime)

5) 接口（后端，测评模块 /testing/qo，控制器 QoController）

- POST /testing/qo/jobs：以已上传文件创建任务（入参：FileAssetId[]，JobCategory 固定 "QO"）
- GET /testing/qo/jobs?page=...：任务分页列表（支持状态/时间过滤）
- GET /testing/qo/jobs/{id}：任务详情（含 Paged JobItems）
- GET /testing/qo/jobs/{id}/progress：任务进度（轮询用，返回 {status, progress, succeeded, failed}）
- PATCH /testing/qo/items/{itemId}：人工修正单题（仅修改 Item.ResultJson/IssuesJson）
- POST /testing/qo/jobs/{id}/export?format=excel：导出任务结果
- POST /testing/qo/jobs/{id}/import-to-bank：一键导入题库（可选；参数：QuestionBankId、CategoryId、仅有效题）

6) 服务组件（后端）

- DocxParser：基于 DocumentFormat.OpenXml（OpenXML SDK）解析段落/表格，启发式切分题目块；失败段落 rawText 兜底
- AiRecognizer：阿里云百炼（Qwen）通用客户端；按段落/题块识别；含分段、缓存与失败退避
- QualityChecker：规则校验与问题清单；提供建议修复
- ExcelExporter/Importer：基于 NPOI 的导出/导入能力（导出为 MVP 强制；导入在 V1.2）
- ImportOrchestrator：将有效题映射为 Testing 实体并落库（基于 BaseService 审计与权限）

7) 入库与合格标准（MVP 关键约定）

- 入库对象：仅导入“质量校验通过”的题目
- 不回滚：MVP 阶段不对“未通过项”做整体回滚；其余保留在任务结果中，供用户修正后再导入
- 最低合格标准：题型合法 + 有题干 + 有答案 即可导出/入库
  - 解析/难度/知识点/分值 等为增强字段，不作为入库阻断条件（MVP）

8) 前端（复用能力）

- 通用任务列表/任务详情组件（按 JobCategory 配置列与详情渲染）
- 通用文件选择器（从 FileAsset 列表挑选），与现有上传弹窗兼容
- 题目预览/批量修正组件（当前工具专用，但可参数化复用）

9) 异步进度与实时通知（MVP 与后续）

- MVP：仅前端 3~5s 轮询 GET /testing/qo/jobs/{id}/progress
- V1.2：SSE（Server-Sent Events）提供实时事件流（若排期允许，可提前至 V1.1；默认 V1.2）
  - 端点：GET /testing/qo/jobs/{id}/events（Content-Type: text/event-stream）
  - 事件：job-progress、job-completed、job-failed

二、基础设施（可复用基建）

A. 存储抽象：IFileStorage（复用现有上传接口，替换后端存储实现）

- 位置：Common/Infrastructure/Storage
  - IFileStorage、LocalFileStorage（默认）、AliyunOssFileStorage（增量）
- 要点：SaveAsync/GetAsync/DeleteAsync；由 FileService 以 DI 注入；AliyunOssSettings { Endpoint, Bucket, AccessKeyId, AccessKeySecret, BaseDir }
- 兼容：不改 UploadController 签名；先 Local，后切 OSS

B. 百炼（阿里云百炼）通用客户端

- 位置：Common/Infrastructure/AI/Bailian
  - IBailianClient、BailianClient（限流/重试/失败退避/日志/缓存钩子）
  - BailianSettings { Endpoint, ApiKey, Model, TimeoutSeconds }
- 能力：RecognizeQuestionsAsync(rawText|segments, options) → 标准 Schema 输出

C. 导入/导出能力（Excel）

- 位置：Common/Infrastructure/IO/Excel
  - IExcelExporter、IExcelImporter；NpoiExcelExporter、NpoiExcelImporter
- 模板：题目标准模板（type, stem, options[A-D], answer, analysis, difficulty, knowledgePoints, score, source, updatedAt）
- 依赖：Common.csproj 新增 NPOI；API 不直接引 Excel 包

D. 文档解析适配（可复用）

- 位置：Common/Infrastructure/Parsing
  - 抽象：IDocxParser、IExcelReader、IPdfTextExtractor、IImageOcr
  - 实现（建议）：
    - Docx：DocumentFormat.OpenXml
    - Excel：NPOI（读写同源）
    - PDF（V1.3）：UglyToad.PdfPig（文本型 PDF）
    - OCR（后续）：阿里云 OCR 或 Tesseract
  - MVP：仅启用 Docx + NPOI（导出）；Excel 导入在 V1.2

E. 通用任务域

- 位置：Model/Models/System（实体），Services/System（服务）
  - 实体：Job、JobItem、FileAsset（复用 BaseService 审计与权限）
  - 服务：IJobService/IFileAssetService + 实现
- 前端：通用 JobList/JobDetail 组件





七、与现有项目契合度说明

- 上传：100% 复用 UploadController/FileService；后端以 IFileStorage 切换到 OSS
- 入库：复用 Testing 模块与 BaseService 审计/权限
- 通用化：任务域、文件资产、百炼客户端、Excel 导入导出、解析适配均为可复用基建
- 命名与路由：JobCategory 固定 "QO"；路由 /testing/qo；控制器 QoController

八、包依赖与工程落点（核查）

- Common.csproj：
  - 已有：Aliyun.OSS.SDK.NetCore
  - 建议新增：NPOI、DocumentFormat.OpenXml、UglyToad.PdfPig（V1.3）
- API.csproj：保持现状

九、最小上线与后续演进

- 最小上线（MVP 强制）：docx→识别→质检→Excel 导出（任务可运行、可预览、可导出）
- 可选：一键入库（若当期排期紧，顺延至 V1.1）
- 后续：PDF/图片（含 OCR）、知识点联动、难度模型、相似题聚类、批量纠错建议

附：命名与目录建议（示例）

- Common/Infrastructure/Storage/{IFileStorage, LocalFileStorage, AliyunOssFileStorage}.cs
- Common/Infrastructure/AI/Bailian/{IBailianClient, BailianClient}.cs
- Common/Infrastructure/IO/Excel/{IExcelExporter, NpoiExcelExporter, IExcelImporter, NpoiExcelImporter}.cs
- Common/Infrastructure/Parsing/{IDocxParser, DocxParser, IExcelReader, NpoiExcelReader, IPdfTextExtractor, PdfPigTextExtractor}.cs
- Model/Models/System/{Job, JobItem, FileAsset}.cs
- Services/System/{JobService, FileAssetService}.cs
- API/Controllers/Testing/QoController.cs（任务接口）


 待办下一步（建议按序执行）：
 
  E. （可选）一键入库最小实现（若本迭代排期充足）
     - 仅导入“质量校验通过”的题目，其余保留任务结果，不做事务回滚


MVP 开发进度与待完善清单

- 包依赖（OpenXML/NPOI）：已完成
- IFileStorage + LocalFileStorage + DI 注册：已完成
- IBailianClient（占位）+ DI 注册：已完成（未接入真实 API，后续接入）
- DocxParser（最小版，rawText 兜底）：已完成
- 系统实体 Job/JobItem/FileAsset：已完成（未生成迁移/未升级 DB）
- 服务 IJobService/IFileAssetService：已完成
- 控制器 QoController（创建任务/进度查询）：已完成
- Excel 导出实现（NpoiExcelExporter）与导出端点：已完成
- QO 任务后台处理器（分段/AI 识别/生成 JobItem/进度更新）：未完成
- 质量检查模块（最低合格标准校验/IssuesJson）：未完成

8) 前端（复用能力）


