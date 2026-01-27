# 源码目录整理与备份方案

## 1. 现状分析

目前工作区位于 `c:\Users\hongj\source`，主要包含以下核心目录：

*   **`srzx`**: 公司项目（当前工作重点）。
*   **`my-projects`**: 个人项目。
*   **`my-material`**: 学习资料（目前包含大量压缩包、文档、教程，层级较深）。
*   **`ext-projects`**: 开源/第三方项目。
*   **`repos`**: Visual Studio 默认生成的目录（通常包含杂乱的测试项目）。

## 2. 目录重构方案

为了使目录更加整洁、易于管理，建议采用以下结构标准。

### 2.1 目录职能划分

| 目录路径 | 建议职能 | 整理建议 |
| :--- | :--- | :--- |
| `\source\srzx` | **公司工作区** | 保持现状，严格按照公司项目组或产品线进行子文件夹分类。不要混入个人代码。 |
| `\source\my-projects` | **个人代码仓库** | 存放你自己写的、拥有版权的项目。建议按技术栈或项目类型分类（如 `Web`, `Tools`, `Learning`）。 |
| `\source\ext-projects` | **开源/第三方库** | 存放 `git clone` 下来的开源项目。**不要**在此处修改代码，仅作为阅读参考。 |
| `\source\my-material` | **知识库** | 存放电子书、PDF、笔记。**核心改动点：解压所有压缩包，按知识领域归档**。 |
| `\source\archive` | **归档区 (新增)** | 建立一个 `archive` 目录。将 `repos` 中那些不想删但又不再维护的旧代码移到这里。 |
| `\source\repos` | **待清理** | 建议清空此目录。将有用的移至 `my-projects`，无用的直接删除，防止 VS 默认路径堆积垃圾。 |

### 2.2 `my-material` (学习资料) 深度整理建议

根据目前的扫描结果，资料区比较杂乱。建议按**技术领域**而非“来源”进行重组：

*   **`\my-material\CS-Core`**: 计算机基础（操作系统、数据结构、算法、网络）。
*   **`\my-material\DotNet`**: C#, .NET Core, ASP.NET, WPF 相关资料。
*   **`\my-material\Frontend`**: Vue, React, JavaScript, CSS, HTML。
*   **`\my-material\English`**: 英语学习资料。
*   **`\my-material\Resources`**: 通用资源（面试题、综合教程）。

**操作原则**：
1.  **去压缩化**：逐步解压 `.zip`, `.rar` 文件，确认内容完整后，**删除压缩包**。压缩包无法被全文搜索，且占用重复空间。
2.  **统一笔记**：将零散的 `.txt` 笔记整合为 Markdown (`.md`) 文档，便于阅读和 Git 管理。

---

## 3. 备份与版本控制方案 (Gitee)

鉴于国内访问速度和稳定性，使用 **Gitee (码云)** 作为个人代码的云端备份是最佳选择。

### 3.1 备份策略

| 类别 | 存储策略 | 备份方式 |
| :--- | :--- | :--- |
| **个人项目** (`my-projects`) | **本地 + Gitee** | 每个独立项目都 `git init`，并关联到 Gitee 上的私有/公开仓库。 |
| **公司项目** (`srzx`) | **本地 + 公司仓库** | 严禁上传至个人 Gitee。依赖公司的 GitLab/SVN/DevOps 进行备份。 |
| **学习资料** (`my-material`) | **本地 + Gitee (私有)** | 建立一个名为 `knowledge-base` 的大仓库，管理所有文档。**注意：不要上传大文件（超过100MB的视频/安装包）**。 |
| **开源项目** (`ext-projects`) | **无需备份** | 随时可以从 GitHub/Gitee 重新 Clone，不需要自己备份。 |

### 3.2 告别“压缩包备份”

*   **痛点**：以前的习惯可能是“写完一个功能，打个包叫 `project_v1.zip`”。这会导致磁盘冗余，且无法对比差异。
*   **新习惯**：
    1.  每天工作结束，执行 `git add .` -> `git commit -m "完成xx功能"`。
    2.  执行 `git push` 同步到云端。
    3.  如果需要回溯历史，使用 Git 历史记录，而不是找旧压缩包。

---

## 4. 执行步骤 (Action Plan)

请按照以下顺序手动执行整理（无需写代码，手动移动文件即可）：

1.  **清理 `repos`**：检查 `c:\Users\hongj\source\repos`，保留有用的代码移动到 `my-projects`，剩下的全部删除。
2.  **建立 `archive`**：在 source 下建立 `archive` 文件夹，把 `my-projects` 里那些你“舍不得删但几年不看”的项目丢进去。
3.  **Gitee 初始化**：
    *   在 Gitee 上创建一个新的空仓库（例如 `my-learning-notes`）。
    *   在 `c:\Users\hongj\source\my-material` 目录下执行 `git init`。
    *   配置 `.gitignore` 文件（忽略 `.zip`, `.rar`, `.exe` 等大文件）。
    *   推送到 Gitee。
4.  **日常维护**：
    *   以后新建项目，直接在 `my-projects` 下创建，并第一时间初始化 Git。
    *   下载的资料，解压后放入 `my-material` 对应分类，并删除压缩包。
