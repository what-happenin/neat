# 后端架构重构与命名规范方案 (Refactoring Proposal)

> **当前状态**: 待审阅
> **目标**: 重构 `server` 目录结构，采用更清晰的分层架构（类 Onion/DDD），并实现文件夹名称的字母顺序排列（从基础到表现层）。
> **工具**: Python 脚本自动化迁移

---

## 一、 现状分析 (Current State)

当前 `server` 目录结构较为传统且混合：
*   `API` (表现层)
*   `Common` (基础设施/通用)
*   `DBFactory` (数据库工厂/上下文)
*   `Model` (实体/DTO)
*   `Service` (业务逻辑实现)
*   `IService` (业务逻辑接口)

**痛点**:
1.  命名风格不统一 (`DBFactory` vs `Service` vs `API`).
2.  分层逻辑不够清晰 (`Model` 混杂了 DTO 和 Entity).
3.  接口与实现分离在根目录 (`Service` vs `IService`) 导致目录冗余.
4.  文件夹排序不符合逻辑依赖顺序.

---

## 二、 重构方案 (Proposed Architecture)

建议采用 **“ABC 架构” (Alphabetical Base-Core Architecture)**，既符合字母顺序排列（A-Z），又隐含了从底层到上层的依赖关系。

### 1. 目录结构与命名空间 (Directory & Namespace)

建议将项目根命名空间统一为 我不希望有一个根的命名空间。 这样到别的项目不好复用。所有文件又要重新命名一遍。

| 排序 | 新目录名 (New Name) | 原对应目录 (Mapping) | 职责 (Responsibility) | 依赖关系 |
| :--- | :--- | :--- | :--- | :--- |
| **01** | **Base** | `Common` | **基础层**: 扩展方法、帮助类、枚举、常量、通用异常。 | 无依赖 |
| **02** | **Core** | `Model`, `IService` | **核心层 (Domain)**: 实体 (Entities)、DTOs、仓储接口、服务接口。 | 依赖 `Base` |
| **03** | **Data** | `DBFactory` | **数据层 (Infra)**: EF Core 上下文、仓储实现、数据库迁移。 | 依赖 `Core` |
| **04** | **Service** | `Service` | **服务层 (App)**: 业务逻辑实现 (Services)。 | 依赖 `Core`, `Data` (仅接口) |
| **05** | **Web** | `API` | **表现层 (Presentation)**: Controllers, Filters, Middlewares, Program.cs。 | 依赖 `Service` |

> **排序优势**: 文件夹在 IDE 中将严格按照 `Base` -> `Core` -> `Data` -> `Service` -> `Web` 排列，完美契合“从基础到应用”的认知心智。

### 2. 详细调整说明

*   **Base**: 
    *   `Base.Extensions`
    *   `Base.Helpers`
*   **Core**: 
    *   `Core.Entities` (原 `Model/Entities`)
    *   `Core.Dtos` (原 `Model/Dtos`)
    *   `Core.Interfaces` (原 `IService`)
*   **Data**: 
    *   `Data.Context`
    *   `Data.Migrations`
*   **Service**: 
    *   `Service.System`
    *   `.Service.Business`
*   **Web**: 
    *   `Web.Controllers`
    *   `Web.Entry` (Program.cs)

---

## 三、 迁移策略 (Migration Strategy)

鉴于项目已进入开发中期，手动重构风险较大且繁琐。建议编写 **Python 自动化脚本** 执行重构。

### 1. Python 脚本逻辑
脚本 (`refactor_neat.py`) 将执行以下步骤：
1.  **目录映射**: 建立 `OldPath -> NewPath` 的映射字典。
2.  **文件移动**: 使用 `git mv` 命令移动文件（保留 Git 历史）。
3.  **内容替换**: 遍历所有 `.cs`, `.cshtml`, `.json`, `.csproj` 文件：
    *   正则替换 `namespace Common` -> `namespace Neat.Base`
    *   正则替换 `using Common` -> `using Neat.Base`
    *   替换项目引用路径。
4.  **清理**: 删除空文件夹。

### 2. 执行步骤
1.  **备份**: 提交所有更改，创建新分支 `refactor/structure`.
2.  **清理**: 运行 `dotnet clean`，删除 `bin/obj` 目录。
3.  **运行脚本**: 执行 Python 脚本。
4.  **修复**: 手动修复脚本未覆盖的边缘情况（如反射调用的字符串、配置文件中的连接串路径）。
5.  **验证**: 编译并运行测试。

---

## 四、 成本与风险评估 (Assessment)

| 维度 | 评估 | 说明 |
| :--- | :--- | :--- |
| **时间成本** | 中 (4-8小时) | 脚本编写约 2h，执行与手动修复约 2-4h，验证约 2h。 |
| **代码风险** | 低 | 静态类型语言重构相对安全，编译器会捕获大部分错误。 |
| **数据风险** | 无 | 不涉及数据库结构变更，仅代码结构调整。 |
| **Git 历史** | 可控 | 使用 `git mv` 可保留大部分文件历史，但文件名变更在所难免。 |
| **团队影响** | 短期阵痛 | 其他开发人员需重新拉取代码并适应新命名空间；如有未合并分支，合并将极度困难。 |

### 建议
*   **立即执行**: 既然目前没有用户且处于开发阶段，**越早重构成本越低**。
*   **一次性完成**: 避免分批次重构，造成长期的混乱。

---

## 五、 Python 脚本示例 (Draft)

```python
import os
import re
import shutil

# 配置映射关系
MAPPING = {
    "server/Common": "server/Base",
    "server/Model": "server/Core", # 需细分
    "server/IService": "server/Core/Interfaces",
    "server/DBFactory": "server/Data",
    "server/Service": "server/Service", # 仅改名
    "server/API": "server/Web"
}

NAMESPACE_MAP = {
    "Common": "Neat.Base",
    "Model": "Neat.Core",
    "DBFactory": "Neat.Data",
    "Services": "Neat.Service",
    "API": "Neat.Web"
}

def process_file(file_path):
    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()
    
    for old, new in NAMESPACE_MAP.items():
        # 简单替换 namespace 和 using
        content = content.replace(f"namespace {old}", f"namespace {new}")
        content = content.replace(f"using {old}", f"using {new}")
    
    with open(file_path, 'w', encoding='utf-8') as f:
        f.write(content)

# ... 更多逻辑 (文件移动, csproj 更新)
```
