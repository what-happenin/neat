---
title: "[已废弃] 日志架构升级方案 (V2.0)"
order: 91
lastUpdated: true
---

# [已废弃] 日志架构升级方案 (V2.0)

> **注意**: 本架构设计（基于 NLog + ManagerLogs）已过时。最新架构请参考 [结构化日志架构](./structured-logging-architecture.md)。


## 1. 核心设计理念

鉴于系统的规模与现状，我们不引入复杂的 ELK (Elasticsearch, Logstash, Kibana) 堆栈，也不建议将“请求日志”与“操作日志”强行拆分为两张表。

我们采用 **“NLog 文件兜底 + 数据库增强日志”** 的双层架构。

### 1.1 双层分工

| 特性 | **NLog 文件日志** (现已存在) | **ManagerLogs 数据库日志** (本次改造核心) |
| :--- | :--- | :--- |
| **定位** | **系统级兜底** | **业务级审计 & 排查** |
| **存储介质** | 磁盘文本文件 | SQL Server / MySQL 数据库 |
| **内容重点** | 完整的异常堆栈 (StackTrace)、线程信息、系统启动/停止信息 | **请求参数 (Body)**、**异常简述**、**操作人**、**耗时**、**控制器/Action** |
| **查询方式** | 登录服务器，用记事本或 `grep` 查看 | **管理后台 Web 界面** (支持筛选、搜索、查看详情) |
| **保留策略** | 滚动保留 (如 30 天) | 定时清理 (如保留 30-90 天) |
| **主要用途** | 解决“服务起不来”、“数据库连不上”等底层问题 | 解决“用户说报错了”、“谁删了数据”、“刚刚提交了什么参数”等业务问题 |

---

## 2. 数据库日志改造方案

### 2.1 决策：复用还是新建？

**结论：复用并升级 `ManagerLogs` 表。**

*   **现状**：`ManagerLogs` 目前仅记录了 URL 和 Query，功能简陋，但已具备基础框架。
*   **理由**：新建一张 `RequestLogs` 表会导致功能重叠（管理员的操作本身就是 Request），且增加了前后端开发维护成本。
*   **升级目标**：将 `ManagerLogs` 从单一的“URL记录表”升级为全能的“请求审计表”。

### 2.2 表结构变更 (Schema Changes)

在现有 `ManagerLogs` 表基础上，必须新增核心字段，以解决“看不到参数”、“看不到异常详情” 的痛点。实体需继承 `AuditableEntity` 基类。

| 字段名 | 类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| **Body** | `nvarchar(max)` | 否 | **核心新增**。记录请求体 JSON (如 POST 提交的表单数据)。需做长度截断 (如 4KB)。 |
| **ResponseBody** | `nvarchar(max)` | 否 | **核心新增**。记录响应体 JSON。 |
| **RequestHeaders** | `nvarchar(max)` | 否 | **核心新增**。记录重要请求头信息。 |
| **ErrorMessage** | `nvarchar(max)` | 否 | **核心新增**。记录异常报错信息 (Message)，不含堆栈。 |
| **IP** | `varchar(50)` | 否 | 客户端 IP 地址。 |
| **Duration** | `long` | 否 | 请求耗时 (毫秒)，用于性能分析。 |
| **BrowserInfo** | `nvarchar(500)` | 否 | 浏览器信息 (User-Agent 解析后)。 |
| **OsInfo** | `nvarchar(100)` | 否 | 操作系统信息。 |
| **ControllerName** | `nvarchar(100)` | 否 | 控制器名称。 |
| **ActionName** | `nvarchar(100)` | 否 | 动作名称。 |
| **Method** | `varchar(10)` | 是 | 请求方式 (GET/POST/PUT/DELETE)。 |

**注**：需为关键字段（如 `CreatedTime`, `ControllerName`, `ActionName`, `Method`）添加数据库索引 `[Index]`，并为字段添加 `[Comment]` 数据库注释。

### 2.3 记录策略 (Filter 逻辑升级)

修改 `GlobalRequestFilter`，实现智能记录策略，避免日志爆炸：

1.  **记录范围**：
    *   **写操作**：所有 `POST`, `PUT`, `DELETE`, `PATCH` 请求。
    *   **异常请求**：所有状态码 `>= 400` 的请求。
    *   **特定业务**：关键的 `GET` 请求。
2.  **数据处理规则**：
    *   **Body 读取**：启用 `EnableBuffering()`。
    *   **敏感脱敏**：识别 `password` 等字段并替换。
    *   **长度截断**：Body 超过 4000 字符截断。

---

## 3. 后端服务层重构

1.  **逻辑迁移**：将 `ManagerLogController` 中的分页查询逻辑移动到 `ManagerLogService` 服务类中，保持控制器简洁。
2.  **详情接口**：增加详情查询方法和接口 (`GetById`)。
3.  **DTO 映射**：在 `ManagerProfile` 中配置对象映射。
4.  **查询参数增强**：`ManagerLogParameter` 增加状态码、请求时间范围、请求方式等筛选字段。

---

## 4. 前端功能升级 (Admin Portal)

### 4.1 列表页 (List) - `list.vue`
参考课程查询列表界面进行调整，统一工具栏布局。

*   **筛选器**：
    *   **关键字**：支持搜索 用户名/IP/控制器/动作。
    *   **状态**：成功 / 失败。
    *   **时间范围**：开始时间 - 结束时间（修复组件宽度显示问题）。
    *   **请求方式**：GET/POST/PUT/DELETE 下拉筛选。
*   **表格列**：
    *   显示：用户名、IP、**控制器**、**动作**、**请求方式**、路径、耗时、状态、操作时间。
    *   操作列：使用 **图标按钮** (👁️) 替代文字“详情”。

### 4.2 详情页 (Detail Dialog) - `detail.vue`
将详情弹窗逻辑拆分为独立组件 `detail.vue`，避免代码耦合。

*   **布局优化**：
    *   使用 `el-descriptions` **双列布局**，短字段（如IP、状态码）一行两列显示，长字段（如URL、Body）独占一行。
    *   解决 Label 宽度过窄导致换行的问题。
*   **JSON 美化**：
    *   引入 `vue3-json-viewer` 插件。
    *   **请求头、请求Body、响应Body** 使用插件进行格式化展示，支持 **高亮**、**折叠/展开**、**一键复制**。
*   **异常展示**：
    *   高亮展示 `ErrorMessage`。

### 4.3 依赖管理
*   安装 `vue3-json-viewer`：`npm install vue3-json-viewer`
*   引入样式：`import "vue3-json-viewer/dist/vue3-json-viewer.css"`

---

## 5. 日志清理策略
*   **定时任务**：完善日志清理任务，默认清理 **30天以前** 的日志。
*   **配置化**：后期可支持从配置文件读取保留天数。（TODO: 代码中添加注释标记）
