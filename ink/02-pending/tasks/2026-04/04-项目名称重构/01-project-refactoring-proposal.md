# 项目重构与命名规范方案 (Refactoring Proposal)

> **当前状态**: 待执行 (Ready to Execute)
> **目标**: 优化项目目录与命名空间，采用更清晰的领域驱动设计 (DDD) 风格命名，消除“根命名空间”以支持多项目无缝迁移。
> **原则**:
> 1.  **无根命名空间**: 移除 `Neat.` 前缀，直接使用通用层级名称（如 `Core`, `Domain`），方便代码库在不同项目间直接复制复用。
> 2.  **保留原有依赖**: 保持现有项目的物理依赖关系，仅进行名称映射，避免大规模代码重构带来的风险。
> 3.  **专业化命名**: 采用 `Domain`, `Contracts`, `DataAccess` 等标准架构术语。
> 4.  **逻辑分组**: 使用 Visual Studio 解决方案文件夹 (Solution Folders) 进行逻辑归类。

---

## 一、 重构映射表 (Refactoring Mapping)

建议将现有的项目结构重映射为以下 6+1 个核心模块：

| 原目录 (Old) | 新目录/项目名 (New) | Namespace | 职责说明 | 依赖关系 (向下依赖) |
| :--- | :--- | :--- | :--- | :--- |
| `Common` | **Core** | `Core` | **基础设施核心**: 扩展方法、工具类 (Utils)、枚举、常量、通用异常。**禁止引用任何业务语义 (User/Order/Exam等)**。 | 无依赖 |
| `Model` | **Domain** | `Domain` | **领域层**: 包含实体 (Entities)、值对象、核心 DTOs。系统的核心数据定义。(*DTOs 暂放此处作为过渡方案*) | 依赖 `Core` |
| `IService` | **Contracts** | `Contracts` | **契约层**: 包含应用服务接口 (Interfaces)、行为定义。 | 依赖 `Domain` |
| `DBFactory` | **DataAccess** | `DataAccess` | **数据访问层**: 包含 EF Core 上下文 (DbContext)、Migrations、仓储实现。 | 依赖 `Domain` |
| `Service` | **Services** | `Services` | **服务层**: 业务逻辑主要实现层。部分查询逻辑可使用扩展方法。 | 依赖 `Contracts`, `DataAccess` |
| `API` | **Web** | `Web` | **表现层**: ASP.NET Core Controllers, Filters, Program.cs。负责请求与响应处理。 | 依赖 `Services` |
| *(New)* | **Background** | `Background` | **作业层**: 定时任务 (Quartz/Hangfire)、Worker Services、后台宿主。 | 依赖 `Contracts`, `Services` (禁止直接依赖 `DataAccess`) |

> **命名空间说明**: 
> *   所有文件直接以层级名为根，例如 `namespace Domain.Entities;` 或 `namespace Web.Controllers;`。
> *   `Core` 替代了原来的 `Common`，作为整个架构的最底层基石。

---

## 二、 架构依赖视图 (Dependency View)

```mermaid
graph BT
    Core(Core / Common)
    Domain(Domain / Model) --> Core
    Contracts(Contracts / IService) --> Domain
    DataAccess(DataAccess / DBFactory) --> Domain
    Services(Services / Service) --> Contracts
    Services --> DataAccess
    Web(Web / API) --> Services
    Background(Background) --> Contracts
    Background --> Services
```

**层级流向**:
`Core` (基石) 
↑ 
`Domain` (数据/模型) 
↑ 
`Contracts` (接口/契约) 
↑ 
`Services` (实现/业务) 
↑ 
`Web` / `Background` (入口)

---

## 三、 解决方案结构 (Solution Structure)

在 Visual Studio 中，建议使用以下解决方案文件夹结构：

*   **01-Foundation**
    *   `Core` (原 Common)
    *   `Domain` (原 Model)
    *   `DataAccess` (原 DBFactory)
*   **02-Application**
    *   `Services` (原 Service)
    *   `Contracts` (原 IService)
*   **03-Presentation**
    *   `Web` (原 API)
    *   `Background` (新)

---

## 四、 详细调整说明

### 1. Core (原 Common)
*   **定位**: 系统的通用基础设施。
*   **规则**: 
    *   ❌ **禁止引用任何业务语义**。
    *   ❌ **禁止出现 User / Order / Exam 等词汇**。
*   **内容**: `Extensions`, `Helpers`, `Enums`, `Consts`.
*   **命名空间**: `namespace Core.Helpers;`

### 2. Domain (原 Model)
*   **定位**: 业务领域的核心模型。
*   **内容**: `Entities` (实体), `Dtos` (数据传输对象).
*   **命名空间**: `namespace Domain.Entities;`
*   **注意**: 暂时保持 Entity 和 DTO 在同一个项目中，作为过渡方案。

### 3. Contracts (原 IService)
*   **定位**: 系统的行为契约。
*   **内容**: `ISystemService`, `IAuthService` 等接口定义。
*   **命名空间**: `namespace Contracts.System;`

### 4. DataAccess (原 DBFactory)
*   **定位**: 数据库交互与持久化。
*   **内容**: `AppDbContext`, `Migrations`, `Seeders`.
*   **命名空间**: `namespace DataAccess.Context;`

### 5. Services (原 Service)
*   **定位**: 业务逻辑的具体实现者。
*   **内容**: `SystemService`, `AuthService`.
*   **命名空间**: `namespace Services.System;`
*   **职责**: 主要业务逻辑实现。简单的查询逻辑可以使用扩展方法 (Extensions) 实现。

### 6. Web (原 API)
*   **定位**: HTTP API 宿主。
*   **职责**: 仅处理 HTTP 请求和响应，不包含核心业务逻辑。
*   **内容**: `Controllers`, `Middlewares`, `Filters`.
*   **命名空间**: `namespace Web.Controllers;`

### 7. Background (新)
*   **定位**: 后台任务宿主，与 Web 分离以隔离资源竞争。
*   **职责**: 运行后台作业。
*   **依赖限制**: **只依赖 `Contracts` + `Services`**。
*   **禁止**: ❌ **禁止直接依赖 `DataAccess`**（即使很方便）。
*   **内容**: `HostedServices`, `Jobs`.
*   **命名空间**: `namespace Background.Jobs;`

---

## 五、 迁移脚本配置 (Script Configuration)

```python
# 文件夹重命名映射
RENAME_MAP = {
    "Common": "Core",
    "Model": "Domain",
    "DBFactory": "DataAccess",
    "IService": "Contracts",
    "Service": "Services",
    "API": "Web"
}

# 命名空间内容替换映射 (移除 Neat 前缀)
NAMESPACE_MAP = {
    "Common": "Core",
    "Model": "Domain",
    "DBFactory": "DataAccess",
    "IService": "Contracts",
    "Service": "Services",
    "API": "Web",
    "Neat.": "" # 关键：移除根命名空间
}

# 项目引用替换逻辑
# .csproj 中: Include="..\Common\Common.csproj" -> Include="..\Core\Core.csproj"
```
