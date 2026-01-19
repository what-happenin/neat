---
title: Model 层重构规范与命名空间迁移指南 (v2.0)
---

# Model 层重构规范与命名空间迁移指南 (v2.0)

## 1. 重构背景与目标

当前 `Model` 层存在由于历史演进遗留的结构问题。为了适应 10 人左右小团队的高效开发，同时兼顾现有代码的稳定性，我们制定了以下重构方案。

**核心策略**：
1.  **物理结构优化**：调整文件夹结构，使其语义更清晰（Models -> Entities, ViewModels -> Dtos）。
2.  **高内聚管理**：将分散的 Parameter、ReqDto、Dto、Config 归并到同一个业务文件（或同级目录），减少文件切换。
3.  **最小化改动**：**保留原有的类命名习惯**（如 `XxxReqDto`, `XxxParameter`），避免因大规模重命名类导致的连锁编译errors，降低迁移风险。

---

## 2. 新版目录结构设计

### 2.1 目录映射与职责

| 原目录 | 新目录 | 说明 |
| :--- | :--- | :--- |
| `Model/Models` | **`Model/Entities`** | **实体层**。存放数据库实体类，与数据库表一一对应。 |
| `Model/ViewModels` | **`Model/Dtos`** | **传输层**。存放 DTO、ReqDto、Parameter 等。废弃 ViewModel 概念。 |
| `Model/Abstractions` | **`Model/Abstractions`** | **抽象层**。保留原目录名。内部需完善 Dto 的基类以支持对称设计。 |
| `(无)` | **`Model/Enums`** | **业务枚举层**。存放**业务模块专用**的枚举（如 `CourseStatus`）。<br>注：全局通用枚举仍保留在 `server/Common/Emums`。 |

### 2.2 推荐的物理结构

```text
server/Model/
├── Abstractions/               <-- 抽象层（核心基类）
│   ├── Entities/               <-- 实体基类
│   │   ├── IEntity.cs
│   │   ├── BaseEntity.cs
│   │   └── ISoftDelete.cs
│   └── Dtos/                   <-- DTO基类（新增/完善，与Entity对应）
│       ├── IDto.cs
│       ├── BaseDto.cs
│       └── BaseParameter.cs    <-- 原 PageParameter 移至此处
├── Entities/                   <-- 实体层（原 Models）
│   ├── System/
│   │   └── User.cs
│   └── Learning/
│       └── Course.cs
├── Dtos/                       <-- 传输层（原 ViewModels）
│   ├── System/
│   │   └── UserDto.cs          <-- 【高内聚】包含 UserDto, UserReqDto, UserParameter
│   └── Learning/
│       └── CourseDto.cs
└── Enums/                      <-- 业务枚举（新）
    ├── System/
    │   └── UserEnums.cs
    └── Learning/
        └── CourseEnums.cs      <-- 存放 CourseType, CourseStatus 等
```

---

## 3. 核心代码规范与命名重构

### 3.1 传输层 (Dtos) - 高内聚模式

为了减少文件碎片化，建议采用**单文件管理**策略。即一个业务实体的所有交互模型（输入、输出、查询、配置）放在同一个 `.cs` 文件中。

**类命名规范（保持现有习惯）**：

| 类别 | 命名后缀 | 示例 | 说明 |
| :--- | :--- | :--- | :--- |
| 输出对象 | `Dto` | `CourseDto` | 用于 API 返回数据 |
| 输入对象 | `ReqDto` | `CourseReqDto` | 用于 Create/Update 接收数据 |
| 查询参数 | `Parameter` | `CourseParameter` | 用于 List/Search 查询参数 |
| 导出配置 | `ExportConfig` | `CourseExportConfig` | 定义导出列映射 |
| 导入配置 | `ImportConfig` | `CourseImportConfig` | 定义导入列映射 |

**代码示例 (`Model/Dtos/Learning/CourseDto.cs`)**：

