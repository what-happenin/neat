# 前端架构统一与效率提升方案 (Frontend Unification & Efficiency Plan)

> **背景**: 独立开发者维护 `admin` (Vue 3 + Vite) 和 `web` (Nuxt 3) 双端项目，后端为 .NET (`server`)。
> **痛点**: 目录割裂，重复造轮子 (API/Utils)，维护成本高。
> **目标**: 在不引入过度复杂度的前提下，通过**Monorepo (单体仓库)** 架构实现代码复用与开发提效。

---

## 1. 核心问题诊断

目前项目处于 "多仓库并存 (Multi-Repo)" 的物理形态，虽然在一个文件夹下，但逻辑上是完全隔离的。

| 维度 | 现状 | 问题 |
| :--- | :--- | :--- |
| **API 管理** | Admin 有代码生成，Web 手写 | 接口变动需修改两处，容易遗漏，类型不统一。 |
| **工具库** | `utils/common.js` 散落在两端 | 日期格式化、正则校验等逻辑重复维护，Bug 需修两次。 |
| **依赖管理** | `node_modules` 独立 | 磁盘占用大，升级依赖需分别操作 (如 Element Plus 版本不一致可能导致体验差异)。 |
| **开发体验** | 需分别启动不同终端 | 无法一键启动整个全栈环境。 |

---

## 2. 架构重构方案：轻量级 Monorepo

针对独立开发者，**强烈推荐** 采用 **pnpm workspace** 进行目录重组。这是目前前端界最标准、最低成本的方案。

### 2.1 推荐目录结构

我们将现有的平铺结构，调整为标准的 Monorepo 结构：

```text
neat/
├── apps/                  # [应用层] 具体业务入口
│   ├── admin/             # (原 admin 目录) 管理后台
│   └── web/               # (原 web 目录) C端门户 (Nuxt)
├── packages/              # [共享层] 抽离通用逻辑
│   ├── shared/            # 通用工具 (utils, constants, validators)
│   ├── types/             # 通用类型定义 (User, Enum, API Response)
│   └── api/               # (可选) 统一生成的 API SDK
├── server/                # [后端层] .NET API (保持不变)
├── package.json           # 根配置 (定义 workspace)
├── pnpm-workspace.yaml    # workspace 配置文件
└── .npmrc                 # 依赖配置
```

### 2.2 为什么这么做？ (收益分析)

1.  **代码复用 (DRY)**:
    *   将 `isMobile`, `formatDate`, `validatePhone` 等放入 `packages/shared`。
    *   `admin` 和 `web` 通过 `import { formatDate } from '@neat/shared'` 调用。
    *   **收益**: 改一个 Bug，两端同时生效。

2.  **统一 API 层**:
    *   利用 `openapi-generator` 生成一个 `@neat/api` 包。
    *   **收益**: 后端修改接口 -> 运行生成脚本 -> Admin 和 Web 同时获得最新的 TypeScript 类型提示。彻底消除 "接口改了前端报错" 的隐患。

3.  **依赖去重**:
    *   `pnpm` 会将 Vue, Element Plus 等共有依赖提升到根目录缓存。
    *   **收益**: 磁盘占用减少 40%以上，安装速度飞快。

---

## 3. 落地实施步骤 (Action Plan)

不需要一次性全部重构，建议按以下阶段进行：

### 第一阶段：目录归位与 Workspace 初始化 (1小时)

1.  **移动目录**:
    *   新建 `apps` 文件夹。
    *   将 `admin` 和 `web` 移动到 `apps/` 下。
2.  **配置 Workspace**:
    *   根目录新建 `pnpm-workspace.yaml`:
        ```yaml
        packages:
          - 'apps/*'
          - 'packages/*'
        ```
    *   根目录 `package.json`:
        ```json
        {
          "name": "neat-monorepo",
          "private": true,
          "scripts": {
            "dev": "pnpm -r --parallel run dev",
            "build": "pnpm -r run build"
          }
        }
        ```
3.  **效果**: 在根目录运行 `npm run dev`，可以同时启动 Admin 和 Web。

### 第二阶段：抽取通用工具 (2小时)

1.  **创建 Shared 包**:
    *   新建 `packages/shared`，初始化 `package.json` (name: `@neat/shared`)。
    *   将 `web/utils/common.js` 和 `admin/src/utils/common.js` 对比，合并到 `packages/shared/index.ts`。
2.  **引用 Shared 包**:
    *   在 `apps/web/package.json` 中添加 `"@neat/shared": "workspace:*"`。
    *   代码中替换引用: `import { xxx } from '@neat/shared'`.

### 第三阶段：统一 API 生成 (核心提效)

