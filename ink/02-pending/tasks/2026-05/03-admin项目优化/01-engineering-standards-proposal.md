# 前端工程化实施方案文档

**版本**: 1.0
**日期**: 2026-05-20
**目标**: 为 `dtcms-admin` 项目建立标准化的代码规范、格式化工具及提交检查机制，杜绝“裸奔”开发。

## 1. 背景与痛点

目前项目缺乏统一的工程化配置，存在以下问题：
*   **代码风格不统一**: 不同的开发者使用不同的编辑器配置，导致代码中混杂着 Tab/空格、单引号/双引号、分号/无分号等差异，Git Diff 充满噪音。
*   **低级错误未拦截**: 未使用的变量、错误的引用等逻辑错误只能在运行时发现。
*   **协作效率低**: Code Review 浪费大量时间在纠正格式问题上，而非关注业务逻辑。

## 2. 技术选型

本方案采用 Vue 社区主流的“**单体化配置 (One-Stop Configuration)**”策略，以减少维护成本。

| 工具 | 用途 | 选型建议 |
| :--- | :--- | :--- |
| **ESLint** | 代码质量检查 (逻辑错误) | `@antfu/eslint-config` (零配置，支持 Vue/TS/Json) |
| **Prettier** | 代码格式化 (美观) | 集成在 ESLint 中 (无需单独配置) |
| **Husky** | Git Hooks 管理 | `husky` v9 |
| **Lint-Staged** | 增量检查 | `lint-staged` |
| **VS Code** | 编辑器集成 | 推荐工作区配置 |

## 3. 详细实施步骤

### 3.1. 安装依赖

在项目根目录 (`admin/`) 执行以下命令：

```bash
# 1. 安装 ESLint 及核心配置 (使用 antfu 配置，它集成了 Prettier 的功能)
npm install -D eslint @antfu/eslint-config

# 2. 安装 Husky 和 Lint-Staged
npm install -D husky lint-staged
```

### 3.2. 配置 ESLint

在项目根目录创建 `eslint.config.js` (ESM 格式)：

```javascript
// eslint.config.js
import antfu from '@antfu/eslint-config'

export default antfu({
  // 启用 Vue 支持
  vue: true,
  // 启用 TypeScript 支持
  typescript: true,
  
  // 覆盖规则 (根据团队习惯调整)
  rules: {
    'no-console': 'off', // 允许 console
    'vue/max-attributes-per-line': ['error', {
      singleline: { max: 5 },
      multiline: { max: 1 }
    }],
  },
  
  // 忽略文件
  ignores: [
    'public',
    'dist',
    'src/api/generated', // 忽略生成的代码
  ]
})
```

同时修改 `package.json`，添加脚本：

```json
"scripts": {
  "lint": "eslint .",
  "lint:fix": "eslint . --fix"
}
```

### 3.3. 配置 Git Hooks (Husky + Lint-Staged)

初始化 Husky：

```bash
npx husky init
```
这将创建一个 `.husky` 目录，并修改 `package.json` 中的 `prepare` 脚本。

修改 `.husky/pre-commit` 文件，内容如下：

```bash
npx lint-staged
```

在 `package.json` 中添加 `lint-staged` 配置：

```json
"lint-staged": {
  "*.{js,ts,vue,json,md}": [
    "eslint --fix"
  ]
}
```

### 3.4. 统一编辑器配置 (.editorconfig)

在根目录创建 `.editorconfig`：

```ini
root = true

[*]
charset = utf-8
indent_style = space
indent_size = 2
end_of_line = lf
insert_final_newline = true
trim_trailing_whitespace = true

[*.md]
insert_final_newline = false
trim_trailing_whitespace = false
```

### 3.5. VS Code 工作区设置

创建 `.vscode/settings.json`，强制团队使用统一的自动保存行为：

```json
{
  "editor.formatOnSave": false, // 关闭默认格式化，交给 ESLint
  "editor.codeActionsOnSave": {
    "source.fixAll.eslint": "explicit",
    "source.organizeImports": "never"
  },
  "eslint.validate": [
    "javascript",
    "javascriptreact",
    "typescript",
    "typescriptreact",
    "vue",
    "html",
    "markdown",
    "json",
    "jsonc",
    "yaml"
  ],
  // 禁用 Prettier 插件，防止冲突（因为 @antfu/eslint-config 已经处理了格式化）
  "prettier.enable": false
}
```

## 4. 迁移现有代码 (Fixing Legacy Code)

由于项目已有大量代码，直接开启 Lint 可能会爆出数千个错误。建议采取以下策略：

1.  **一键修复**: 运行 `npm run lint:fix`，这通常能解决 80% 的格式问题。
2.  **忽略生成的代码**: 确保 `src/api/generated` 被加入 `ignores` 列表。
3.  **大赦天下 (可选)**: 如果错误太多无法一次修完，可以先建立一个 `.eslintignore` (或在 config 中配置)，只对新文件生效，然后逐步缩减忽略列表。

## 5. 预期成果

实施完毕后，团队将获得：
1.  **提交即规范**: 任何不符合规范的代码都无法 commit，直接被 Husky 拦截。
2.  **保存即修复**: 在 VS Code 中按 Ctrl+S，代码自动格式化，无需手动调整缩进。
3.  **零争论**: 所有的格式问题由工具决定，不再需要在 Code Review 中讨论。
