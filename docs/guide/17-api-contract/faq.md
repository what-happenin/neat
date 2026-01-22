---
title: 常见问题与排查
order: 40
lastUpdated: true
---

# 常见问题与排查 (FAQ)

## 1. Swagger 生成警告

**现象**:
生成时控制台出现 `WARN ... Empty operationId found for path ... Renamed to auto-generated operationId`.

**原因**:
后端 Controller 未显式指定 `OperationId`，生成器自动根据 URL 生成了一个默认名称（如 `apiSystemJobsIdGet`）。

**解决方案**:
*   **忽略**: 这是一个警告，不影响功能。
*   **优化**: 后端可以使用 `[ApiOperation]` 手动指定简洁的 ID (可选)。

## 2. TypeScript 报错: Module 'axios' has no exported member 'AxiosPromise'

**现象**:
生成的 `api.ts` 文件报错，提示找不到 `AxiosPromise`。

**原因**:
**依赖冲突**。项目安装了 `axios` v1.x（自带类型），但同时安装了旧版的 `@types/axios`，导致类型定义冲突。

**解决方案**:
在 `admin` 目录下执行卸载命令：
```bash
npm uninstall @types/axios
```
卸载后重启 VS Code 即可。

## 3. 为什么生成的代码返回 `AxiosResponse` 而不是直接的数据?

**现象**:
调用 API 后，数据在 `res.data` 里，而不是直接在 `res` 里。

**原因**:
生成的代码遵循 Axios 标准，返回完整的响应对象（包含 Header, Status 等）。

**注意**:
我们的 `client-factory.ts` 使用了 `returnRaw: true` 选项来配置 `http.js`，确保拦截器**不**自动解包数据，从而与生成的代码兼容。**切勿**直接使用 `new SysAppApi()`，必须使用 `createApi(SysAppApi)`。

## 4. 后端改了 DTO 字段名，前端报错了？

**现象**:
后端把 `Name` 改成了 `Title`，前端运行生成脚本后，引用 `Name` 的地方全红了。

**评价**:
**这正是我们想要的！**
报错发生在编译期（开发阶段），直接提示你修改前端代码，而不是等到上线后用户发现页面白屏。请根据报错修正前端字段引用。

## 5. Vue 文件中没有代码提示？

**原因**:
如果 `.vue` 文件使用的是 JS 模式，IDE 推断能力有限。

**建议**:
在 script 标签上加上 `lang="ts"`：
```vue
<script setup lang="ts">
// ...
</script>
```
这样能获得完美的类型推断和参数提示。
