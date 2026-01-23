---
title: 智能精炼服务 (Smart Refine) 拓展功能requirements规格说明书 (v1.1)
---

# 智能精炼服务 (Smart Refine) 拓展功能requirements规格说明书 (v1.1)

## 1. 引言

### 1.1 背景
当前智能精炼服务已具备基础的“上传 -> 处理 -> 下载”全流程能力，且支持免登录试用。为了提升企业级数据处理的效率、可视性和灵活性，同时构建合理的商业闭环，计划引入**会员中心集成**、**自定义模板管理**、**批量任务处理**及**可视化报告**等功能。

### 1.2 目标
1.  **分级体验**: 明确区分“访客试用”与“会员专业”模式，通过高级功能引导用户注册/付费。
2.  **资产沉淀**: 在会员中心沉淀用户的模板资产和历史数据资产。
3.  **风控与成本**: 建立批量任务的配额限制与积分消耗机制，控制 LLM 成本。

---

## 2. 核心架构与功能规划

### 2.1 功能分级策略 (Feature Tiering)

| 功能点 | 访客模式 (Guest / Anonymous) | 会员模式 (Member / Logged-in) |
| :--- | :--- | :--- |
| **入口** | 首页直接进入 / 落地页 | 会员中心 -> 数据精炼 |
| **文件上传** | 单文件 | **批量上传 (支持文件夹拖拽)** |
| **模板使用** | 仅系统预置模板 (智能推断) | **自定义模板 + 系统模板** |
| **任务历史** | 无 (刷新丢失 / 短期 Session) | **永久保存 (支持检索与回放)** |
| **可视化报告** | 简易结果预览 | **完整仪表盘 (Dashboard)** |
| **导出格式** | 基础 Excel | 高级 Excel (多 Sheet) / PDF / API |
| **限额 (Quota)** | 每日 3 次 / 单文件 5 页 | **消耗积分 (按 Token 或行数计费)** |

### 2.2 会员中心集成 (Account Integration)

建议将高级功能完全归纳到现有的会员中心体系中，复用 `PageContainer` 和 `useAccountMenu`。

#### 2.2.1 菜单规划
在 `useAccountMenu.js` 中新增 `data-refine` 模块：
*   **数据精炼 (Data Refine)**
    *   **开始精炼**: 包含批量上传、模板选择的完整工作台。
    *   **我的任务**: 历史任务列表，支持查看状态、下载结果、查看可视化报告。
    *   **模板管理**: 自定义模板的 CRUD。

---

## 3. 功能详情

### 3.1 可视化报告生成 (Visualized Reporting)

#### 3.1.1 业务requirements
用户在任务完成后，不仅需要下载结果，还需要查看本次精炼任务的统计概览，以便快速评估模型效果和数据质量。

#### 3.1.2 功能点
1.  **关键指标卡片 (KPI Cards)**:
    *   **总处理条数**: 任务包含的总数据行/页数。
    *   **成功/失败数**: 清晰展示通过校验和失败的条数。
    *   **平均耗时**: 单条数据的平均处理时间（秒）。
    *   **字段完整度**: 关键字段的提取填充率。
2.  **图表展示**:
    *   **结果分布图 (饼图)**: 成功 vs 失败 vs 警告。
    *   **errors类型分布 (条形图)**: 统计失败原因 Top 5（如：JSON 解析失败、字段校验不通过、LLM 拒答等）。
3.  **导出报告**:
    *   支持将上述统计页面导出为 PDF 或图片快照。

#### 3.1.3 技术实现要点
*   **后端**: 需增强 `JobItem` 的errors信息记录结构，在 `GetResult` 接口中聚合 `IssuesJson` 数据返回给前端。
*   **前端**: 引入 ECharts 或 Chart.js，在 `StepResult` 组件中增加“分析报告”标签页。

---

### 3.2 用户自定义模板管理 (Custom Template Management)

