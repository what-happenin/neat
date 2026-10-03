---
title: 菜单权限开发指南
lastUpdated: true
---

# 菜单权限开发指南

本文说明 Neat 当前唯一的权限校验机制：接口侧用 `[PermissionAuthorize]` 声明「权限码」，菜单与角色授权侧维护同一套权限码，两者按字符串严格对应。**旧的 `AuthorizeFilterAttribute`（`Resource` + `ActionType` 拼接式权限）已随权限双轨收口一并删除**，新代码不要再用它；`ActionType` 枚举目前只服务于菜单的「可选动作清单」，不再参与接口鉴权。

> **一句话结论**：接口写 `[PermissionAuthorize(权限码)]`，权限码定义在 `Core/Constants/Permissions.*.cs`，菜单里配同一个码，角色授权界面勾选即生效。

---

## 1. 权限模型 (Model)

权限码统一为 **小写 + 冒号分隔** 的 `模块:资源:动作` 形式（如 `system:user:view`、`article:channel_1:add`）。它同时被三处使用，任何一处写错都会导致「明明授权了却 403」：

- **接口声明**：控制器方法上的 `[PermissionAuthorize(...)]`，是校验的期望值。
- **菜单配置**：`ManagerMenus.Permission` 存该菜单的**基础读取权限**（可含 `{channelId}` 占位符），`ManagerMenus.Resource` 存可选动作清单（如 `Show,View,Add,Edit,Delete`）。
- **角色授权**：`PUT /admin/manager/role/{id}/authorize` 写入的 `menuIds` 即权限码，落到角色的 `Permission` Claim 上，并在签发 JWT 时写入 Token。

校验实现位于 `server/src/Web/Filters/PermissionAuthorizeAttribute.cs`，规则为：未认证 → 401；`SuperAdmin` 角色直通；其余按用户 Claim 值严格匹配（忽略大小写）→ 不匹配返回 **403**。

---

## 2. 给接口加权限 (Controller)

先到 `server/src/Core/Constants/Permissions.<模块>.cs` 定义或复用常量，再在方法上引用常量（**不要在控制器里写裸字符串**）。

```csharp
[HttpPost]
[PermissionAuthorize(Permissions.System.User.Add)]
public async Task<IActionResult> Add([FromBody] ManagersEditDto modelDto) { }
```

常用动作与 HTTP 方法的对应关系：

| 动作常量 | 权限码示例 | 典型 HTTP 方法 |
| :--- | :--- | :--- |
| `View` | `system:user:view` | GET |
| `Add` | `system:user:add` | POST |
| `Edit` | `system:user:edit` | PUT / PATCH |
| `Delete` | `system:user:delete` | DELETE |

> **要点**：一个控制器只挂 `[Authorize]`（不带权限码）等于「登录即可访问」。`SysOrgController` 目前就是这种粗粒度控制；若需要细粒度，务必补 `[PermissionAuthorize]`。

---

## 3. 动态权限模板 (Dynamic Permission)

当同一批接口需要按上下文（如站点频道）隔离权限时，权限码里保留占位符，由过滤器按请求解析后再校验。`ArticleController` 即采用此方案。

```csharp
public static class Dynamic
{
    public const string View = "article:channel_{channelId}:view";
    public const string Add = "article:channel_{channelId}:add";
}

// 控制器：路由里带 channelId，权限按频道隔离
[HttpGet("{channelId}/{id}")]
[PermissionAuthorize(Permissions.Article.Dynamic.View)]
public async Task<IActionResult> GetById([FromRoute] long id) { }
```

占位符解析规则（与实现保持一致）：

- 支持**任意参数名**（`{channelId}`、`{id}` 等），不只针对频道。
- 取值顺序：**路由参数 → 查询参数**。
- 解析不到时**直接拒绝（403）**，不会退化成「把模板当权限码去比对」——这是刻意的安全选择。
- 前端菜单里配置的是**解析后的具体权限码**（如 `article:channel_1:view`），无需感知模板。

---

## 4. 菜单与角色授权 (Menu & Role)

给菜单配权限时，`Permission` 写**基础读取权限**，其余动作由 `Resource` 列驱动生成，无需逐条配置：

- 频道级菜单：`Permission = article:channel_{channelId}:view`，`Resource = Show,View,Add,Edit,Audit,Delete`，系统会按菜单的 `ChannelId` 解析出 `article:channel_1:add` 等具体码。
- 普通菜单：`Permission = system:user:view`，`Resource = Show,View,Add,Edit,Delete`；角色授权界面据此生成「查看/新增/修改/删除」勾选项。

> **注意**：角色授权接口会**丢弃**不符合 `^[a-z0-9_:]+$` 的权限点。若把旧的 `Site.Show`、`Article@1.Show,View` 之类写法存进菜单，界面上即使勾选也无法生效——迁移时必须改成新格式。

---

## 5. 常见问题 (Troubleshooting)

- **提示「您没有权限执行此操作」（403）**：确认角色已勾选该权限点；确认接口上的权限码与菜单里的基础权限码完全一致；确认用户重新登录过（权限在签发 JWT 时写入 Claim，旧 Token 不会自动刷新）。
- **提示「无法确定当前操作的上下文参数(xxx)」（403）**：该接口使用了动态模板，但请求里没有携带对应参数（路由或 Query 任一即可），补上即可。
- **菜单勾选项显示不完整**：检查 `ManagerMenus.Resource` 是否包含期望的动作；留空时系统回退为 `Show,View,Add,Edit,Delete`。
- **超级管理员也 403**：`SuperAdmin` 角色名直通逻辑依赖 JWT 中的角色 Claim，检查该用户的角色绑定；若属实，请确认没有把接口改成了非 `[PermissionAuthorize]` 的自定义校验。

## 参考资料 (References)

- 过滤器实现：`server/src/Web/Filters/PermissionAuthorizeAttribute.cs`（校验顺序与占位符解析）。
- 权限码常量：`server/src/Core/Constants/Permissions.*.cs`（按模块拆分，`Permissions.System.cs` / `Permissions.Article.cs` 等）。
- 动态权限设计规范：[内容管理动态权限设计规范](../../../architecture/template/content-permission-guidelines.md)。
