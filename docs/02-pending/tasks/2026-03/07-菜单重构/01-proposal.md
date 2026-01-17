# 后台菜单与权限体系重构方案 (深度重构版)

## 1. 核心目标
**"彻底重构，长痛不如短痛"**
将当前的 "菜单管理" 升级为标准的 "RBAC 权限管理体系"，作为通用的技术资产沉淀。彻底解决以下痛点：
1.  **权限标识脆弱**：移除 `Controller` + `Resource` 的字符串拼凑逻辑，改为**显式、唯一的权限标识符 (Permission Key)**（如 `system:user:view`）。
2.  **树形结构低效**：引入 `Materialized Path` (物化路径)，实现高效的菜单树查询与级联操作。
3.  **开发体验割裂**：实现 "代码即权限" —— 权限点定义在代码中（Attribute/Const），自动同步到数据库，无需手动维护 Seeder 中的字符串。

## 2. 架构设计

### 2.1 权限标识符设计 (Permission Key)
采用冒号分隔的层级结构：`{Module}:{Entity}:{Action}`
示例：
- `system:user:view` (查看用户)
- `content:article:edit` (编辑文章)
- `content:article:audit` (审核文章)

**代码常量定义建议**：
为了避免硬编码字符串，建议在 `Common.Constants` 中使用嵌套类结构定义权限常量：

```csharp
namespace Common.Constants
{
    public static class Permissions
    {
        public static class System
        {
            public const string Root = "system:root";
            
            public static class User
            {
                public const string View = "system:user:view";
                public const string Add = "system:user:add";
                public const string Edit = "system:user:edit";
                public const string Delete = "system:user:delete";
            }
            
            public static class Role
            {
                public const string View = "system:role:view";
                // ...
            }
        }
        
        public static class Content
        {
            // ...
        }
    }
}
```

### 2.2 实体模型变更 (Domain Layer)

#### A. 菜单实体 (`ManagerMenus`) - 支持动态路由
为了实现 **"后端驱动路由 (Backend-Driven Routing)"**，彻底移除前端 `router/modules` 下的硬编码配置，需扩充以下字段：

```csharp
public class ManagerMenus : CategoryEntity<int>
{
    // --- 基础信息 ---
    // Name (继承): 作为内部唯一标识 (如 system.user)
    // Code (继承): 映射为 RouteName (Vue路由名称, 如 SystemUser)
    
    // --- 路由配置 (前端核心) ---
    [StringLength(256)]
    public string? Path { get; set; }       // 路由路径 (如 /system/user 或 :id) - 对应原本的 LinkUrl
    
    [StringLength(256)]
    public string? Component { get; set; }  // 组件路径 (如 view/system/user/index.vue, Layout, ParentView)
    
    [StringLength(256)]
    public string? Redirect { get; set; }   // 重定向路径
    
    // --- 视觉与交互 ---
    [StringLength(128)]
    public string? Title { get; set; }      // 菜单标题 (国际化Key或直接显示)
    
    [StringLength(128)]
    public string? Icon { get; set; }       // 菜单图标
    
    [StringLength(50)]
    public string? ActiveMenu { get; set; } // 侧边栏高亮路径 (用于详情页高亮父级菜单)
    
    [StringLength(20)]
    public string? Badge { get; set; }      // 徽标 (如 "New", "Hot", "12")
    
    // --- 状态控制 ---
    public bool IsHidden { get; set; } = false;    // 是否隐藏 (不显示在菜单栏，但路由可访问)
    public bool IsKeepAlive { get; set; } = true;  // 是否缓存组件状态
    public bool IsAffix { get; set; } = false;     // 是否固定在 TagsView
    public bool IsFull { get; set; } = false;      // 是否全屏 (不显示Layout)
    
    // --- 权限控制 ---
    [StringLength(100)]
    public string? Permission { get; set; } // 权限标识 (system:user:view)
    
    // --- 系统保护 ---
    public bool IsSystem { get; set; } = false; // 系统内置菜单 (禁止删除，禁止修改关键结构字段)
}
```

