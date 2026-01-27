# Wiki 知识库目录重构建议

## 1. 现状诊断

目前 `c:\Users\hongj\source\wiki` 目录下的结构混合了“按技术栈分类”和“按来源分类”两种逻辑，导致查找困难：

*   **技术栈分类**：`backend` (后端), `frontend` (前端), `english` (英语)
*   **来源分类**：`dotnet-train` (培训班资料), `cs-docs` (大学课程资料)
*   **内容重叠**：
    *   `.NET` 相关内容同时出现在 `backend/dotnet` 和 `dotnet-train` 中。
    *   `计算机基础` 内容分散在 `cs-docs` 和 `backend/os`, `backend/network` 中。

## 2. 重命名与重组方案

建议采用 **“完全基于知识领域”** 的分类方式，打破“来源”的界限。

### 建议目录树结构

```text
wiki/
├── 00-Inbox/                 # [新增] 收集箱
│   └── (临时存放未整理的下载文件)
│
├── 01-CS-Core/               # [重组] 计算机核心基础 (原 cs-docs + backend基础部分)
│   ├── OS/                   # 操作系统 (合并 backend/os 和 cs-docs/操作系统)
│   ├── Network/              # 网络 (合并 backend/network 和 cs-docs/计算机网络)
│   ├── Algorithms/           # 数据结构与算法
│   └── Software-Eng/         # 软件工程 (原 cs-docs/软件工程)
│
├── 02-Backend/               # [重组] 后端技术体系
│   ├── DotNet/               # .NET 核心区 (合并 dotnet-train 和 backend/dotnet)
│   │   ├── 01-Basics/        # 语法基础 (原 dotnet-train/基础班)
│   │   ├── 02-Web/           # ASP.NET Core, MVC, WebAPI
│   │   ├── 03-Advanced/      # 微服务, 性能优化
│   │   └── Project-Demos/    # 练手项目 (原 dotnet-train/图书商城等)
│   ├── Database/             # 数据库 (SQL Server, MySQL)
│   ├── Architecture/         # 架构设计 (设计模式, 微服务)
│   └── Java/                 # (原 backend/programming/java)
│
├── 03-Frontend/              # [优化] 前端技术体系 (原 frontend)
│   ├── HTML-CSS/             # (原 10.h5c3)
│   ├── JavaScript/           # (原 04-javascript, 14.nodejs)
│   ├── Vue/                  # (原 15.vuejs, 03.组件/vue)
│   ├── React/                # (原 16.react)
│   └── Projects/             # (原 21.我的作品)
│
├── 04-English/               # [保持] 英语学习 (原 english)
│
└── 99-Archive/               # [新增] 归档区
    └── Old-Train-Videos/     # 那些看过的、不再需要的旧视频资料
```

## 3. 具体执行映射表 (Migration Map)

请参考下表将现有文件夹移动/重命名到新位置：

| 原路径 (Old) | 建议新路径 (New) | 说明 |
| :--- | :--- | :--- |
| `cs-docs` | `01-CS-Core` | 计算机科班基础 |
| `backend\os` | `01-CS-Core\OS` | 合并操作系统资料 |
| `backend\network` | `01-CS-Core\Network` | 合并网络资料 |
| `dotnet-train` | `02-Backend\DotNet\Train-Legacy` | 培训班旧资料建议作为一个子集放入 DotNet |
| `backend\dotnet` | `02-Backend\DotNet\Docs` | 较新的 .NET 文档 |
| `backend\micro-service`| `02-Backend\Architecture` | 架构相关 |
| `backend\design-pattern`| `02-Backend\Architecture` | 架构相关 |
| `frontend` | `03-Frontend` | 保持名字，内部按技术重组 |
| `english` | `04-English` | 保持 |

## 4. 关键操作建议

1.  **合并 DotNet 资料**：这是最乱的一块。建议先建立 `02-Backend\DotNet`，然后把 `dotnet-train` 整个移动进去作为 `Old-Train-Materials`，把 `backend\dotnet` 里的移动出来作为 `Notes`。
2.  **清理 Frontend**：目前的 `frontend` 目录下有编号（如 `07.php后台开发`）。建议把 `php` 移到 `02-Backend\PHP` (如果还需要的话) 或者 `99-Archive`，因为它不属于前端。
3.  **使用 Git**：在执行大规模移动前，请确保 `wiki` 目录已经 `git init` 并提交了一次。这样如果移动错了，可以随时 `git checkout .` 恢复。

## 5. 关于 `refs` 目录的说明

您之前询问的开源项目文档，已为您创建在：
`c:\Users\hongj\source\refs\README.md`

**为什么不放在 `wiki` 里？**
*   `refs` 代表**外部引用**，是别人的代码。
*   `wiki` 代表**内部知识**，是你的笔记和总结。
*   将两者分开，有助于你区分“我在学什么（Wiki）”和“我在用什么（Refs）”。
