---
title: 内容管理动态权限设计规范
order: 5
lastUpdated: true
---

# 内容管理动态权限设计规范

## 1. 背景与问题

在内容管理（CMS）模块中，不同频道（如新闻资讯、图片分析、视频专区、资料下载）虽然在业务逻辑上共用同一套后端控制器（如 `ArticleController`），但在权限控制上要求严格隔离。即：

- 拥有“新闻资讯”权限的管理员，不能操作“图片分析”的内容。
- 传统的静态权限定义（如 `article:view`）无法区分具体频道，导致权限混淆。
- 之前尝试通过 `Resource` 字段进行兜底（如 `@1`）的方式不够灵活，且不符合标准 RBAC 模型的 `Permission` 字符串匹配逻辑。

## 2. 解决方案：动态权限模板 + 上下文解析

采用 **动态权限模板** 配合 **自定义授权过滤器（PermissionAuthorizeAttribute）** 的方案，在运行时根据请求上下文（Route/Query）动态解析最终需要的权限字符串。

### 2.1 核心设计

1. **后端定义**：在代码中使用带有占位符的权限模板，例如 `article:channel_{channelId}:view`。
2. **授权过滤器**：拦截请求，提取 URL 中的 `channelId` 参数，将模板替换为具体值（如 `article:channel_1:view`）。
3. **前端菜单**：在菜单配置中直接配置具体的频道权限（如 `article:channel_1:view`），无需感知后端的模板逻辑。

## 3. 实现细节

### 3.1 权限常量定义 (`Permissions.cs`)

权限定义分为两部分：

1. **动态模板**：供控制器使用，包含 `{channelId}` 占位符。
2. **具体频道常量**：供系统初始化、种子数据或特定逻辑使用，明确列出每个频道的权限树。

```csharp
public static class Article
{
    // 1. 动态模板 (Controller使用此常量)
    public static class Dynamic
    {
        public const string View = "article:channel_{channelId}:view";
        public const string Add = "article:channel_{channelId}:add";
        public const string Edit = "article:channel_{channelId}:edit";
        public const string Delete = "article:channel_{channelId}:delete";
        public const string Audit = "article:channel_{channelId}:audit";
    }

    // 2. 具体频道常量 (用于文档/种子数据/前端菜单参考)
    public static class News // Channel 1
    {
        public const string View = "article:channel_1:view";
        // ...

        // 子模块权限 (类别、标签等)
        public static class Category {
             public const string View = "article:channel_1:cat:view";
             // ...
        }
    }

    // ... Photo (Channel 2), Video (Channel 3), Down (Channel 4)
}
```

### 3.2 授权过滤器逻辑 (`PermissionAuthorizeAttribute.cs`)

过滤器增强了对 `{channelId}` 占位符的支持：

```csharp
// 核心逻辑伪代码
string effectivePermission = Permission; // 获取 Attribute 传入的 "article:channel_{channelId}:view"

if (effectivePermission.Contains("{channelId}"))
{
    // 优先从路由参数获取 (RouteData)
    if (context.RouteData.Values.TryGetValue("channelId", out var channelIdObj))
    {
        effectivePermission = effectivePermission.Replace("{channelId}", channelIdObj.ToString());
    }
    // 其次从查询参数获取 (QueryString)
    else if (context.HttpContext.Request.Query.TryGetValue("channelId", out var channelIdQuery))
    {
         effectivePermission = effectivePermission.Replace("{channelId}", channelIdQuery.ToString());
    }
    else
    {
        // 无法确定频道上下文，拒绝访问
        throw new ForbiddenException("无法确定当前操作的频道上下文(ChannelId)");
    }
}

// 后续进行标准的权限检查
// Check(user, effectivePermission)
```

### 3.3 控制器适配 (`ArticleController.cs`)

所有涉及频道隔离的接口，必须在路由中包含 `channelId` (Route 或 Query 均可)，并使用动态权限模板。

```csharp
[Route("admin/article")]
public class ArticleController : ControllerBase
{
    // 方式1：Route参数 (推荐)
    [HttpGet("{channelId}/{id}")]
    [PermissionAuthorize(Permissions.Article.Dynamic.View)] // 模板
    public async Task<IActionResult> GetById([FromRoute] long id) { ... }

    // 方式2：Query参数 (兼容)
    [HttpGet("view/{top}")] // 需改为 view/{channelId}/{top} 以支持严格隔离，或者在Query中传
    [PermissionAuthorize(Permissions.Article.Dynamic.View)]
    public async Task<IActionResult> GetList([FromQuery] int channelId) { ... }
}
```

**注意**：对于共用的子控制器（如 `ArticleCategoryController`），同样适用此规则。

## 4. 前端菜单配置规范

前端在配置菜单权限时，**不使用**动态模板，而是配置**解析后**的具体权限字符串。

| 菜单名称 | 对应频道ID | 权限标识 (Permission) | 备注 |
| :--- | :--- | :--- | :--- |
| 新闻资讯 | 1 | `article:channel_1:view` | 对应 News |
| ├─ 发布管理 | 1 | `article:channel_1:add` | |
| ├─ 栏目分类 | 1 | `article:channel_1:cat:view` | 子模块 |
| 图片分析 | 2 | `article:channel_2:view` | 对应 Photo |
| 视频专区 | 3 | `article:channel_3:view` | 对应 Video |
| 资料下载 | 4 | `article:channel_4:view` | 对应 Down |

## 5. 常见问题排查

1. **Resource=@1 问题**：
   - **旧状**：旧代码可能依赖 `Resource` 字段传递频道ID，并使用 `ResourceAuth` 逻辑。
   - **现状**：新方案完全依赖 `Permission` 字符串匹配。确保 `sys_role_menu` 表中存储的是完整的权限字符串（如 `article:channel_1:view`），后端即可自动校验。

2. **路由参数缺失**：
   - 如果接口报 "无法确定当前操作的频道上下文"，请检查前端请求 URL 是否正确包含了 `channelId` (例如 `/admin/article/1/123` 中的 `1`)。

3. **子模块权限**：
   - 类别（Category）、标签（Label）、评论（Comment）等子模块也已实现隔离。例如新闻类别的权限是 `article:channel_1:cat:view`，而不是通用的 `article:category:view`。

## 6. 扩展新频道

如果需要新增一个“产品中心”频道 (ID=5)：

1. 在 `Permissions.cs` 中补充 `Product` 静态类定义（可选，仅方便引用）。
2. 后端控制器无需修改代码（自动支持 `{channelId}` 替换）。
3. 数据库/前端菜单配置 `article:channel_5:view` 即可生效。
