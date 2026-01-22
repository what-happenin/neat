# 新版 API 契约对接开发文档

## 1. 概述

本项目引入了 **OpenAPI Generator** 实现 API 契约自动化。前端不再需要手动编写 `src/api/*.js` 文件，而是通过脚本直接生成强类型的 API 客户端代码。

**优势：**
*   **自动化**：后端 DTO 变更，前端一行命令自动同步。
*   **类型安全**：生成 TypeScript 定义，即便在 JS 文件中也能享受 VS Code 的智能提示和参数校验。
*   **零低级错误**：彻底告别拼写错误和参数顺序错误。

---

## 2. 快速开始

### 2.1 生成/更新 API 代码

当后端接口发生变更（并运行在本地 `http://localhost:5200`）时，执行以下命令更新前端代码：

```bash
# 生成 System 模块 API (生成到 src/api/generated/system)
npm run gen:system
```

> 可以在 `package.json` 中查看更多生成命令。

### 2.2 在 Vue 页面中使用

#### 第一步：引入工厂函数和 API 类

```javascript
// 1. 引入工厂函数 (用于适配现有的 http.js)
import { createApi } from '@/api/client-factory'

// 2. 引入生成的 API 类 (根据模块路径，如 system)
import { SysAppApi } from '@/api/generated/system'
```

#### 第二步：创建 API 实例

```javascript
// 建议在 script setup 顶部创建实例
const sysAppApi = createApi(SysAppApi)
```

#### 第三步：调用 API 方法

所有方法名都由生成器自动生成，通常遵循 `api[模块][实体][动作]` 的命名规则。VS Code 会自动提示。

**1. 获取详情 (GET)**

```javascript
// 旧版: SettingAppApi.getApp(id)
// 新版:
const res = await sysAppApi.apiSystemSysAppsIdGet(id)
const appData = res.data // 注意：生成的代码返回 AxiosResponse，数据在 data 属性中
```

**2. 新增/创建 (POST)**

```javascript
// 旧版: SettingAppApi.createApp(dto)
// 新版:
await sysAppApi.apiSystemSysAppsPost(dto)
```

**3. 修改/更新 (PUT)**

```javascript
// 旧版: SettingAppApi.updateApp(id, dto)
// 新版:
await sysAppApi.apiSystemSysAppsIdPut(id, dto)
```

**4. 删除 (DELETE)**

```javascript
// 旧版: SettingAppApi.deleteApp(id)
// 新版:
await sysAppApi.apiSystemSysAppsIdDelete(id)
```

---

## 3. 进阶用法 (配合 Composables)

### 3.1 配合 `useListHelpers` 获取列表

`fetchApiList` 已升级支持直接传入函数，这是最推荐的用法，因为可以显式看到参数映射关系。

```javascript
const { fetchApiList } = useListHelpers(proxy.$api)

const initData = async () => {
  const query = datas.searchParam
  
  await fetchApiList({
    // 关键：这里使用箭头函数显式传递参数
    // 优势：参数顺序一目了然，VS Code 会提示每个参数的含义
    apiMethod: (p) => sysAppApi.apiSystemSysAppsGet(
      query.isActive, // isActive
      undefined,      // ownerUserId
      undefined,      // limit
      undefined,      // siteId
      query.keyword,  // keyword
      undefined,      // status
      p.orderBy,      // orderBy
      undefined,      // fields
      undefined,      // format
      p.pageIndex,    // pageIndex
      p.pageSize      // pageSize
    ),
    params: query, // 仅用于 fetchApiList 内部合并 pageIndex/pageSize，实际请求参数由上方函数决定
    
    // ... 其他回调 (onSuccess, etc.)
  })
}
```

### 3.2 配合 `usePatchField` 局部更新

```javascript
// 在 list.vue 中
const { patchField } = usePatchField(
  // 适配器：将 (id, patchDoc) 转发给生成的 API
  (id, patch) => sysAppApi.apiSystemSysAppsIdPatch(id, patch), 
  val => { datas.loading = val }
)
```

---

## 4. 常见问题 (FAQ)

### Q1: 为什么要用 `createApi`？可以直接 `new SysAppApi()` 吗？
**A: 不可以。**
我们现有的 `http.js` 封装了拦截器，默认会自动解包响应（直接返回 `res.data`）。
但生成的 TypeScript 代码期望得到完整的 `AxiosResponse`（包含 `status`, `headers`, `data`）。
`createApi` 的作用是创建一个代理，告诉 `http.js` **“这次请求不要解包，把原始对象给我”** (`returnRaw: true`)，从而完美兼容两者。

### Q2: 生成的方法参数太多，记不住顺序怎么办？
**A:** 使用 VS Code 的参数提示功能。
在输入 `sysAppApi.apiSystemSysAppsGet(` 时，编辑器会高亮显示当前参数名称。对于不需要的中间参数，传入 `undefined` 即可。

### Q3: 以前的 API 文件 (`src/api/setting/app.js`) 还需要吗？
**A:** 不需要了。
当页面重构完成后，可以删除对应的旧 API 文件。

### Q4: 遇到 `400 Bad Request` 怎么排查？
**A:** 
1. 检查浏览器 Network 面板，查看发送的 JSON 数据结构。
2. 对比生成的 `api.ts` 中的参数定义，确保没有传错位置（例如把 `keyword` 传到了 `limit` 的位置）。
