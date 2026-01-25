---
title: 模型层 (Model) 重构优化方案
order: 4
lastUpdated: true
---

# 模型层 (Model) 重构优化方案

## 1. 现状分析

当前 `Server/Model` 层的结构如下：
*   `Abstractions/Entities`: 实体基类（设计良好）。
*   `Abstractions/Dtos`: 少量请求 DTO。
*   `ViewModels`: 混杂了请求参数 (`*Parameter`)、返回对象 (`*Dto`)、甚至一些实体映射类。
*   命名约定：使用了 MVC 时代的 `ViewModel` 命名，但在 WebAPI 场景下，更推荐使用 `DTO (Data Transfer Object)`。

**存在的问题：**
1.  **输入输出不分**：同一个 DTO 类有时既用于接收前端参数，又用于返回数据，导致字段冗余或安全隐患（如返回了不该返回的字段，或接收了不该接收的字段）。
2.  **验证逻辑分散**：部分使用 `DataAnnotations`，部分可能混杂在 Controller 中。
3.  **类膨胀**：`ViewModels` 目录下文件过多，未按业务模块清晰划分。
4.  **对象可变性**：DTO 默认为可变类，容易在传递过程中被意外修改。

## 2. 架构优化建议

### 2.1 目录结构重构

建议放弃 `ViewModels` 命名，改用 `Dtos`，并严格区分 **Input (Request)** 和 **Output (Response)**。

```
Server/Model/
├── Entities/               # 数据库实体 (原 Abstractions/Entities + Models)
│   ├── System/
│   ├── Business/
│   └── ...
├── Dtos/                   # 数据传输对象
│   ├── System/
│   │   ├── Requests/       # 输入模型 (Create/Update/Search)
│   │   │   ├── CreateSiteRequest.cs
│   │   │   ├── UpdateSiteRequest.cs
│   │   │   └── SiteSearchRequest.cs (原 Parameter)
│   │   └── Responses/      # 输出模型 (View/List)
│   │       ├── SiteResponse.cs (原 SitesDto)
│   │       └── SiteListResponse.cs
│   └── ...
└── Enums/                  # 枚举
```

### 2.2 采用 Record 类型 (C# 9+)

对于 DTO，建议使用 `record` 类型。它天生不可变 (Immutable)，语法简洁，且支持 `with` 表达式，非常适合数据传输。

**优化前 (Class):**
```csharp
public class SiteDto
{
    public int Id { get; set; }
    public string Name { get; set; }
}
```

**优化后 (Record):**
```csharp
// 简洁、不可变、线程安全
public record SiteResponse(int Id, string Name, DateTime CreatedTime);

// 请求对象
public record CreateSiteRequest(
    [Required] string Name,
    string? Description
);
```

### 2.3 规范命名约定

| 类型 | 后缀 | 示例 | 说明 |
| :--- | :--- | :--- | :--- |
| **实体** | 无 / Entity | `User`, `Order` | 映射数据库表 |
| **创建请求** | Request / Cmd | `CreateUserRequest` | 仅包含创建所需字段 |
| **更新请求** | Request / Cmd | `UpdateUserRequest` | 包含Id和可修改字段 |
| **查询参数** | Query / Request | `UserSearchRequest` | 包含分页、筛选条件 |
| **响应对象** | Response / Dto | `UserResponse` | 仅包含前端需要展示的字段 |

### 2.4 验证策略 (Validation)

建议将验证逻辑从 DTO 中分离（可选），使用 **FluentValidation** 替代 `DataAnnotations`。

**优势：**
*   验证逻辑与 DTO 解耦，DTO 保持纯净。
*   支持复杂的验证逻辑（如数据库查重、条件验证）。
*   便于单元测试。

**示例：**
```csharp
public class CreateSiteRequestValidator : AbstractValidator<CreateSiteRequest>
{
    public CreateSiteRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Url).Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute));
    }
}
```

### 2.5 对象映射 (Mapping)

当前项目可能手动映射较多。建议：
1.  **简单场景**：手动映射（性能最好，代码清晰）。
    ```csharp
    var response = new SiteResponse(site.Id, site.Name, site.CreatedAt);
    ```
2.  **复杂场景**：使用 `Mapster` 或 `AutoMapper`。推荐 **Mapster**，性能更优且易于调试。

## 3. 实施路线图 (适合独立/小团队)

鉴于团队规模（10人左右）和现有代码库：

1.  **第一阶段 (止血)**：
    *   新开发的模块严格按照 `Dtos/Request` 和 `Dtos/Response` 结构存放。
    *   停止在 `ViewModels` 根目录下堆放文件。
2.  **第二阶段 (渐进式重构)**：
    *   按模块（如 `System`）逐步迁移。
    *   将 `*Parameter` 类移动到 `Dtos/System/Requests` 并重命名为 `*SearchRequest`。
    *   将 `*Dto` 类移动到 `Dtos/System/Responses` 并重命名为 `*Response`。
3.  **第三阶段 (技术升级)**：
    *   引入 `FluentValidation` 替换复杂的 `DataAnnotations`。
    *   尝试在非核心模块使用 `record` 类型体验其优势。

## 4. 总结

通过将 Model 层细分为 Entities（领域/数据）和 DTOs（交互），并明确区分输入输出，可以极大地提升代码的可读性和可维护性。对于小团队，**规范的目录结构**和**统一的命名**比引入复杂的框架更重要。
