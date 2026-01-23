---
title: 前端重构指南
---

# 前端重构指南

## 1. 概述
本文档记录了前端项目的重构内容，主要包括路由模块化拆分和列表数据提取逻辑的优化。旨在提高代码的可维护性、可扩展性和稳定性。

## 2. 路由模块化
为了解决 `router/config.js` 文件过大且难以维护的问题，我们将路由配置按功能模块进行了拆分。

### 2.1 模块文件位置
所有路由模块文件均存放于 `src/router/modules/` 目录下：
- **`manager.js`**: 管理员相关路由
- **`member.js`**: 会员管理相关路由
- **`article.js`**: 文章管理相关路由
- **`learning.js`**: 教学模块路由（已有）
- **`testing.js`**: 测评模块路由（已有）

### 2.2 如何新增路由
1.  找到对应的模块文件（如 `src/router/modules/member.js`）。
2.  在数组中添加新的路由对象。
3.  确保使用了 `@/pages/...` 别名路径引入组件。
4.  如果需要创建新模块：
    - 在 `modules` 目录下新建 `.js` 文件。
    - 导出路由数组。
    - 在 `src/router/config.js` 中引入并使用扩展运算符 `...` 加入到主路由配置中。

## 3. 列表数据提取优化
针对后端接口返回数据结构可能不一致的情况（有时直接返回数组，有时返回包含 `items` 的对象），我们在 `src/composables/useListHelpers.js` 中增强了数据提取逻辑。

### 3.1 变更内容
修改了 `fetchPagedList` 和 `fetchApiList` 方法，增加了智能提取逻辑：

```javascript
// 智能提取列表数据
let items = []
const body = res?.data
if (Array.isArray(body)) {
  items = body
}
else if (body && Array.isArray(body.items)) {
  items = body.items
}
```

### 3.2 优势
- **兼容性强**: 同时支持 `res.data` 为数组和 `res.data.items` 为数组的两种接口格式。
- **容错性高**: 默认回退为空数组，避免页面报错。

## 4. 最佳实践
- **路由定义**: 尽量保持 `config.js` 简洁，业务路由全部下沉到模块文件中。
- **列表请求**: 使用 `useListHelpers` 提供的 `fetchPagedList` 或 `fetchApiList`，无需手动处理数据解包。
