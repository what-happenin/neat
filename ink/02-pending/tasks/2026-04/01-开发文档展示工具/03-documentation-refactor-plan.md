# 文档目录重构与 VitePress 适配方案

## 1. 背景与目标

当前 `docs/05-organized` 目录虽然结构清晰，但层级较深，且包含了大量“过程性文档”（如重构方案、临时记录）与“永久性文档”（如开发规范、运维手册）混合的情况。

为了适配 VitePress 的展示逻辑，使文档中心更加**产品化**、**对开发者友好**，建议对目录结构进行语义化重构。

**核心目标：**
1.  **扁平化与语义化**：缩短 URL 路径，使用标准的英文目录名（有利于 SEO 和链接分享）。
2.  **区分“规范”与“记录”**：将长期有效的参考文档与一次性的重构/设计记录分离。
3.  **组件化文档**：将基础设施（Infrastructure）文档转化为“功能组件手册”，方便开发者查阅“怎么用”。

---

## 2. 建议的新目录结构

建议将 `docs` 根目录下的内容重新组织，直接作为 VitePress 的顶级入口，废除 `05-organized` 这一中间层级。

### 2.1 顶层导航规划 (Top Level)

| 新目录名 | 原目录来源 | 说明 | 对应 URL |
| :--- | :--- | :--- | :--- |
| **`standards`** | `01-dev-standards` | 开发规范、代码风格、Git 流程 | `/standards/` |
| **`guide`** | `03-arch-design/infrastructure` | **核心组件使用指南** (日志、缓存、鉴权等) | `/guide/` |
| **`architecture`** | `03-arch-design` (部分) | 系统整体架构、数据库设计、设计原则 | `/architecture/` |
| **`modules`** | `04-module-reference` | 业务模块详细设计 (Identity, DataOrg) | `/modules/` |
| **`ops`** | `02-ops-manual` | 运维部署、Docker、阿里云配置 | `/ops/` |
| **`changes`** | `refactor` / `migration` | 变更日志、重构记录、迁移指南 | `/changes/` |

---

### 2.2 详细目录映射方案

#### 📂 1. 开发规范 (Standards)
> 存放所有开发者必须遵守的规则。

```text
docs/standards/
├── index.md                   # 规范总览
├── core-principles.md         # 01-项目核心开发原则
├── coding-style.md            # 02-代码开发规范
├── api-design.md             # 02-API接口开发规范
├── git-workflow.md            # 02-git-workflow-guide
├── directory-structure.md     # 07-工程目录结构与脚本规范
└── documentation.md           # 08-项目文档管理规范
```

#### 📂 2. 组件指南 (Guide) - **核心变动**
> 将 `infrastructure` 下的文档提取出来，这部分是开发者查阅频率最高的。

```text
docs/guide/
├── index.md
├── basic/
│   ├── configuration.md       # 15-configuration
│   ├── exception-handling.md  # 10-exception-handling
│   └── logging.md             # 07-logging (NLog/Serilog)
├── storage/
│   ├── database.md            # data-access/02-数据访问层开发文档
│   └── file-storage.md        # 08-file-storage (OSS)
├── security/
│   ├── authentication.md      # identity/01-authentication
│   └── data-permission.md     # data-access/02-data-permission
└── integration/
    ├── task-scheduling.md     # 02-task-scheduling (Hangfire)
    ├── caching.md             # 12-caching
    └── ai-service.md          # 14-ai-integration
```

#### 📂 3. 运维手册 (Ops)
> 保持原有结构，但简化目录名。

```text
docs/ops/
├── deployment/                # 原 01-deployment
│   ├── docker.md
│   └── cicd.md
├── troubleshooting/           # 原 03-troubleshooting
└── references/                # 原 02-hub-https 等
```

#### 📂 4. 架构与设计 (Architecture)
> 存放高层设计文档，非日常开发查阅，而是理解系统时阅读。

```text
docs/architecture/
├── system-overview.md         # 系统整体架构图
├── database-design.md         # 数据模型设计
├── multi-tenant.md            # 多租户/多库设计
└── refactor-plans/            # 存放那些“优化方案”、“重构技术方案”等设计文档
```

#### 📂 5. 业务模块 (Modules)
> 按业务领域划分。

```text
docs/modules/
├── identity/                  # 身份认证模块业务逻辑
├── data-org/                  # 数据组织模块
└── learning/                  # 学习模块
```

---

## 3. VitePress 配置优化建议

### 3.1 侧边栏 (Sidebar) 自动化策略

为了避免维护庞大的 `config.mjs`，建议配合新的目录结构，采用**Frontmatter + 自动扫描**的方式。

在每个 Markdown 文件的头部添加元数据：

```markdown
---
title: 项目核心开发原则
order: 10
group: 基础规范
---
```

然后优化 `config.mjs` 中的 `getSidebarItems` 函数，使其：
1.  读取 Markdown 文件的 `frontmatter.order` 进行排序。
2.  读取 `frontmatter.group` 进行二级分组（可选）。
3.  读取 `frontmatter.title` 作为侧边栏显示的文本（解决文件名是英文显示需为中文的问题）。

### 3.2 首页 (Home) 设计

修改 `docs/index.md`，设计一个导航清晰的着陆页：

```markdown
---
layout: home

hero:
  name: Neat Template
  text: 全栈开发模版
  tagline: 基于 .NET 8 + Vue 3 的企业级开发脚手架
  actions:
    - theme: brand
      text: 快速开始
      link: /guide/getting-started
    - theme: alt
      text: 开发规范
      link: /standards/core-principles

features:
  - title: 开发规范
    details: 统一的代码风格与协作流程，降低维护成本。
    link: /standards/
  - title: 组件指南
    details: 开箱即用的基础设施组件：日志、缓存、OSS、AI集成。
    link: /guide/
  - title: 运维部署
    details: Docker 容器化部署与 CI/CD 流水线支持。
    link: /ops/
---
```

---

## 4. 迁移实施步骤

1.  **备份**：提交当前所有文档变更到 Git。
2.  **建立新目录**：在 `docs` 下创建 `standards`, `guide`, `ops` 等新目录。
3.  **移动与重命名**：
    *   将 `05-organized` 下的文件按上述规划移动到新目录。
    *   **建议**：顺便将文件名改为英文（Kebab-case），如 `01-项目核心开发原则.md` -> `core-principles.md`。保留中文文件名也可以，但在 URL 中会编码，不够美观。
4.  **修复图片引用**：由于文件位置移动，Markdown 中的图片相对路径 `![](../images/xxx.png)` 会失效。
    *   *解决方案*：将所有图片统一移动到 `docs/public/images`，并使用绝对路径 `/images/xxx.png` 引用。
5.  **更新 VitePress 配置**：更新 `nav` 和 `sidebar` 配置以匹配新结构。
6.  **批量替换链接**：使用全局搜索替换，修复文档间的相互引用链接。

## 5. 待确认项

*   **是否接受英文文件名？** (推荐：是。利于 URL 分享和输入)
*   **重构记录是否保留在主文档库？** (建议：移入 `changes/` 或 `archive/` 目录，不作为主要导航入口)
