# 菜单数据权限问题分析与修复

## 1. 问题描述
校管账号（非超级管理员）在编辑菜单、修改菜单状态或排序时，报错 `{"code":40000,"message":"数据100不存在或已删除"}`。
但在角色授权页面，校管账号已经拥有了“系统管理”及菜单管理的所有权限。

## 2. 原因分析
### 2.1 错误来源
错误信息 `数据xxx不存在或已删除` 通常由 Service 层在尝试获取实体失败时抛出。
例如在 `UpdateAsync` 方法中：
```csharp
var existing = await _context.Set<ManagerMenus>().FindAsync(menu.Id)
    ?? throw new ResponseException($"菜单[{menu.Id}]不存在");
```

### 2.2 核心原因：全局查询过滤器 (Global Query Filters)
1.  **实体继承关系**：
    `ManagerMenus` 继承自 `CategoryEntity<int>`，后者继承自 `FullAuditableEntity<TKey>`，最终继承自 `AuditableEntity<TKey>`。
2.  **隐式数据权限**：
    `AuditableEntity<TKey>` 实现了 `IDataScoped` 接口。
    ```csharp
    public abstract class AuditableEntity<TKey> : Entity<TKey>, IAuditableEntity, IDataScoped
    ```
3.  **EF Core 行为**：
    `AppDbContext` 会自动为所有实现 `IDataScoped` 的实体应用全局查询过滤器（Query Filter），限制用户只能查询到自己组织（OrgId）或自己创建（CreateId）的数据。
4.  **冲突点**：
    菜单数据（`ManagerMenus`）通常属于系统级配置（System Org 或 Super Admin 创建）。
    校管账号属于特定学校组织，因此在默认过滤器作用下，**看不到**这些系统级菜单数据。
    
    虽然校管账号拥有功能权限（Permission），但数据权限（Data Scope）将其拦截，导致 `FindAsync` 或 `FirstOrDefaultAsync` 返回 `null`。

## 3. 修复方案
由于菜单是系统公共资源，应当对所有拥有“菜单管理”功能权限的用户可见，而不应受组织架构的数据权限限制。

### 3.1 策略
在 `ManagerMenuService` 的相关方法中，显式禁用全局查询过滤器：
```csharp
if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;
```

### 3.2 代码变更
涉及文件：
- `server/IServices/Manager/IManagerMenuService.cs`
- `server/Services/Manager/ManagerMenuService.cs`
- `server/API/Controllers/Manager/ManagerMenuController.cs`

#### 变更详情
1.  **新增 `GetAsync` 方法**：
    专门用于获取菜单详情，并在内部启用 `BypassQueryFilters = true`。
    ```csharp
    public async Task<ManagerMenus?> GetAsync(int id)
    {
        _context = _contextFactory.CreateContext(WriteRoRead.Read);
        if (_context is AppDbContext appDb) appDb.BypassQueryFilters = true;
        return await _context.Set<ManagerMenus>().FindAsync(id);
    }
    ```

2.  **修正 `UpdateAsync`**：
    在更新前查询实体时，启用 `BypassQueryFilters = true`。

3.  **修正 `DeleteAsync`**：
    在查询待删除数据时，启用 `BypassQueryFilters = true`，并手动添加 `!IsDeleted` 过滤（因为 Bypass 会同时禁用软删除过滤）。

4.  **修正 `AddAsync`**：
    在校验 Code 唯一性时，启用 `BypassQueryFilters = true`，防止因看不见已存在的系统菜单而创建重复 Code。

5.  **更新 Controller**：
    将 `GetById`, `Update`, `Patch`, `Delete` 中调用的通用 `QueryAsync` / `ExistsAsync` 替换为新的 `GetAsync`，确保控制器层也能正确获取到数据。

## 4. 验证结果
修复后，校管账号（以及其他拥有菜单管理权限的角色）在编辑、修改状态、排序或删除菜单时，将不再受到数据权限的错误拦截，功能恢复正常。
