---
title: 前端调用指南
order: 30
lastUpdated: true
---

# 前端调用指南

> **适用范围**: 前端开发人员
> **技术栈**: Vue 3 + TypeScript (Generated) + Axios

## 1. 生成 API 代码

当后端接口发生变更（并运行在本地 `http://localhost:5200`）时，在 `admin` 目录下执行以下命令：

```bash
# 生成 System 模块 API (生成到 src/api/generated/system)
npm run gen:system
```

> 提示：可在 `package.json` 的 `scripts` 中查看所有可用的生成命令。

## 2. 目录结构规范

为了保持代码整洁并支持渐进式迁移，前端 API 目录结构如下：

```text
src/api/
├── generated/           # 🛑 [机器生成] 严禁手动修改
│   └── system/          # 按微服务/模块隔离
│       ├── model/       # DTO 接口定义 (SysAppDto.ts)
│       └── api/         # API 请求类 (SysAppApi.ts)
├── manual/              # ✍️ [手动维护] 存放无法自动生成的复杂逻辑（可选）
├── client-factory.ts    # 🏭 [核心] API 实例工厂，用于桥接现有 Axios 拦截器
└── ... (旧文件)          # ⚠️ 逐步废弃的旧 API 文件
```

## 3. 在 Vue 中使用

### 3.1 引入与实例化

```javascript
// 1. 引入工厂函数 (用于适配现有的 http.js)
import { createApi } from '@/api/client-factory'

// 2. 引入生成的 API 类 (根据模块路径，如 system)
import { SysAppApi } from '@/api/generated/system'

// 3. 创建实例 (建议在 script setup 顶部)
const sysAppApi = createApi(SysAppApi)
```

### 3.2 调用 API 方法

所有方法名由生成器根据后端 URL 和 Method 自动生成，通常遵循 `api[模块][实体][动作]` 规则。

```javascript
// 获取列表 (GET)
// 参数顺序：IDE 会自动提示，不需要记忆
const res = await sysAppApi.apiSystemSysAppsGet({
    pageIndex: 1,
    pageSize: 10,
    keyword: 'test'
});
const items = res.data; // 注意：数据在 data 属性中

// 创建 (POST)
await sysAppApi.apiSystemSysAppsPost({ name: 'New App' });

// 更新 (PUT)
await sysAppApi.apiSystemSysAppsIdPut(id, { name: 'Updated App' });

// 删除 (DELETE)
await sysAppApi.apiSystemSysAppsIdDelete(id);
```

### 3.3 配合 `useListHelpers` (推荐)

在列表页中，配合 `useListHelpers` 可以极大简化代码：

```javascript
const { fetchApiList } = useListHelpers(proxy.$api)

const initData = async () => {
  await fetchApiList({
    // 使用箭头函数显式传递参数，清晰直观
    apiMethod: (p) => sysAppApi.apiSystemSysAppsGet(
      datas.searchParam.isActive, 
      undefined, // 不需要传的参数给 undefined
      undefined,
      undefined,
      datas.searchParam.keyword,
      p.orderBy,
      undefined,
      undefined,
      undefined,
      p.pageIndex,
      p.pageSize
    ),
    // ...
  })
}
```

## 4. TypeScript 兼容性

本项目虽然包含 `.js` 和 `.vue` 文件，但完全兼容生成的 `.ts` 代码：
*   **开发时**: VS Code 会自动读取 `.ts` 类型定义，在 `.js/.vue` 文件中提供智能提示。
*   **编译时**: Vite (esbuild) 会自动移除类型注解，编译为浏览器可运行的 JS。

> **建议**: 新开发的 Vue 页面建议在 `<script>` 标签上添加 `lang="ts"`，以获得最完美的类型支持。
