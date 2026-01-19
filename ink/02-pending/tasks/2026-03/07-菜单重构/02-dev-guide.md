# 菜单权限开发指南

## 1. 概述

本系统采用了基于角色的访问控制（RBAC）模型，结合动态路由加载机制，实现了细粒度的菜单与权限控制。菜单数据完全由后端管理，前端根据后端返回的菜单树动态生成路由。

## 2. 后端架构

### 2.1 核心组件

*   **Controller**: `API/Controllers/Manager/ManagerMenuController.cs`
    *   提供菜单的 CRUD 接口。
    *   `GetList`: 获取当前用户的菜单树（用于左侧导航）。
    *   `GetTree`: 获取完整的菜单树（用于菜单管理页面的树形展示）。
*   **Service**: `Services/Manager/ManagerMenuService.cs`
    *   核心逻辑实现。
    *   `QueryListAsync`: 根据当前用户角色 Claims 过滤菜单，构建树形结构。
    *   `TreeHelper`: 通用树形结构构建工具。
    *   **权限自动生成**: 针对配置了 `Permission` 的菜单，自动生成 CRUD 权限点（view, add, edit, delete 等），供角色授权使用。
*   **Security**:
    *   `API/Filters/PermissionAuthorizeAttribute.cs`: 标记在 Controller 或 Action 上的权限特性。
    *   `API/Handler/PermissionAuthorizationHandler.cs`: 自定义授权处理程序，验证用户 Claims 中是否包含请求所需的权限标识。
    *   **忽略大小写**: 权限验证逻辑默认忽略大小写（OrdinalIgnoreCase）。
*   **Data Seeder**: `DBFactory/Seeders/System/MenuSeeder.Data.cs`
    *   系统初始菜单数据配置。
    *   使用 `MenuNode` 辅助类构建树形结构，避免手动维护 ParentId。

### 2.2 权限标识规范

权限标识符采用冒号分隔的格式：`resource:module:action`。

*   示例：`system:user:view` (查看用户), `system:user:add` (新增用户)。
*   **自动后缀**: 在角色授权界面，系统会自动为配置了基础权限（如 `system:user:view`）的菜单生成子权限点。
    *   `system:user:view.view` (查看)
    *   `system:user:view.add` (新增)
    *   `system:user:view.edit` (编辑)
    *   `system:user:view.delete` (删除)

## 3. 前端架构

### 3.1 核心文件

*   **Store**: `admin/src/stores/permissionStore.js`
    *   `generateRoutes()`: 调用后端 API 获取菜单数据。
    *   **动态路由生成**: 将后端返回的组件路径（`component`）映射为前端组件对象。
    *   **扁平化处理**: 路由注册时将树形结构扁平化（根据需求），或保持嵌套。
*   **Router Guard**: `admin/src/router/index.js`
    *   全局路由守卫 `beforeEach`。
    *   判断用户是否已拉取过菜单（`hasMenus` 标志）。
    *   如果未拉取，触发 `permissionStore.generateRoutes()` 并动态 `router.addRoute()`。

## 4. 开发流程：新增一个功能模块

假设我们要新增一个“订单管理”模块。

### 步骤 1: 后端 - 定义菜单种子数据

在 `MenuSeeder.Data.cs` 中添加配置：

```csharp
// 1. 定义根节点（如果有）
var orderRoot = new MenuNode(600, "订单管理", "order_root", "order:root:view", "", "iconfont icon-order", "home/index.vue", "", "Order", "show") 
{ 
    SortId = 60 
};

// 2. 定义子节点
var orderList = new MenuNode(610, "订单列表", "order_list", "order:list:view", "/order/list", "", "order/list.vue", "/order/list", "Order", "show,view,edit,delete") 
{ 
    SortId = 10 
};

// 3. 挂载
orderRoot.AddChild(orderList);
rootList.Add(orderRoot);
```

*   **Id**: 唯一整数ID，建议按模块分段（如 600-699）。
*   **Code**: 唯一标识符。
*   **Permission**: 基础权限标识，如 `order:list:view`。
*   **Resource**: 定义该菜单拥有的操作按钮（view, add, edit, delete），用于生成授权界面的复选框。

### 步骤 2: 后端 - API 权限控制

在对应的 `OrderController` 中添加权限控制：

```csharp
[Route("api/[controller]/[action]")]
[ApiController]
public class OrderController : ControllerBase
{
    [HttpGet]
    [PermissionAuthorize("order:list:view.view")] // 对应查看权限
    public async Task<IActionResult> GetList() { ... }

    [HttpPost]
    [PermissionAuthorize("order:list:view.add")] // 对应新增权限
    public async Task<IActionResult> Add() { ... }
}
```

### 步骤 3: 前端 - 创建页面组件

在 `admin/src/views/` 下创建对应文件：
*   `order/list.vue`

### 步骤 4: 数据迁移

运行 Seeder 更新数据库中的菜单表：
```bash
dotnet run --seed
```

### 步骤 5: 角色授权

登录超级管理员账号，进入“角色管理”，为相关角色勾选新增加的“订单管理”权限。

## 5. 常见问题

*   **Q: 菜单不显示？**
    *   A: 检查 `IsHidden` 是否为 true，或当前用户角色是否拥有该菜单的 `view` 权限。
*   **Q: 报 403 无权限？**
    *   A: 检查 Controller 上的 `[PermissionAuthorize]` 字符串是否与数据库 `RoleClaims` 表中存储的一致（注意虽然代码逻辑忽略大小写，但建议保持全小写最佳实践）。
