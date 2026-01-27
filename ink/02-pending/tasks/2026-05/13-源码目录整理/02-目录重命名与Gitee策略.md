# 02-目录命名优化与Gitee管理策略

## 1. 核心问题复述

根据您的反馈，我们需要解决以下三个核心问题：
1.  **目录重命名建议**：现有的目录名（`srzx`, `my-projects`, `my-material`）不够理想，需要更专业、整洁的命名方案（包含1-2级结构）。
2.  **开源项目管理 (`ext-projects`)**：确认不需要将开源代码备份到个人仓库，而是维护一个清单（Git URL 列表）即可。
3.  **Gitee (码云) 策略**：后续将个人项目和资料上传至 Gitee，需要了解 Gitee 的容量限制（仓库大小、单文件限制），以及如何进行“分组”管理。

---

## 2. 解决方案

### 2.1 目录重命名建议 (Naming Convention)

为了让目录看起来更专业且易于输入（简短），我为您提供三套命名风格方案。

#### 方案 A：经典简短风 (推荐)
*特点：全小写，输入快，Unix 风格，也是目前最主流的开发者习惯。*

```text
C:\Users\hongj\source\
├── work/                 # (原 srzx) 公司项目
│   ├── product-line-a/
│   └── legacy/
├── lab/                  # (原 my-projects) 个人实验室/项目
│   ├── web/
│   ├── tools/
│   └── playground/       # 随手写的测试代码
├── wiki/                 # (原 my-material) 知识库/资料
│   ├── cs-basics/        # 计算机基础
│   ├── dotnet/
│   └── frontend/
└── refs/                 # (原 ext-projects) 参考/开源引用
    └── opensource-list.md # 仅存放清单文件
```

```

**建议**：我个人强烈推荐 **方案 A (work, lab, wiki, refs)**。`lab` 比 `project` 更有一种“探索与实验”的感觉，`wiki` 比 `material` 更强调“知识体系”，`refs` 明确了它是“引用”而非源码。

---


### 2.2 开源项目管理方案

**结论**：您的思路非常正确。**不要把 GitHub 上的开源项目下载后上传到自己的 Gitee**，这既浪费空间又难以保持更新。

**执行方案**：
在 `refs` (原 `ext-projects`) 目录下，只保留一个 Markdown 文件，例如 `README.md` 或 `awesome-list.md`。

**文件内容示例 (`refs/awesome-list.md`)**：

```markdown
# 常用开源项目清单

## .NET Core
- [ABP Framework](https://github.com/abpframework/abp) - 也就是我们公司用的框架参考
- [FreeSql](https://github.com/dotnetcore/FreeSql) - ORM 框架

## 前端
- [Vue Element Admin](https://github.com/PanJiaChen/vue-element-admin) - 后台管理模板

## 待研究
- [Electron](https://github.com/electron/electron) - 以后想学桌面端开发用
```

**操作建议**：
如果某个开源项目你确实需要**深度修改**或**担心它被作者删除**，那么请使用 Gitee 的 **“导入仓库” (Import)** 功能，直接将 GitHub 仓库镜像一份到你的 Gitee 账号下，而不是下载到本地再上传。

---

### 2.3 Gitee (码云) 限制与分组策略

#### (1) Gitee 免费版限制 (截至 2025 年标准)

*   **单仓库大小限制**：**500 MB** (推荐保持在 300MB 以内，Git 仓库过大性能会急剧下降)。
*   **单文件大小限制**：**50 MB** (超过 50MB 无法上传，超过 100MB 必须使用 LFS 且可能收费)。
*   **私有仓库数量**：无限制。
*   **协作人数**：5人 (个人使用足够)。

**关键提醒**：对于 `wiki` (资料) 目录，**严禁上传** `.zip`, `.rar`, `.exe`, `.mp4`, `.pdf` (超大) 等文件。
*   **代码/文本/Markdown**：放心传。
*   **PDF/图片**：如果总大小很大，建议存网盘（百度网盘/阿里云盘），在 Markdown 里留链接。如果只是几十兆的图片/文档，可以传。

#### (2) 如何“分组”管理？

Gitee 个人版默认是扁平的（所有仓库都在 `gitee.com/yourname/xxx` 下）。为了方便查找，有两种策略：

**策略一：使用“组织” (Organization) 进行物理分组 (推荐)**
Gitee 允许个人创建免费的“组织”。你可以创建两个组织来区分：
1.  **Organization: `hongj-code`** -> 存放所有代码项目 (对应 `lab` 目录)。
    *   仓库: `hongj-code/web-tools`
    *   仓库: `hongj-code/my-app`
2.  **Organization: `hongj-notes`** -> 存放所有资料 (对应 `wiki` 目录)。
    *   仓库: `hongj-notes/cs-basics`
    *   仓库: `hongj-notes/frontend-mastery`

**策略二：使用“前缀”命名法 (单账号模式)**
如果不创建组织，可以通过统一的命名规范来排序：
*   `study-dotnet-core`
*   `study-frontend-vue`
*   `project-crm-system`
*   `project-todo-list`

**策略三：单体仓库 (Monorepo)**
对于**资料 (`wiki`)**，我建议**只建一个大仓库**（例如叫 `knowledge-base`），然后在里面建文件夹分类。因为资料通常需要全文搜索，拆成几十个仓库反而不方便找。
*   Gitee 仓库: `hongj-knowledge`
    *   `/DotNet/`
    *   `/Frontend/`
    *   `/CS-Base/`

**综合建议**：
1.  **代码 (`lab`)**：每个项目**独立仓库**（因为语言、依赖不同）。
2.  **资料 (`wiki`)**：使用**一个大仓库 (`knowledge-base`)**，内部文件夹分类。这样最不容易超限（文本文件占空间很小），也最方便管理。
