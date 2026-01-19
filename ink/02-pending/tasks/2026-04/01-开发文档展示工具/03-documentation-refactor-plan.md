# 文档目录重构与 VitePress 适配方案 (执行中)

## 1. 核心目标
1.  **扁平化目录结构**：废除 `docs/05-organized` 深层嵌套，将文档提升至 `docs` 根目录下的语义化目录。(已完成)
2.  **适配 VitePress**：通过目录结构优化，使侧边栏和 URL 更加清晰。(已完成)
3.  **文件名英文标准化**：将中文文件名/目录名转换为英文（Kebab-case），同时通过 Frontmatter 保留中文标题用于侧边栏展示。(已初步执行)
4.  **项目重命名**：文档中心正式命名为 **Neat** (移除 "Template")。(已完成)

---

## 2. 目录结构映射 (已执行)

| 新目录 (docs/xxx) | 原目录 (docs/05-organized/xxx) | 说明 |
| :--- | :--- | :--- |
| **`standards`** | `01-dev-standards` | 开发规范、代码风格 |
| **`ops`** | `02-ops-manual` | 运维部署、Docker |
| **`architecture`** | `03-arch-design` | 架构设计、数据模型 |
| **`guide`** | `03-arch-design/infrastructure` | **关键变动**：基础设施文档独立为组件指南 |
| **`modules`** | `04-module-reference` | 业务模块详细设计 |
| **`changes`** | `refactor` / `migration` (分散在各处) | 变更日志、重构记录 |

> **执行记录**：
> - 使用 `inject-frontmatter.py` 脚本为所有 Markdown 文件注入了 `title` (提取自一级标题或文件名)。
> - 使用 `rename-files.py` 脚本将常用中文文件名/目录名转换为英文 (保留了 `index.md` 的中文标题)。

---

## 3. VitePress 配置调整 (`.vitepress/config.mjs`)

### 3.1 基础信息
- `title`: "Neat"
- `description`: "企业级全栈开发模版文档中心"
- **侧边栏逻辑升级**：
  - 优先读取 Frontmatter 中的 `title` 字段。
  - 其次读取文件的一级标题 (# Title)。
  - 最后回退到文件名。
  - 对于目录，自动查找目录下的 `index.md` 或 `readme.md` 读取标题，实现 "英文目录名 + 中文侧边栏展示"。

### 3.2 导航栏 (Nav)
```javascript
nav: [
  { text: '开发规范', link: '/standards/01-core-principles' },
  { text: '组件指南', link: '/guide/01-core-setup/01-program-refactoring' },
  { text: '架构设计', link: '/architecture/data-access/01-architecture/01-arch-optimization' },
  { text: '业务模块', link: '/modules/dataorg/readme' },
  { text: '运维手册', link: '/ops/readme' },
]
```

---

## 4. 后续优化建议 (Todo)

### 4.1 待办事项
1.  **图片引用修复 (Priority: High)**
    - 由于文件移动和重命名，文档内相对路径引用的图片 (`../images/xxx.png`) 可能已失效。
    - **方案**：编写脚本扫描失效链接，或统一将图片移动到 `public/images` 并使用绝对路径引用。

2.  **剩余中文文件名处理 (Priority: Medium)**
    - `rename-files.py` 仅处理了映射表中的文件，仍有部分文件/目录可能保留了中文名称。
    - **方案**：持续补充映射表，或采用拼音/翻译 API 进行全量转换。

3.  **内容清理 (Priority: Low)**
    - 文档内容中仍包含大量 "Template" 字样。
    - **方案**：批量替换为 "Neat"，并人工校对上下文。

> **已完成优化**：
> - **侧边栏排序**：已在 `config.mjs` 中实现基于 `order` 字段的排序逻辑 (Order -> Directory -> Title)。
> - **目录索引页**：已编写 `05-generate-index-files.py` 为所有目录生成 `index.md`，解决了嵌套目录（如 `00-architecture`）在侧边栏显示英文的问题，同时提供了模块导航页。


