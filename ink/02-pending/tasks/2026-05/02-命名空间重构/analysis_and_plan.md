# Core.Models 命名空间重构方案

## 1. 背景与问题
当前 `PaginationList.cs` 和 `ResponseMessage.cs` 物理文件位于 `server/Core/Models/` 目录下，但其代码定义的命名空间为 `Core.Helpers`。
这违反了 C# 项目中“命名空间与目录结构保持一致”的最佳实践，导致开发者在使用时难以直观定位类库，且容易造成命名空间引用的混乱。

- **目标文件**:
  - `server/Core/Models/PaginationList.cs` (当前: `Core.Helpers` -> 目标: `Core.Models`)
  - `server/Core/Models/ResponseMessage.cs` (当前: `Core.Helpers` -> 目标: `Core.Models`)

## 2. 影响范围分析
经过代码检索分析，本次重构的影响范围如下：

- **受影响文件数**: 约 **70+** 个文件
  - `PaginationList` 引用处: ~59 个文件 (Service, Controller, Interface)
  - `ResponseMessage` 引用处: ~16 个文件 (Middleware, Filter, Extension)
  - `using Core.Helpers;` 引用处: ~100 个文件

- **依赖情况**:
  - 部分文件可能仅为了使用 `PaginationList` 而引用了 `Core.Helpers`。
  - 部分文件可能同时使用了 `PaginationList` 和其他 Helper 类（如 `JsonHelper`, `FileHelper`），因此需要保留 `Core.Helpers` 并新增 `Core.Models`。
  - 大量业务代码（Service/Controller）通常已经引用了 `Core.Models`（用于实体或DTO），这种情况下只需修改基类命名空间即可，无需修改引用代码。

## 3. 重构成本评估
- **成本等级**: **中等 (Medium)**
- **风险等级**: **低 (Low)** (纯粹的静态结构调整，不涉及逻辑变更)
- **手动重构耗时**: 预计 1-2 小时 (枯燥且易错)
- **自动化重构耗时**: 预计 5 分钟 (编写脚本 + 运行 + 编译检查)

## 4. 重构方案 (Python 脚本自动化)

### 4.1. 核心逻辑
1. **修改定义**: 将目标文件中的 `namespace Core.Helpers` 替换为 `namespace Core.Models`。
2. **扫描引用**: 遍历 `server/` 下所有 `.cs` 文件。
3. **智能修正引用**:
   - 如果文件内容包含 `PaginationList` 或 `ResponseMessage`：
     - 检查是否已有 `using Core.Models;`。如果没有，则添加。
     - (可选) 检查是否还需要 `using Core.Helpers;`。如果文件不再包含其他 Helper 类的引用，则移除 `using Core.Helpers;`。
     - *注：为简化脚本逻辑并降低风险，建议策略为“确保引入 Core.Models”，而“移除无用 Core.Helpers”交由 IDE (Visual Studio / Rider) 的 `Optimize Usings` 功能批量处理，或在脚本中做简单判断。*

### 4.2. 实施步骤
1. **备份**: 提交当前 Git 修改。
2. **执行脚本**: 运行提供的 Python 脚本 `refactor_namespace.py`。
3. **编译验证**: 运行 `dotnet build` 确保没有“找不到类型”的错误。
4. **清理**: 使用 IDE 的 "Remove and Sort Usings" 功能清理不再需要的 `Core.Helpers` 引用 (可选)。

## 5. 附录：自动化脚本

脚本位于同级目录：`refactor_namespace.py`