#### 3.2.1 业务requirements
用户希望保存常用的精炼规则（如“简历提取模板”），并在下次任务中复用。需解决模板被修改或删除后，历史任务回溯的一致性问题。

#### 3.2.2 功能点
1.  **模板 CRUD**:
    *   创建、编辑、删除、查看精炼模板。
    *   模板基础信息：名称、描述、适用文件类型。
2.  **可视化字段编辑器**:
    *   **字段定义**: Key, Label, Type, Required, Validation Regex。
    *   **Prompt 调优**: 针对字段的提取指令。
3.  **模板快照 (Snapshot) 机制**:
    *   **问题**: 如果用户删除了模板 A，或者将模板 A 的规则完全改了，以前使用模板 A 的任务在“重试”或“查看详情”时会出错。
    *   **方案**: 任务创建 (`CreateTask`) 时，**不应只存储 `TemplateId`**，而必须将当时模板的完整配置 (`ConfigJson`) **深拷贝** 到 `SmartRefineJobMeta` 中。
    *   **优势**: 即使原模板被删，历史任务依然包含当时执行的所有规则上下文，保证“历史不可篡改”和“可复现性”。

#### 3.2.3 数据模型设计
```csharp
public class RefineTemplate : AuditableEntity, IBusinessSnowflakeId
{
    public string Name { get; set; }        // 模板名称
    public string Description { get; set; } // 描述
    public string GroupName { get; set; }    // 分组名称
    public string ConfigJson { get; set; }  // 核心配置 (字段定义、Prompt规则)
    public bool IsSystem { get; set; }      // 是否系统预置
}
```

---

### 3.3 批量任务与成本风控 (Batch Processing & Cost Control)

#### 3.3.1 业务requirements
支持一次性处理大量文件，但需严格控制 LLM 成本。

#### 3.3.2 功能点
1.  **批量上传**: 支持拖拽文件夹，解析出多个文件。
2.  **结果聚合**: 自动合并多个文件的处理结果，增加“来源文件”列。
3.  **成本预估与扣费**:
    *   **预估**: 上传后，根据文件大小/页数/字数，预估消耗积分（例如：1页 PDF = 10 积分）。
    *   **冻结**: 任务开始前冻结积分。
    *   **结算**: 任务完成后根据实际 Token 消耗进行多退少补（或简单按页扣除）。
    *   **限额**:
        *   单次任务最多 50 个文件。
        *   单文件最大 20MB。
        *   账户余额不足禁止提交。

---

## 4. 界面原型建议 (UI Prototypes)

### 4.1 会员中心 - 我的精炼 (Task List)
*   **布局**: 复用 `PageContainer`，使用标准 Table。
*   **列定义**: 任务ID | 模板名称 | 文件数 | 状态(Tag) | 成功率(Progress) | 耗时 | 创建时间 | 操作。
*   **操作列**: 查看详情 | 下载结果 | **再次执行** (Clone current config)。
*   **统计分析**: 在操作列增加“统计分析”按钮，点击后打开任务统计面板（与结果页的统计视图一致）。
*   **组件复用**: 抽象公共统计组件（如 `RefineStatsPanel`），在“结果页”与“任务列表弹窗”中复用，以减少重复实现。

### 4.2 会员中心 - 模板管理 (Template Manager)
*   **列表页**: 卡片式布局 (Grid)，展示模板名称、描述、使用次数。
*   **编辑器 (Drawer/Dialog)**:
    *   左侧：字段列表（可拖拽排序）。
    *   右侧：属性配置表单（字段名、类型、校验规则、Prompt）。
    *   底部：保存按钮。

### 4.3 会员中心 - 新建精炼任务 (New Task Workbench)
*   **布局**: 左右分栏或分步向导。
*   **区域 A (配置区)**:
    *   **选择模板**: 下拉框或弹窗选择（展示系统模板 + 个人模板）。
    *   **高级设置**: 容错率设置、输出格式偏好。
