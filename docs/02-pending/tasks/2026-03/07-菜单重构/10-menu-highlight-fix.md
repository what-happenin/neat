# 菜单高亮显示问题分析与修复

## 1. 问题描述
用户反馈部分菜单在选中时，父级菜单（或当前菜单）未正确高亮。
- **失效案例**：管理员菜单、广告位管理、地区管理。
- **正常案例**：审计日志、在线学习下的菜单、角色管理（特定情况下）。

## 2. 原因分析

### 2.1 前端逻辑分析
查看 `TreeMenu.vue` 的 `selectUrl` 方法：

```javascript
// c:\Users\hongj\source\my-projects\neat\admin\src\components\control\TreeMenu.vue

const selectUrl = (list, href) => {
    // ...
    for (const item of list) {
        // ...
        // 关键判断条件：要求必须是叶子节点（无子节点）才进行 URL 匹配
        if ((!item.children || item.children.length === 0) && currentPath === targetPath) {
            item.isSelected = true
            expandParents(datas.listData, item)
            return true
        }
        // ...
    }
    return false
}
```

### 2.2 数据结构对比
通过分析 `MenuSeeder.Data.cs`，发现失效菜单与正常菜单的结构差异：

1.  **失效菜单（拥有隐藏子节点）**：
    - **管理员菜单** (`/manager/list`)：包含子节点“管理员编辑” (`/manager/edit`)。
    - **地区管理** (`/setting/area/list`)：包含子节点“地区编辑” (`/setting/area/edit`)。
    - **广告位管理** (`/apply/advert/list`)：包含子节点“广告位编辑” (`/apply/advert/edit`)。
    - 由于这些菜单在数据结构上拥有 `children`（即使 `IsHidden=true`，API 通常也会返回完整树结构或由前端过滤显示），`TreeMenu.vue` 将其视为**非叶子节点**，跳过了 URL 匹配。

2.  **正常菜单（纯叶子节点）**：
    - **审计日志** (`/manager/log/list`)：在 Seeder 中未定义任何子节点。
    - **在线学习**（如课程管理）：在 Seeder 中未定义子节点（如编辑页未作为子菜单添加）。
    - 因此它们满足 `!item.children` 条件，URL 匹配成功。

3.  **角色管理（特例）**：
    - 角色管理拥有子节点“角色授权”。
    - 用户反馈其“高亮正常”，推测是因为测试账号（校管）**没有分配“角色授权”的权限**。后端 API 过滤掉了无权限的子节点，导致“角色管理”在前端变成了叶子节点，从而匹配成功。

## 3. 解决方案
修改 `TreeMenu.vue` 的匹配逻辑，**移除对叶子节点的强制限制**。只要菜单项的 URL 与当前路由匹配，即认为选中该菜单。

### 修改代码
```javascript
// 修改前
if ((!item.children || item.children.length === 0) && currentPath === targetPath)

// 修改后
if (currentPath === targetPath)
```

这样既能匹配纯叶子节点，也能匹配拥有隐藏子节点（如列表页+编辑页结构）的父级菜单节点。由于目录型菜单（如“系统管理”）通常没有 `href` 或 `href` 为空，不会误匹配。