#### B. 字段编辑策略 (System Protection)
为了防止误操作导致系统崩溃，采用 **"分级编辑策略"**：
1.  **系统菜单 (`IsSystem=true`)**：
    *   **锁定字段**：`Name` (标识), `Code` (路由名), `Path` (路由地址), `Component` (组件), `Permission` (权限)。这些字段与代码强耦合，仅允许通过 **Seeder (代码)** 更新。
    *   **开放字段**：`Title` (标题), `Icon` (图标), `SortOrder` (排序), `IsHidden` (显示状态), `IsKeepAlive` (缓存), `Badge` (徽标)。
2.  **自定义菜单 (`IsSystem=false`)**：
    *   允许编辑所有字段。

#### C. 内容管理的多态权限 (Polymorphic Permission)
针对 **"同一套代码，不同业务模块"** (如新闻/图片管理复用 ArticleController) 的场景：
*   **策略**：通过 `Route Meta` 或 `Permission Key` 进行区分。
*   **实现**：
    *   **新闻管理菜单**：Permission = `content:news:view`，参数 `type=news`。
    *   **图片管理菜单**：Permission = `content:image:view`，参数 `type=image`。
*   **后端鉴权**：在 Controller 中不写死权限，而是根据请求参数或动态上下文判断；或者简单地定义两组 Permission 常量，分别应用到不同的菜单记录上。前端组件根据 `$route.meta.permission` 动态判断按钮显隐。

### 2.3 权限过滤器重构 (`PermissionAuthorizeAttribute`)
废弃旧的 `[AuthorizeFilter("Controller", ActionType.View)]`，引入通用的权限过滤器。

```csharp
// 使用方式：[PermissionAuthorize(Permissions.System.User.View)]
public class PermissionAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public string Permission { get; }
    
    public PermissionAuthorizeAttribute(string permission)
    {
        Permission = permission;
    }
    
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // 1. 获取当前用户 Claims
        // 2. 检查是否存在名为 "permission" 且值为 Permission 的 Claim
        // 3. 如果没有，返回 403 Forbidden
    }
}
```

## 3. 详细设计优化与缺陷修正

1.  **旧数据兼容性**：
    - 旧的 `Controller` + `Resource` 方式在过渡期可能需要保留，但在新 Attribute 生效后应尽快移除。
    - **修正**：在数据库层面，可以暂时保留旧字段（标记为 Obsolete），但新逻辑只读取 `Permission` 字段。

2.  **菜单与权限的一对多关系**：
    - 一个菜单可能对应多个权限点吗？通常菜单只对应 "进入页面" 的权限。页面内的按钮权限由前端控制显示，后端接口控制执行。
    - **设计明确**：`ManagerMenus.Permission` 字段仅控制**菜单的可见性**。

3.  **唯一标识符 (Unique Key)**：
    - `CategoryEntity.Code` 应该存储什么？
    - **建议**：存储菜单的逻辑编码（如 `system.user`），用于前端路由查找或配置引用，而不直接使用 `Permission` 字符串（虽然两者往往一致，但解耦更灵活）。

## 4. 数据清洗与 Seeder 重构方案

### 引入 `MenuNode` 构建器
为了解决手动维护 `ParentId` 和 `Path` 的痛苦，在 Seeder 中引入一个辅助类 `MenuNode`，用于构建树形结构，最后递归生成实体列表。

```csharp
public class MenuNode
{
    public string Title { get; set; }
    public string Code { get; set; }       // 对应 CategoryEntity.Code
    public string Permission { get; set; } // 对应 Permission
    public string LinkUrl { get; set; }
    public string Icon { get; set; }
    public List<MenuNode> Children { get; set; } = new();
    public List<string> Buttons { get; set; } = new(); // 页面内的按钮权限，如 Add, Edit

    public MenuNode(string title, string code, string permission, string linkUrl = "", string icon = "")
    {
        Title = title; Code = code; Permission = permission; LinkUrl = linkUrl; Icon = icon;
    }

    public MenuNode AddChild(MenuNode child)
    {
        Children.Add(child);
        return this;
    }
    
    // 转换方法：递归生成 ManagerMenus 实体，自动计算 Path 和 Level
    public List<ManagerMenus> ToEntities(int startId = 100, int? parentId = 0, string parentPath = "/") { ... }
}
```

