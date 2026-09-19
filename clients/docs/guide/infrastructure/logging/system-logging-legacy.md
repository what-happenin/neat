---
title: "[已废弃] 全栈系统日志开发指南 (MVP)"
order: 92
lastUpdated: true
---

# [已废弃] 全栈系统日志开发指南 (MVP)

> **注意**: 本指南已过时。请参考最新的 [结构化日志开发指南](./structured-logging-guide.md)。

## 1. 项目背景与目标

针对旧版本日志系统存在的“查不到参数”、“看不到报错详情”、“检索困难”等痛点，我们开发了 MVP (Minimum Viable Product) 版本的全栈日志系统。本系统旨在为开发者提供一套**可视化、可搜索、全要素**的请求审计工具。

## 2. 核心架构设计

采用 **“NLog 文件兜底 + 数据库业务审计”** 的双层架构。

- **NLog (系统级)**: 负责记录系统启动、崩溃、数据库连接失败等底层致命errors（保留在服务器磁盘文件）。
- **ManagerLogs (业务级)**: 本次改造核心。全量记录 HTTP 请求/响应详情，用于业务排查（存储在数据库，通过管理后台查看）。

## 3. 后端核心实现 (`GlobalRequestFilter`)

位置: `server/API/Filters/GlobalRequestFilter.cs`

### 3.1 核心机制

利用 .NET Core 管道机制，通过 `IAsyncResourceFilter` 实现对请求全生命周期的拦截。

1. **Request Body 多次读取**:
    使用 `context.HttpContext.Request.EnableBuffering()`，确保 Body 流可以被 Reset 并多次读取（一次用于日志记录，一次用于 Controller 业务绑定）。
2. **Response Body 截获**:
    使用 `MemoryStream` 临时替换 `HttpContext.Response.Body`。待 Controller 执行完毕写入响应后，Filter 先读取流内容记录日志，再将其 `CopyToAsync` 回原始流发送给客户端。
3. **异步入库**:
    日志入库操作 `LogRequestAsync` 在 `finally` 块中执行，最大限度减少对主业务性能的影响。

### 3.2 智能异常提取

不仅记录 `try-catch` 捕获的堆栈信息，还针对业务层“吞掉异常但返回errors状态码”的情况做了增强：

- **场景**: 后端业务校验失败，返回 `{ "code": 500, "msg": "库存不足" }`，状态码为 500。
- **策略**: 过滤器检测到 `StatusCode >= 400` 且无显式异常时，会自动解析 `ResponseBody`，通过正则提取 `msg` 或 `message` 字段作为 `ErrorMessage` 记录，确保运维人员能直接看到errors原因。

### 3.3 数据安全与截断

- **敏感脱敏**: 自动正则匹配 `password`, `pwd`, `confirmPassword` 等字段，将其值替换为 `***`。
- **长度截断**: 防止大字段（如 Base64 图片上传）撑爆数据库，Body 和 ResponseBody 均限制最大 4000 字符，超长部分截断并标记 `...(truncated)`。

## 4. 前端交互实现 (Vue3 + Element Plus)

位置: `admin/src/pages/manager/log/`

### 4.1 独立详情组件 (`detail.vue`)

采用组件化设计，通过 `defineExpose({ open })` 暴露调用接口，降低与列表页的耦合。

- **Tab 分页布局**: 将复杂信息拆分为“基本信息”、“请求/响应信息”、“异常信息”三个维度，避免信息过载。
- **JSON 可视化**: 集成 `vue3-json-viewer`，支持语法高亮、折叠、一键复制。
- **请求头优化**: 自动检测请求头格式，支持 Key-Value 列表展示。
- **全屏模式**: 针对超长 JSON 数据，提供“全屏查看”功能。

### 4.2 列表查询优化 (`list.vue`)

- **多维度筛选**: 支持 状态码、请求方式 (GET/POST/PUT/DELETE)、时间范围、关键字 组合查询。
- **直观展示**: 耗时超过 1000ms 显示橙色警告，状态码使用 Tag 颜色区分（2xx 绿色，4xx/5xx 红色）。

## 5. 数据库设计 (`ManagerLogs`)

核心新增字段说明：

- `Body` (nvarchar(max)): 请求参数 (JSON)。
- `ResponseBody` (nvarchar(max)): 响应结果。
- `RequestHeaders` (nvarchar(max)): 请求头快照。
- `ErrorMessage` (nvarchar(max)): 提取的errors摘要。
- `Duration` (long): 接口耗时 (ms)。
- `BrowserInfo` / `OsInfo`: 客户端环境信息。

## 6. 快速上手指南

### 新环境部署

1. **数据库更新**: 执行最新的 Migration 或 SQL 脚本，确保 `ManagerLogs` 表包含上述新字段。
2. **依赖安装**: 前端运行 `npm install vue3-json-viewer`。
3. **配置检查**: 确保 `appsettings.json` 中数据库连接字符串正确。

### 日常排查流程

1. **用户反馈**: "刚刚保存文章失败了"。
2. **定位日志**: 登录管理后台 -> 系统日志 -> 筛选“失败”状态 -> 按时间倒序。
3. **查看详情**: 点击详情 -> 查看“异常信息” Tab，通常能直接看到 "文章标题不能为空" 等具体errors。
4. **复现 Bug**: 查看“请求/响应” Tab -> 复制 `Request Body` -> 在本地 Postman 中复现调试。

## 7. 维护与扩展

- **添加脱敏字段**: 修改 `GlobalRequestFilter.cs` 中的 `MaskSensitiveData` 方法正则。
- **调整截断长度**: 修改 `LogRequestAsync` 中的 `4000` 阈值。
- **日志清理**: 目前需依赖定期数据库清理任务（建议保留 30-90 天）。

---
*文档生成时间: 2025-12-25*
*适用版本: EDUA V2.0+*
