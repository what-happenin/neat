---
title: 数据权限架构总览 (Data Permission Architecture)
lastUpdated: true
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

| 维度 | 字段 | 对应代码 | 说明 | 典型场景 |
| :--- | :--- | :--- | :--- | :--- |
| **行级 (Row-Level)** | `CreateId` | `IDataScoped.CreateId` | **所有权 (Ownership)**<br>谁创建/拥有这条数据？ | 个人笔记、错题本、私有配置 |
| **组织级 (Org-Level)** | `OrgId` | `IDataScoped.OrgId` | **归属域 (Domain)**<br>数据属于哪个组织？ | 班级花名册、学校题库、部门报表 |

### 2.2 角色策略 (Data Scope Strategies)

系统通过 `DataScopeMode` 枚举定义策略，决定用户能看到多大的圈子：

1.  **全部 (All)**: 上帝视角，无视过滤 (e.g. 超管)。
2.  **本部门及以下 (OrgAndChild)**: 树形向下包含 (e.g. 校长看全校)。
3.  **本部门 (OrgOnly)**: 仅当前节点 (e.g. 班主任看本班)。
4.  **仅本人 (Self)**: 最小权限 (e.g. 学生/普通员工)。
5.  **自定义 (Custom)**: 跨部门/特定列表 (e.g. 兼职老师)。

---

## 3. 详细设计

### 3.1 实体模型与继承关系

目前系统大多数实体通过继承 `AuditableEntity` 自动获得数据权限能力：

```mermaid
classDiagram
    class IAuditableEntity {
        +DateTime CreatedTime
        +string CreatedBy
    }
    class IDataScoped {
        +int CreateId (Owner)
        +long? OrgId (Scope)
    }
    class AuditableEntity {
        <<Abstract>>
        Implements IAuditableEntity
        Implements IDataScoped
    }
    class BusinessEntity {
        Inherits AuditableEntity
    }

    IDataScoped <|-- AuditableEntity
    IAuditableEntity <|-- AuditableEntity
    AuditableEntity <|-- BusinessEntity
```

> **注意**: 这种继承结构意味着所有审计实体默认都是“带权限控制”的。对于公共数据（如 `SysApp`, `SysDict`），如果 `OrgId` 为空，在组织级过滤模式下可能会不可见，需特别注意（见架构文档中的“公共数据策略”）。

### 3.2 过滤逻辑 (Filter Logic)

在 `AppDbContext` 中，全局查询过滤器 (Global Query Filter) 会自动应用以下逻辑：

```sql
-- 伪代码逻辑
WHERE (
    IsSuperAdmin = 1                      -- 1. 超管无视规则
    OR ScopeMode = 'All'                  -- 2. "全部"模式无视规则
    OR (ScopeMode = 'Self' AND CreateId = @CurrentUserId)  -- 3. "仅本人"模式只看 CreateId
    OR (
        ScopeMode IN ('OrgOnly', 'OrgAndChild', 'Custom')  -- 4. 组织模式
        AND OrgId IN (@AllowedOrgIds)     -- 必须在允许的组织列表中
    )
)
```

---

## 4. 常见问题 (FAQ)

**Q: 为什么 `CreateId` 既是审计字段又是权限字段？**
A: 在 V1 架构中为了简化模型，我们将“创建人”视为“默认拥有者”。在 `AuditInterceptor` 中会自动填充此字段。如果需要“代客下单”场景（创建人!=拥有者），请在 Service 层显式给 `CreateId` 赋值，拦截器会尊重已有值。

**Q: 公共数据（如 `SysConfig`）如何处理？**
A: `SysConfig` 等纯配置表并未继承 `AuditableEntity`，因此不受 `IDataScoped` 限制，全员可见。对于继承了 `AuditableEntity` 但希望全员可见的数据（如 `SysApp`），需确保查询时使用 `.IgnoreQueryFilters()` 或为其分配一个“公共组织ID”。

**Q: 如何实现跨部门权限？**
A: 核心在于 `AllowedOrgIds` 列表。`DataScopeMiddleware` 会负责计算这个列表（包含主部门 + 兼职部门），数据库层只管 `IN` 查询，无需修改。