*   **区域 B (文件区)**:
    *   大面积上传区域，支持多文件。
    *   文件列表：显示每个文件的预估消耗积分。
*   **底部栏**:
    *   显示“总预估消耗：XXX 积分”。
    *   按钮：“确认并开始处理”。
*   **流程复用**: 复用现有基础流程 [index.vue](file:///c:/Users/hongj/source/my-projects/dataorg/web/pages/data-org/import/index.vue) 与 [components/smart-refine](file:///c:/Users/hongj/source/my-projects/dataorg/web/components/smart-refine) 下的步骤组件，通过配置项（如：是否显示模板选择、是否启用积分预估）进行增强，而非重写一套逻辑。
*   **复用点**: 继续使用 `StepUpload`、`StepCheck`、`StepConfirm`、`StepProgress`、`StepResult`，在 `useSmartRefine` 中以 Feature Flag/配置扩展会员专属能力（如批量上传、统计入口、成本计算）。

---

### 4.4 会员中心 - 总体数据统计 (Global Dashboard)
*   **入口**: 会员中心侧边菜单新增“数据统计”。
*   **范围**: 汇总该会员账号下所有精炼任务的总体统计。
*   **KPI**: 总任务数 | 成功率 | 平均耗时 | Top errors类型 | 近7天趋势。
*   **筛选**: 时间范围、模板类型、任务状态。
*   **图表**: 趋势折线图、结果分布饼图、errors Top5 柱状图。
*   **联动**: 点击图表区块可跳转到过滤后的“我的精炼任务列表”。

## 5. API 变更清单

### 5.1 新增接口
*   `GET /api/data-org/refine/templates`: 获取模板列表。
*   `POST /api/data-org/refine/templates`: 创建新模板。
*   `PUT /api/data-org/refine/templates/{id}`: 更新模板。
*   `DELETE /api/data-org/refine/templates/{id}`: 删除模板。
*   `GET /api/data-org/refine/tasks/{id}/statistics`: 获取任务统计数据（图表用）。
*   `GET /api/data-org/refine/tasks/history`: 获取历史任务列表（会员用）。
*   `GET /api/data-org/refine/stats/summary`: 获取会员维度总体统计（支持时间范围/模板过滤）。

### 5.2 修改接口
*   `POST /api/data-org/refine/tasks`:
    *   Payload 新增 `TemplateId` (long?)。
    *   **逻辑变更**: 后端需读取 `Template` 表，将 `ConfigJson` 复制到 Job 的 `MetaJson` 中（**快照机制**）。
    *   **逻辑变更**: 增加积分检查 (`PointService.CheckBalance`) 和 预扣除逻辑。

---

## 6. 非功能requirements补充

1.  **数据隔离**: 确保用户只能看到自己的模板和任务。
2.  **并发控制**: 单用户同时只能运行 1 个批量任务，避免资源独占。
3.  **大文件体验**: 批量导出超过 10MB 时，改为生成下载链接并通过站内信通知，而非直接 HTTP 响应流。

## 7. 开发计划 (Roadmap)
*   **阶段1**: 后端统计接口与模板快照机制落地（`tasks/{id}/statistics`、`stats/summary`）。
*   **阶段2**: 模板管理器 UI 与 CRUD 完成（会员中心）。
*   **阶段3**: 我的精炼任务列表增加“统计分析”按钮与弹窗，复用统计组件。
*   **阶段4**: 新建精炼工作台搭建，复用基础流程并引入配置增强（批量上传、积分预估）。
*   **阶段5**: 成本与限额控制接入（预估/冻结/结算），异常与风控提示完善。
*   **阶段6**: 总体数据统计菜单与 Dashboard 实现，图表联动任务列表。
*   **阶段7**: 集成测试与性能优化（分页效率、统计聚合、前端渲染流畅度）。
