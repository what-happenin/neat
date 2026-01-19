---
title: 数据权限架构实现手册
lastUpdated: true
---

# 数据权限架构实现手册

## 1. 设计目标

针对 **10人左右研发团队** 的规模，以及 **教学/考试/多租户** 的业务场景，本方案提供一个 **轻量级、非侵入、高复用** 的数据权限架构。

*   **轻量级**: 避免复杂的动态规则引擎，使用经典的 **RBAC + 数据范围策略**。
*   **非侵入**: 业务开发人员只需关注业务逻辑，数据过滤由 `AppDbContext` 底层自动完成。
*   **可复用**: 核心逻辑封装在 `AppDbContext` 和 `DataScopeMiddleware` 中。

---

## 2. 核心模型实现

### 2.1 组织架构模型 (SysOrg)

采用 **“单表 + 类型字段”** 的方式存储学校、校区、部门、班级等所有组织形态。

*   **实体**: `SysOrg : CategoryEntity<long>`
*   **关键字段**:
    *   `Type`: 区分学校(School)/班级(Class)。
    *   `Path`: 物化路径 (e.g. `/1/5/12/`)，用于高效查询子树（`StartsWith`）。

### 2.2 用户与权限上下文

*   **用户表 (ApplicationUser)**:
    *   `OrgId` (long?): 主归属组织ID。
    *   `DataScope` (DataScopeMode): 数据范围策略 (Self/OrgOnly/OrgAndChild/...)。

*   **数据权限上下文 (DataScopeContext)**:
    由 `DataScopeMiddleware` 在每次请求时注入到 `AppDbContext`。
    ```csharp
    public class AppDbContext : ... {
        public int CurrentUserId { get; set; }
        public bool IsSuperAdmin { get; set; }
        public List<long> AllowedOrgIds { get; set; } // 核心：允许访问的组织ID列表
        public DataScopeMode ScopeMode { get; set; }
    }
    ```

---

## 3. 核心机制解析：它是如何工作的？

### 3.1 注入原理 (Global Query Filter)

我们在 `AppDbContext.OnModelCreating` 中为所有实现了 `IDataScoped` 接口的实体自动应用了全局查询过滤器。

**源码位置**: `server/DBFactory/Database/AppDbContext.cs` -> `SetDataScopeFilter`

```csharp
modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
    // 1. 超管或"全部"模式 ->不过滤
    BypassQueryFilters || IsSuperAdmin || ScopeMode == DataScopeMode.All
    
    // 2. "仅本人"模式 -> 只看 CreateId
    || (ScopeMode == DataScopeMode.Self && e.CreateId == CurrentUserId)
    
    // 3. 组织模式 -> 检查 OrgId 是否在允许列表中
    || (
        (ScopeMode == DataScopeMode.OrgOnly || ScopeMode == DataScopeMode.OrgAndChild || ScopeMode == DataScopeMode.Custom)
        && e.OrgId.HasValue 
        && AllowedOrgIds.Contains(e.OrgId.Value)
       )
);
```

### 3.2 自动填充 (Interceptor)

我们在 `AuditInterceptor` 中拦截了 `SaveChanges` 事件，自动为新数据填充权限字段。

**源码位置**: `server/DBFactory/Interceptors/AuditInterceptor.cs`

*   **CreateId**: 默认为 `CurrentUserId`。**注意**: 如果业务代码已显式赋值（>0），拦截器不会覆盖，支持“代客下单”场景。
*   **OrgId**: 默认为 `CurrentOrgId`。

---

## 4. 实施与扩展指南

### 4.1 如何新增一个带权限控制的业务表？
只需让 Entity 继承 `AuditableEntity` (或实现 `IDataScoped`) 即可：

```csharp
public class ExamPaper : AuditableEntity 
{
    // ... 业务字段
}
```
**无需**在 Service 中写 `Where(x => x.CreateId == uid)`，查询会自动过滤。

### 4.2 如何处理公共数据（如字典、全局配置）？
**不要**继承 `AuditableEntity`，或者继承 `SimpleAuditableEntity` (需自行实现，不带 IDataScoped)。
如果必须继承，查询时请使用 `.IgnoreQueryFilters()`。

### 4.3 如何实现跨部门/兼职权限？
目前架构已预留支持。
1.  **扩展**: 创建 `SysUserOrg` 表存储多对多关系。
2.  **配置**: 修改 `DataScopeMiddleware`，在计算 `AllowedOrgIds` 时，将 `SysUserOrg` 中的 ID 也加入列表。
3.  **结果**: 数据库层逻辑完全不用动，过滤器会自动识别新的 ID 列表。

---

## 5. 最佳实践总结

*   **关于扩展性**: 通过 `AllowedOrgIds` 列表，我们将复杂的权限逻辑（“我能看哪些部门”）从数据库层上浮到了中间件层。数据库层保持稳定（只认 ID 列表），中间件层可以随意变动规则。
*   **关于组织表**: 单表 + Type 是小团队最佳实践，避免了多表 Join 的性能损耗。
*   **调试建议**: 如果发现数据查不到，请检查 `AllowedOrgIds` 是否包含了预期的 `OrgId`，或者 `ScopeMode` 是否正确。
