# 业务模块回归与错误修复方案 (Business Modules Recovery)

## 1. 问题背景
用户反馈 `modules` (业务模块) 目录因“报错太多”被移出。这通常是由于：
1.  **MD 语法错误**: 包含了 Vue 编译器无法解析的内容（如未转义的 `{{ }}` 插值，或不规范的 HTML 标签）。
2.  **死链接**: 引用了不存在的图片或文件。
3.  **Front Matter 缺失**: 导致构建脚本解析失败。

## 2. 回归策略 (分步实施)

### 步骤 1: 建立隔离区
在 `clients/docs/modules` 下新建目录，不要一次性把所有旧文档放回来。
- 创建 `modules/index.md` 作为入口。

### 步骤 2: 单模块清洗与迁回
以 `DataOrg` 为例：
1.  **复制**: 将 `DataOrg` 文档复制回 `modules/data-org/`。
2.  **Lint 扫描**: 运行 VitePress 开发服务 (`pnpm dev`)。
3.  **修复报错**:
    - **Vue 插值**: 将文档中出现的 `{{ value }}` 改为代码块，或转义为 `\{\{ value \}\}`。
    - **HTML 标签**: 如果文档包含 `<Content>` 等类似组件名的文本，需用反引号包裹：`` `<Content>` ``。
    - **特殊字符**: 检查未闭合的 `<` 或 `>`。
4.  **验证**: 确认页面可渲染后，再迁移下一个模块。

## 3. 错误预防机制
为了避免未来再次出现“报错导致整个项目挂掉”的情况：

### 3.1 配置忽略
在 `.vitepress/config.mjs` 中，可以配置 `srcExclude` 临时排除某些未修复的目录：

```javascript
export default defineConfig({
  srcExclude: ['**/README.md', '**/TODO.md', 'modules/broken-module/**'],
  // ...
})
```

### 3.2 严格构建流程
在 CI/CD 中，`pnpm build` 失败应阻断合并。这迫使开发者在提交文档前必须解决语法错误。

## 4. 目录结构建议
```
modules/
  index.md           # 业务模块总览
  identity/          # 身份认证模块
    index.md
    login-flow.md
  data-org/          # 数据组织模块
    index.md
    permission.md
```
所有目录名保持 `kebab-case`。
