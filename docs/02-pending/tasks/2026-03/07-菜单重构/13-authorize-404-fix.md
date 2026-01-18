# 角色授权页面 404 及权限分配 UX 优化方案

## 1. 问题回顾
1.  **404 错误**：校管账号访问角色授权页面（`/manager/role/authorize/:id`）时提示 404。原因是校管角色缺失该页面的访问权限，导致前端路由未注册。
2.  **权限分配 UX 问题**：在角色权限分配树中，“角色授权”作为一个独立的子树节点出现，与“新增”、“修改”、“删除”等作为父节点复选框（Resource/Action）的形式不一致，用户体验割裂。

## 2. 解决方案
为了统一用户体验，我们将“角色授权”权限从独立的树节点改为“角色管理”菜单下的一个操作资源（Resource），使其在权限分配界面表现为一个复选框（Action Checkbox）。

### 2.1 后端调整
1.  **ActionType 枚举扩展**：
    - 在 `ActionType` 枚举中新增 `Auth` (授权) 类型。
2.  **菜单资源定义更新**：
    - 修改“角色管理”菜单的 `Resource` 字段，追加 `auth` 动作。
    - 确保 `auth` 动作生成的权限字符串为 `system:role:auth`，与 `Permissions.System.Role.Auth` 常量保持一致。
3.  **权限树生成逻辑优化** (`ManagerMenuService.cs`)：
    - **恢复隐藏过滤**：在 `QueryListByRoleIdAsync` 中恢复 `.Where(x => !x.IsHidden == false)` 过滤条件，确保“角色授权”等隐藏菜单不会作为树节点显示。
    - **自动注入资源**：为了兼容现有数据库数据（无需手动更新 DB），在代码中添加逻辑：若菜单为 `sys_role` 且缺少 `Auth` 资源，自动在内存中追加 `Auth` 动作。

### 2.2 效果验证
1.  **权限分配界面**：
    - “角色授权”树节点消失。
    - “角色管理”节点右侧新增“授权”复选框。
2.  **功能访问**：
    - 勾选“授权”复选框并保存后，校管角色获得 `system:role:auth` 权限。
    - 校管账号登录后，后端返回包含 `sys_role_auth` 菜单的数据（因为拥有权限）。
    - 前端成功注册 `/manager/role/authorize/:id` 路由，访问不再报 404。

## 3. 代码变更摘要
- **`ActionType.cs`**: 新增 `Auth` 成员。
- **`MenuSeeder.Data.cs`**: 更新 `sys_role` 种子数据，添加 `auth` 资源。
- **`ManagerMenuService.cs`**:
    - 恢复 `IsHidden` 过滤。
    - 添加 `sys_role` 自动注入 `Auth` 资源的补丁逻辑。

此方案在修复 404 问题的同时，显著优化了权限管理的交互体验。
