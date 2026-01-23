# 用户信息不存在问题分析报告

## 1. 问题描述
访问 `/account/manager/info` 接口时，返回 400 错误，提示“用户不存在或已删除，请重试”。
- **Request**: `GET /account/manager/info`
- **Response**: `{ "code": 40000, "message": "用户不存在或已删除，请重试", ... }`
- **现象**: 无论是超级管理员 (`SuperAdmin`) 还是校级管理员 (`SchoolAdmin`)，均报此错。

## 2. 核心原因分析

经过对代码的深入分析，确认问题的根本原因是 **`AppDbContext` 的数据权限上下文属性未被正确填充**，导致全局查询过滤器（Global Query Filter）错误地拦截了数据。

### 2.1. 代码链路分析
1.  **控制器逻辑** (`ManagerController.cs`):
    ```csharp
    int userId = _userService.GetUserId();
    // 查询 Managers 表，条件是 UserId == 当前用户ID
    var model = await _managerService.QueryAsync<Managers>(x => x.UserId == userId, ...)
        ?? throw new ResponseException("用户不存在或已删除，请重试");
    ```

2.  **全局查询过滤器** (`AppDbContext.cs`):
    `Managers` 实体配置了如下过滤器：
    ```csharp
    modelBuilder.Entity<Managers>().HasQueryFilter(e =>
        BypassQueryFilters
        || IsSuperAdmin
        || ScopeMode == DataScopeMode.All
        || (ScopeMode == DataScopeMode.Self && (e.CreateId == CurrentUserId || e.UserId == CurrentUserId))
        || ...
    );
    ```
    该过滤器严重依赖 `AppDbContext` 实例的 `CurrentUserId`, `IsSuperAdmin`, `ScopeMode` 等属性。

3.  **中间件缺失赋值** (`DataScopeMiddleware.cs`):
    该中间件负责计算当前用户的权限信息（UserId, OrgId, ScopeMode 等），并将它们存入 `HttpContext.Items`。
    **但是，它忘记了将这些值赋值给注入的 `AppDbContext` 实例！**

    ```csharp
    // DataScopeMiddleware.cs 现状
    public async Task InvokeAsync(HttpContext context, IUserService userService, AppDbContext dbContext, ...)
    {
        // ... 计算 userId, isSuperAdmin ...

        // 仅存入了 HttpContext.Items，AppDbContext 并不知情
        context.Items["CurrentUserId"] = userId;
        context.Items["IsSuperAdmin"] = isSuperAdmin;
        // ...

        // 缺失了如下关键代码：
        // dbContext.CurrentUserId = userId;
        // dbContext.IsSuperAdmin = isSuperAdmin;
        // ...
    }
    ```

### 2.2. 故障复现逻辑
由于 `AppDbContext` 是 Scoped 生命周期（每请求单例），但没有任何代码向其属性赋值：
- `dbContext.CurrentUserId` 默认为 `0`。
- `dbContext.IsSuperAdmin` 默认为 `false`。
- `dbContext.ScopeMode` 默认为 `Self`。

当执行查询时：
- `BypassQueryFilters` = false
- `IsSuperAdmin` = false
- `ScopeMode` = Self
- 检查 `e.UserId == CurrentUserId` => `3 == 0` => **False**

因此，无论数据库中是否有数据，过滤器都会将结果过滤掉，导致查询返回 `null`，最终抛出“用户不存在”异常。

## 3. 解决方案

修改 `Web/Middlewares/DataScopeMiddleware.cs`，显式将计算出的上下文信息赋值给 `dbContext`。

### 3.1. 修复代码示例

```csharp
// 在 DataScopeMiddleware.cs 的 InvokeAsync 方法中添加：

// 1. 基础信息赋值
dbContext.CurrentUserId = userId;
dbContext.IsSuperAdmin = isSuperAdmin;
dbContext.CurrentUserName = userName;
dbContext.CurrentRoles = roles;
dbContext.CurrentRoleClaims = roleClaims.Select(c => $"{c.Type}:{c.Value}").ToList();

// 2. 组织与数据范围赋值
if (userId > 0)
{
    // ... 原有的查询 User 逻辑 ...
    if (user != null)
    {
        // ... 原有的计算 allowedOrgIds 逻辑 ...

        // 添加赋值
        dbContext.CurrentOrgId = user.OrgId;
        dbContext.ScopeMode = user.DataScope;
        dbContext.AllowedOrgIds = allowedOrgIds;
    }
}
```

## 4. 补充检查 (种子数据)

虽然核心原因是代码 Bug，但也建议检查种子数据是否完整。
- `SysUserSeeder.cs` 中包含 `Managers` 数据的生成逻辑。
- **注意**：如果数据库中已存在 `ApplicationUser` 但缺失 `Managers` 数据（例如在添加 Managers 功能前已运行过种子数据），Seeder 会直接跳过。
- **检查方法**：查询数据库 `Managers` 表是否有对应 `UserId` 的记录。如果没有，需手动补充或清除 `ApplicationUser` 表后重新运行 Seeder。

## 5. 结论
请优先实施 **3.1 修复代码示例** 中的变更，这能直接解决该问题。
