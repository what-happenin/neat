# 角色授权页面权限动态显示与规范化实施报告

## 1. 背景与目标
原系统存在以下问题：
1.  **权限显示僵化**：角色授权页面所有菜单均显示 5 个固定权限（Show, View, Add, Edit, Delete），无法根据业务需求（如只读日志）灵活配置。
2.  **字段语义污染**：`ManagerMenus.Resource` 字段被混用于存储“权限列表”和“频道绑定信息（如 `Article@1`）”，导致无法直接利用该字段配置权限。
3.  **权限命名不规范**：权限标识存在 `list` 与 `view` 混用的情况（如 `member:template:list` vs `system:user:view`）。
4.  **代码硬编码**：Seeder 中存在大量硬编码的权限字符串，维护成本高且容易出错。

本次重构旨在彻底解决上述问题，实现权限的动态配置与代码的规范化。

## 2. 实施方案详解

### 2.1 数据库字段清洗与复用 (Resource Field)
**问题**：`Resource` 字段被标记为 `[Obsolete]`，且部分旧数据存储了频道绑定信息（如 `Article@1`）。
**解决方案**：
1.  **移除过期标记**：恢复 `ManagerMenus.Resource` 字段的正式地位，明确其用途为“配置该菜单支持的权限操作列表”。
2.  **清洗污染数据**：在 `MenuNode.cs` (Seeder 辅助类) 中增加清洗逻辑。
    *   **逻辑**：当检测到 `Resource` 包含 `@` 时，提取 `ChannelId` 并将 `Resource` 置为 `null`。
    *   **效果**：彻底分离了“频道绑定”与“权限配置”的语义。

### 2.2 业务逻辑动态化 (Dynamic Permission Loading)
**修改文件**：`server/Services/Manager/ManagerMenuService.cs`
**变更**：
*   **弃用硬编码**：移除了默认返回 5 个固定权限的逻辑。
*   **动态解析**：优先读取 `ManagerMenus.Resource` 字段。
    *   若 `Resource` 为空：回退到默认策略（5 个权限），保证兼容性。
    *   若 `Resource` 有值（如 `"show,view,delete"`）：解析并仅返回指定的权限点。
*   **智能生成权限串**：
    *   `Show/View` -> 映射为基础权限 (e.g., `system:log:view`)
    *   `Add/Edit` -> 自动替换后缀 (e.g., `system:log:view` -> `system:log:add`)
    *   非标准结尾 -> 自动追加后缀 (e.g., `system:root` -> `system:root:add`)

### 2.3 权限标识规范化 (Normalization)
**修改文件**：`server/Common/Constants/Permissions.cs`
**变更**：统一使用 `resource:module:action` 格式，修正了不一致的命名。
*   **修正前**：`member:template:list`, `team:list`
*   **修正后**：`member:template:view`, `team:info:view`
*   **新增常量**：补全了 `Jobs`, `FileAsset`, `OpenApi`, `DevTool` 等缺失的权限常量类。

### 2.4 代码优化 (Refactoring)
**修改文件**：`server/DBFactory/Seeders/System/MenuSeeder.Data.cs`
**变更**：
*   **消除魔法字符串**：将所有硬编码的权限字符串（如 `"system:user:view"`）替换为 `Permissions.cs` 中的常量引用。
*   **显式配置权限**：为日志、文件管理等只读模块显式配置了 `Resource = "show,view,delete"`，确保前端不显示无用的“新增/修改”按钮。

## 3. 变更文件清单

| 文件路径 | 修改内容 |
| :--- | :--- |
| `Common/Constants/Permissions.cs` | 规范化权限常量，补全缺失定义 |
| `Model/Entities/Manager/ManagerMenus.cs` | 移除 `Resource` 的 `[Obsolete]` 标记 |
| `DBFactory/Seeders/System/MenuNode.cs` | 增加 `Resource` 字段清洗逻辑 |
| `Services/Manager/ManagerMenuService.cs` | 实现基于 `Resource` 的动态权限加载 |
| `DBFactory/Seeders/System/MenuSeeder.Data.cs` | 使用常量替换硬编码，配置具体菜单权限 |

## 4. 验证与预期结果

### 4.1 验证步骤
1.  运行数据库 Seeder 更新菜单数据。
2.  登录管理后台，进入“角色管理” -> “授权”。
3.  查看不同模块的权限勾选框。

### 4.2 预期结果
*   **系统日志**：仅显示 `查看`、`显示`、`删除`（无新增、修改）。
*   **任务中心**：显示 `查看`、`显示`、`新增`、`修改`、`删除`。
*   **内容管理**（原污染数据）：清洗后默认显示全套权限（兼容性）。
*   **代码层面**：所有权限引用均强类型化，编译期可检查拼写错误。