这是对开发效率提升最大的环节。

1.  **策略**:
    *   鉴于 Nuxt (SSR) 和 Vue (SPA) 对请求库的封装不同 (Nuxt 用 `$fetch`, Vue 用 `axios`)，完全共用 API SDK 可能有适配成本。
    *   **折中方案 (推荐)**: 共享 **类型定义 (Types)**，但在各自项目内生成 **请求代码**。
2.  **执行**:
    *   在 `server` 端确保 Swagger 文档完善。
    *   在 `apps/web` 中配置 `openapi-generator` (参考 `admin` 的配置)，确保两端都通过脚本生成接口。

---

## 4. 对 Server 目录及 Docs 目录的建议

### 4.1 Server 目录
`server` 目录是 .NET 项目，与前端 Node.js 生态不同，**不建议** 强行并入前端的 Monorepo 构建流程。

*   **保持独立**: 留在根目录 `neat/server` 是完全正确的。
*   **关联方式**:
    *   **接口契约**: 通过 Swagger (OpenAPI) 与前端连接。前端的 `gen:api` 脚本直接读取后端运行时的 `swagger.json`。
    *   **静态资源**: 如果涉及上传文件，确保开发环境的静态资源路径配置正确（在前端 `.env` 中配置 `VITE_API_BASE_URL`）。

### 4.2 Docs 目录 (推荐移动)
您提到的 `docs` (VitePress) 也是基于 Vue/Vite 的前端项目。

*   **建议**: 移动到 `apps/docs`。
*   **收益**:
    *   **依赖共享**: VitePress 依赖的 Vue/Vite 版本可以与 admin/web 复用，减少磁盘占用。
    *   **一键启动**: 可以通过 `pnpm dev` 同时启动文档和应用，方便开发时查阅。
    *   **统一规范**: 纳入 Monorepo 管理后，可以共享代码风格配置 (ESLint/Prettier)。

## 5. 总结

对于您目前的情况，**不需要** 引入 Nx 或 TurboRepo 等复杂工具。

**只需做三件事：**
1.  **物理移动**: 改成 `apps/web` + `apps/admin` 结构。
2.  **逻辑连接**: 使用 `pnpm workspace` 管理依赖。
3.  **代码共享**: 新建 `packages/shared` 存放公共 Utils 和 Types。

这将为您节省 30% 以上的重复编码时间，并让项目结构看起来专业且易于维护。

## 6. 实施进度更新 (Implementation Status)

### 2026-05-xx 实施完成
1.  **目录重构完成**:
    - `web`, `admin`, `docs` 已移动到 `apps/` 目录下。
    - `server` 保持在根目录。
    - 根目录已清理，只保留 Monorepo 配置文件和 `server`。

2.  **Workspace 配置完成**:
    - `package.json` 和 `pnpm-workspace.yaml` 已配置。
    - `pnpm install` 运行成功，所有依赖已安装。

3.  **VS Code 统一配置**:
    - `.vscode/settings.json` 已更新，支持 Monorepo 模式下的 ESLint。
    - `.vscode/launch.json` 已更新，支持调试 `apps/web` 和 `apps/admin`。
    - `.vscode/extensions.json` 已创建，推荐必装插件。

4.  **项目启动验证**:
    - 运行 `pnpm dev` 可同时启动三个项目：
        - Admin: `http://localhost:5173`
        - Web: `http://localhost:3000`
        - Docs: `http://localhost:5184`

### 下一步建议 (Next Steps)

为了避免一次性变动过大导致系统不稳定，建议分两步走：

#### Phase 4: 深度代码共享与标准化 (进行中)

**4.1 更多工具类迁移 (Priority: High) [Completed]**
- **目标**: 将 `admin` 中通用的正则校验 (`validator.js`) 和树形结构处理 (`tree.js`) 下沉到 `shared` 包。
- **状态**: 2026-01-24 已完成
- **执行结果**:
    1.  `packages/shared` 新增 `validator.ts` 和 `tree.ts`，并包含完整 TypeScript 类型定义。
    2.  `apps/admin` 已移除本地 `utils/validator.js` 和 `utils/tree.js`，改为引用 `@neat/shared`。
    3.  `packages/shared/index.ts` 已导出新模块。

**4.2 统一 ESLint 配置 (Priority: Medium)**
- **目标**: 在根目录建立统一的 ESLint 规范，所有子项目继承。
- **原因**: 目前 `admin` 用 Antfu 配置，`web` 用 Nuxt 默认，风格不统一。
- **执行**:
    1.  在根目录安装 `@antfu/eslint-config`。
    2.  创建根目录 `eslint.config.js`。
    3.  清理子项目的 eslint 依赖。
