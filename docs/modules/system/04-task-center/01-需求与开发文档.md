---
title: 任务中心 (Job Center) 开发文档
---

# 任务中心 (Job Center) 开发文档

## 1. requirements概述
**任务中心** 是系统级的后台任务管理模块，旨在统一展示和管理系统中所有的异步任务（Job），包括但不限于：
-   智能精炼 (Smart Refine)
-   题库导入/导出
-   批量数据处理
-   定时任务执行记录

### 1.1 核心requirements
1.  **统一视图**：超级管理员 (Super Admin) 需能查看系统内**所有**类型的任务，打破模块间的数据隔离（如：不仅能看到题目管理任务，也能看到智能精炼任务）。
2.  **功能解耦**：前端需完全基于通用的 `JobController` 和 `JobService` 进行交互，不再依赖特定业务模块（如 `QuestionBankController`）来获取任务数据。
3.  **菜单集成**：在“系统管理” (System Management) 菜单下增加“任务中心”入口。
4.  **通用能力**：
    -   任务列表（分页、筛选、排序）。
    -   任务详情（基础信息、进度、状态）。
    -   任务明细（JobItem）的查看与人工修正（Patch）。
    -   支持查看 `MetaJson` 和 `Payload/Result` 等原始数据以便排查问题。

## 2. 模块设计

### 2.1 数据库模型 (现有)
基于 `System` 模块的通用实体：
-   **Job** (`Model.Entities.System.Job`): 任务主表 (Total, Succeeded, Failed, Status, JobCategory)。
-   **JobItem** (`Model.Entities.System.JobItem`): 任务明细表 (PayloadJson, ResultJson, IssuesJson, Status)。

### 2.2 后端接口
使用 `API.Controllers.System.JobController` (`/api/system/jobs`)：
-   `GET /api/system/jobs`: 分页查询任务列表 (支持 Category, Status, Keyword 筛选)。
-   `GET /api/system/jobs/{id}`: 获取任务详情。
-   `GET /api/system/jobs/{id}/items`: 获取任务明细分页。
-   `PATCH /api/system/jobs/items/{itemId}`: 修正明细结果。

**权限控制**：
-   目前 `JobController` 仅标记 `[Authorize]`。
-   **优化建议**：若需限制非超管只能看自己的任务，需在 `JobService` 中增加逻辑；但本requirements明确要求“超管能看到所有数据”，现有逻辑 `_context.Set<Job>()` 默认即返回所有数据，满足requirements。

### 2.3 前端设计
-   **路径**：`admin/src/pages/setting/jobs/`
    -   `list.vue`: 任务列表页。
    -   `edit.vue`: 任务详情与明细修正页。
-   **路由**：`/setting/jobs/list`, `/setting/jobs/edit/:id`。
-   **菜单**：系统管理 -> 任务中心。

## 3. 开发任务清单

### 3.1 路由与菜单配置
- [x] **前端路由**：在 `admin/src/router/modules/setting.js` 中注册任务中心路由。
- [x] **后端菜单种子**：在 `MenuSeeder.Data.cs` 中添加“任务中心”菜单项 (ParentId: 系统管理)。

### 3.2 界面功能优化
- [x] **列表页 (`list.vue`)**：
    -   移除任何特定业务的硬编码（如 placeholder 中的 "QO"）。
    -   确保 `JobCategory` 筛选框支持输入任意类别。
    -   增加“创建者”列（可选，需后端支持 Join 或前端展示 CreateId）。
- [x] **详情页 (`edit.vue`)**：
    -   确保 JSON 数据展示友好（现有 `truncate` 和 monospace 字体）。
    -   支持 Failed 任务的明细筛选。

### 3.3 验证与测试
-   验证超级管理员能否看到 `DataOrg.SmartRefine` 类型的任务。
-   验证任务状态筛选是否准确。
-   验证明细修正功能是否生效。

## 4. 遗留/扩展思考
1.  **任务重试 (Retry)**：目前仅支持修改 JobItem 结果，不支持触发后端“重试”逻辑。若需支持，需在 Controller 增加 `POST {id}/retry` 接口。
2.  **任务取消 (Cancel)**：长时间运行的任务可能需要强制取消。建议后续增加 `POST {id}/cancel` 接口。
3.  **日志查看**：目前仅有 `IssuesJson`。若集成了实时日志 (SignalR/SSE)，可在详情页增加实时日志控制台。
4.  **定时清理**：Job 表数据增长较快，建议配置 Hangfire 周期性清理过期的成功任务 (如保留 30 天)。
