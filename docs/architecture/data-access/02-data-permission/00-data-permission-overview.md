---
title: 数据权限架构总览 (Data Permission Architecture)
---

# 数据权限架构总览 (Data Permission Architecture)

## 1. 架构目标

在多租户/多组织（学校/班级）的业务场景下，构建一套 **安全、统一、透明** 的数据访问控制体系。

*   **安全 (Secure)**: 默认拒绝（Zero Trust），除非明确授权，否则只能看到自己的数据。
*   **统一 (Unified)**: 避免在每个业务 Service/Controller 中重复编写 `Where(x => x.OrgId == ...)` 逻辑。
*   **透明 (Transparent)**: 业务开发人员无感知，查询逻辑与权限逻辑解耦。

---

## 2. 核心概念

### 2.1 权限维度 (Dimensions)

| 维度 | 字段 | 说明 | 典型场景 |
| :--- | :--- | :--- | :--- |
| **行级 (Row-Level)** | `CreateId` | 数据归属人 | 个人笔记、错题本、考试记录 |
| **组织级 (Org-Level)** | `OrgId` | 数据归属组织 | 班级花名册、学校题库、部门报表 |
| **列级 (Col-Level)** | (DTO Shape) | 字段可见性 | 手机号脱敏、薪资字段隐藏 (本版暂不涉及) |

### 2.2 角色策略 (Data Scope Strategies)

我们通过 `DataScopeType` 枚举定义策略，决定用户能看到多大的圈子：

1.  **全部 (All)**: 上帝视角，无视过滤 (e.g. 超管)。
2.  **本部门及以下 (OrgAndChild)**: 树形向下包含 (e.g. 校长看全校)。
3.  **本部门 (OrgOnly)**: 仅当前节点 (e.g. 班主任看本班)。
4.  **仅本人 (Self)**: 最小权限 (e.g. 学生/普通员工)。
5.  **自定义 (Custom)**: 跨部门/特定列表 (e.g. 兼职老师)。

---

## 3. 详细设计

### 3.1 实体模型 (ERD)

```mermaid
classDiagram
    class SysOrg {
        +int Id
        +string Name
        +int ParentId
        +string Ancestors
        +OrgType Type (School/Class/Dept)
    }
    
    class ApplicationUser {
        +int Id
        +int? OrgId (FK)
    }
    
    class ApplicationRole {
        +int Id
        +DataScopeType DataScope
    }
    
    class SysUserOrg {
        +int UserId
        +int OrgId
    }
    
    class BusinessEntity {
        <<IDataScoped>>
        +int CreateId
        +int OrgId
    }

    SysOrg "1" -- "N" ApplicationUser : BelongsTo
    ApplicationUser "1" -- "N" SysUserOrg : HasMany
    SysOrg "1" -- "N" BusinessEntity : Owns
```

### 3.2 流程逻辑 (Flow)

1.  **请求进入 (Middleware)**:
    *   解析 JWT Token，获取 `UserId`。
    *   加载用户角色，计算 `DataScopeType`。
    *   加载用户组织，计算 `AllowedOrgIds` (主OrgId + 副OrgIds)。
    *   构建 `DataScopeContext` 并注入到 `AppDbContext`。

2.  **数据查询 (EF Core)**:
    *   业务代码执行 `db.Students.ToList()`。
    *   EF Core 检查 `Student` 是否实现了 `IDataScoped`。
    *   发现实现了接口，自动应用全局过滤器 (Global Query Filter)。
    *   生成带 `WHERE` 条件的 SQL。

3.  **数据写入 (Service)**:
    *   新增数据时，拦截器自动填充 `CreateId` 和 `OrgId`。
    *   修改/删除数据时，由于查询过滤器存在，用户无法查到无权数据，自然无法修改（或在 Service 层显式 `Guard`）。

---

## 4. 实施指南

### 4.1 基础阶段 (V1 - Current)
*   **配置**: `AppDbContext` 启用 `CreateId` 过滤。
*   **代码**: 确保所有业务表继承 `IDataScoped`。
*   **效果**: 用户只能看到自己创建的数据。

### 4.2 增强阶段 (V2 - Org Support)
*   **配置**: 启用 `OrgId` 过滤。
*   **逻辑**: `AllowedOrgIds.Contains(e.OrgId)`。
*   **效果**: 实现班级/部门隔离。

### 4.3 高级阶段 (V3 - Cross-Dept)
*   **配置**: 引入 `SysUserOrg` 表。
*   **逻辑**: 中间件填充 `AllowedOrgIds` 时包含多对多关系。
*   **效果**: 支持复杂矩阵权限。

---

## 5. 常见问题 (FAQ)

**Q: 为什么不用多个表存学校和班级？**
A: **统一性**。在权限视角下，学校和班级都是“资源容器”。用一个 `OrgId` 可以统一处理所有层级，避免代码中出现 `if (SchoolId != null) ... else if (ClassId != null)` 的丑陋逻辑。

**Q: 性能会差吗？**
A: 不会。
*   `CreateId` 和 `OrgId` 都是整型，加索引后查询极快。
*   `AllowedOrgIds.Contains` 会翻译成 SQL `IN (...)`，只要 ID 列表不过千，数据库处理毫无压力。
*   对于“本部门及以下”，建议配合 `Ancestors` (祖级列表) 字段使用左匹配 (`LIKE '0,1,5%'`)，避免递归查询。

**Q: 如何临时绕过权限（如后台统计）？**
A: EF Core 提供标准方法 `IgnoreQueryFilters()`。
```csharp
// 统计全校人数
var count = db.Students.IgnoreQueryFilters().Count();
```

---

## 6. 验收标准

1.  **超管账号**: 能看到所有数据。
2.  **普通老师**: 只能看到自己班级的数据。
3.  **学生**: 只能看到自己的作业/考试记录。
4.  **跨班老师**: 能看到班级A和班级B的数据 (V3阶段)。
5.  **非法访问**: 拿到了别人的 ID 直接调接口，返回 404 (找不到) 或 403 (无权)。