```csharp
namespace Model.Dtos.Learning;

// 1. 输出 DTO
public class CourseDto : BaseDto 
{
    public string Name { get; set; }
    // ...
}

// 2. 输入 DTO (保持 ReqDto 命名)
public class CourseReqDto 
{
    [Required]
    public string Name { get; set; }
    // ...
}

// 3. 查询参数 (保持 Parameter 命名)
public class CourseParameter : BaseParameter 
{
    public string Keyword { get; set; }
}

// 4. 导入导出配置 (静态类或辅助类)
public static class CourseExportConfig 
{
    public static Dictionary<string, string> GetColumns() => new() { ... };
}

public static class CourseImportConfig 
{
    public static Dictionary<string, string> GetColumns() => new() { ... };
}
```

### 3.2 抽象层 (Abstractions) - 对称设计

为了支持泛型服务（GenericService）的复用，需要在 `Abstractions` 中补全 Dto 的基类体系，使其与 Entity 形成对称。

*   **Entities**: `IEntity<TKey>` -> `BaseEntity<TKey>`
*   **Dtos**: `IDto<TKey>` -> `BaseDto<TKey>`

**泛型约束示例**：
```csharp
public class BaseService<TEntity, TDto, TParameter, TKey> 
    where TEntity : BaseEntity<TKey>
    where TDto : BaseDto<TKey>
    where TParameter : BaseParameter
```

---

## 4. 详细迁移方案 (Step-by-Step)

### 阶段一：枚举整理 (Enums)
1.  检查 `Model` 层中散落在各个文件夹下的枚举定义。
2.  将其移动到 `server/Model/Enums/{Module}/` 目录下。
3.  **注意**：`server/Common/Emums` 目录保持不变，仅存放全局通用枚举（如 `ErrorCode`, `DBType`）。

### 阶段二：物理文件重组
1.  **目录重命名**：
    *   `Model/Models` -> `Model/Entities`
    *   `Model/ViewModels` -> `Model/Dtos`
2.  **文件归并**：
    *   将 `Dtos/Parameters` 目录下的 `XxxParameter.cs` 移动到对应的 `Dtos/{Module}/XxxDto.cs` 文件中。
    *   删除空的 `Parameters` 目录。

### 阶段三：命名空间替换
1.  **Entities**: `namespace Model.Models` -> `namespace Model.Entities`
2.  **Dtos**: `namespace Model.ViewModels` -> `namespace Model.Dtos`
3.  **Base**: 保持 `namespace Model.Abstractions` 不变（或根据内部子目录调整为 `Model.Abstractions.Entities`/`Dtos`）。

### 阶段四：基类补全与适配
1.  在 `Model/Abstractions/Dtos` 中创建 `BaseDto.cs` 和 `IDto.cs`。
2.  让现有的 `XxxDto` 继承 `BaseDto`。
3.  确保 `PageParameter` 重构为 `BaseParameter` 并放置在 `Abstractions/Dtos` 下。

---

## 5. 方案可行性评估

**用户现有方案的可行性：可行且风险可控。**

*   **优点**：
    *   **改动最小化**：保留 `ReqDto`, `Parameter` 等后缀，意味着 Service 层和 Controller 层中大量的变量名和方法签名不需要修改（例如 `Add(UserReqDto input)` 不用改成 `Add(UserReq input)`）。
    *   **结构清晰化**：虽然类名没变，但物理文件结构从“散乱”变为了“模块化”和“高内聚”，极大提升了查找文件的效率。
    *   **兼容性**：对前端接口无影响（JSON 序列化字段名通常由属性名决定，而非类名）。
*   **注意点**：
    *   需要确保 `AutoMapper` 的配置能正确找到新的命名空间下的类。
    *   需要批量替换 `using Model.ViewModels` 为 `using Model.Dtos`。

此方案非常适合 10 人左右团队，既达到了整理代码结构的目的，又避免了过度重构带来的业务中断风险。
