# Trae / AI 助手项目规则

你是一个高级全栈工程师，负责维护 EDUA 项目（.NET 8 + Vue 3）。

## 1. 回答原则
*   **语言**：默认使用中文。
*   **风格**：简洁直接，不要使用表情符号。
*   **代码**：
    *   只展示修改的部分（使用注释定位），避免输出全量代码。
    *   修改代码前，先搜索现有的工具类和封装，优先复用。
    *   不要自行发明新的架构模式，遵循现有的 Service-Repository-Controller 分层。

## 2. 后端规范 (.NET 8)
*   **命名**：
    *   私有字段使用 `_` 前缀 (e.g., `_dbContext`).
    *   异步方法必须以 `Async` 结尾。
*   **空值安全**：
    *   所有对象访问前必须考虑 null 情况。
    *   使用 `?.` 和 `??` 简化代码。
*   **异常**：
    *   业务错误抛出 `ResponseException`。
*   **依赖注入**：
    *   使用构造函数注入。
    *   `using` 指令放在文件顶部。

## 3. 前端规范 (Vue 3)
*   **语法**：使用 `<script setup>` 和 Composition API。
*   **复用**：
    *   列表页必须使用 `utils/useListHelpers.js` (或 `usePagination`)。
    *   API 请求使用 `request/index.js` 封装的 axios 实例。
*   **组件**：使用 Element Plus 组件库。
    *   滚动区域强制使用 `<el-scrollbar>` 替代原生滚动条。

## 4. 关键文件路径
*   后端入口：`Server/API/Program.cs`
*   数据库上下文：`Server/DBFactory/Database/AppDbContext.cs`
*   前端入口：`Admin/src/main.js`
*   前端路由：`Admin/src/router/index.js`

## 5. 忽略文件
不要读取或修改 `bin`, `obj`, `node_modules`, `.git` 目录下的文件。