**种子数据定义示例**：
```csharp
var sysRoot = new MenuNode("系统管理", "system", Permissions.System.Root, icon: "iconfont icon-setting")
    .AddChild(new MenuNode("用户管理", "system.user", Permissions.System.User.View, "/manager/user/list")
        .AddButtons("add", "edit", "delete", "reset_pwd")) 
    .AddChild(new MenuNode("角色管理", "system.role", Permissions.System.Role.View, "/manager/role/list")
        .AddButtons("add", "edit", "delete", "auth"));
```

## 5. 前端适配方案 (Admin)

1.  **路由配置 (`admin/src/router`)**：
    - 路由 `meta.auth` 字段更新为 Permission Key。
    - 示例：`meta: { title: '用户管理', auth: 'system:user:view' }`。

2.  **菜单组件 (`TreeMenu.vue`)**：
    - 绑定 `v-if="$common.hasPermission(item.permission)"` 实现双重校验。
    - 路由跳转依然依赖 `path`，但权限控制依赖 `permission`。

3.  **授权组件 (`authorize.vue`)**：
    - **重构重点**：将 "菜单+资源复选框" 统一为 "权限树"。
    - 树节点包含：菜单权限节点 + 按钮权限节点（作为叶子）。
    - 统一使用 `el-tree` 展示，数据源由后端 `GetPermissionTree` 统一返回。

4.  **编辑组件 (`edit.vue`)**：
    - 移除 `Controller`/`Resource` 输入。
    - 新增 `Permission` 选择/输入框。

## 6. 分阶段重构路径 (Roadmap)

为了确保系统稳定性，建议按以下阶段进行重构：

### Phase 1: 核心基础建设 (Foundation)
- [ ] **定义常量**：在 `Common` 层建立 `Permissions` 嵌套类常量。
- [ ] **基建代码**：实现 `PermissionAuthorizeAttribute`。
- [ ] **实体升级**：`ManagerMenus` 继承 `CategoryEntity`，添加 `Permission` 字段。
- [ ] **数据库变更**：生成 Migration 并应用（保留旧数据字段以防回滚）。

### Phase 2: 数据迁移与种子重构 (Data Migration)
- [ ] **Seeder 重写**：使用 `MenuNode` 构建器重写 `MenuSeeder`。
- [ ] **数据重置**：在开发环境 Truncate 菜单表，重新运行 Seeder 生成带 Path 的新数据。
- [ ] **验证**：确保生成的树形结构（Path, Level）正确无误。

### Phase 3: 后端逻辑适配 (Backend Logic)
- [ ] **批量替换**：使用脚本将 Controller 中的 `[AuthorizeFilter]` 替换为 `[PermissionAuthorize]`。
- [ ] **服务层调整**：修改 `ManagerMenuService`，适配 `CategoryEntity` 的树形查询逻辑（使用 `Path` 过滤而非递归）。
- [ ] **接口升级**：更新 `GetTree` 和 `GetPermissionTree` 接口，返回包含 `permission` 的新结构。

### Phase 4: 前端深度适配 (Frontend)
- [ ] **组件修改**：依次修改 `TreeMenu`, `edit.vue`, `list.vue`。
- [ ] **授权页重构**：重写 `authorize.vue`，对接新的权限树接口。
- [ ] **全局指令**：更新 `v-auth` 指令的校验逻辑。

### Phase 5: 清理与验收 (Cleanup)
- [ ] **回归测试**：验证所有菜单访问、按钮点击、角色授权功能。
- [ ] **代码清理**：移除旧的 `AuthorizeFilter` 及相关常量。
- [ ] **数据库清理**：移除 `Controller`, `Resource` 等废弃字段。

---
**注**：本方案设计为通用技术标准，不仅适用于当前项目，也可作为后续微服务或新项目的权限系统模版。
