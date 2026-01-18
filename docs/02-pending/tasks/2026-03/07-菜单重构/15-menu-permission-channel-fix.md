# 菜单权限与频道 ID 占位符修复记录

## 问题描述
在校管角色（School Admin）已分配所有内容管理权限的情况下，点击内容管理下的子菜单（如标签管理、内容列表等）时，提示权限错误：
`您没有权限执行此操作: article:channel_:channelId:label:view`

## 原因分析
1. **错误信息特征**：
   错误信息中包含 `:channelId`（冒号开头），而系统权限常量定义使用的是 `{channelId}`（花括号）。
   这表明后端接收到的权限检查请求中，占位符没有被正确替换，或者更确切地说，前端传递的（或路由解析出的）`channelId` 参数值本身就是字面量字符串 `:channelId`。

2. **前端路由逻辑缺陷** (`permissionStore.js`)：
   前端在处理菜单数据时，强制使用 `routerPath`（动态路由路径，如 `/article/list/:channelId`）覆盖了 `href`（实际跳转链接，如 `/article/list/1`）。
   ```javascript
   // 修复前代码
   href: menu.routerPath ? (menu.routerPath.startsWith('/') ? menu.routerPath : '/' + menu.routerPath) : '',
   ```
   这导致侧边栏菜单生成的链接是 `/article/list/:channelId`。用户点击后，浏览器 URL 变为该字面量路径。

3. **后端 DTO 缺失** (`ManagerMenusClientDto`)：
   虽然数据库实体 `ManagerMenus` 中包含 `LinkUrl` 字段（存储了具体的链接 `/article/list/1`），但后端返回给前端的 DTO `ManagerMenusClientDto` 中**缺少**该字段。
   导致前端接收到的数据中没有 `href` 或 `linkUrl`，只能回退到使用 `routerPath`，从而引发上述问题。

4. **后端路由解析结果**：
   当请求 `/article/list/:channelId` 对应的 API（如 `/admin/article/label/:channelId`）时，后端路由参数 `channelId` 的值被解析为字符串 `:channelId`。
   `PermissionAuthorizeAttribute` 尝试替换 `{channelId}` 为 `:channelId`，导致最终权限字符串变为 `article:channel_:channelId:label:view`，与用户拥有的 `article:channel_1:label:view` 不匹配。

## 解决方案

### 1. 后端 DTO 与映射修复
在 `ManagerMenusClientDto` 中增加 `Href` 字段，并将实体的 `LinkUrl` 映射给它。

**DTO 修改** (`Model/Dtos/Manager/ManagerMenusDto.cs`):
```csharp
public class ManagerMenusClientDto
{
    // ... 其他字段
    public string? RouterPath { get; set; }
    
    /// <summary>
    /// 链接地址 (LinkUrl mapped to Href)
    /// </summary>
    public string? Href { get; set; } // 新增字段
}
```

**Mapper 配置** (`Model/Profiles/Manager/ManagerProfile.cs`):
```csharp
CreateMap<ManagerMenus, ManagerMenusClientDto>()
    .ForMember(dest => dest.Href, opt => opt.MapFrom(src => src.LinkUrl));
```

### 2. 前端修复 (`admin/src/stores/permissionStore.js`)
修改 `transformMenus` 方法，优先使用后端返回的 `href` (映射自 `LinkUrl`)。

```javascript
// transformMenus
const routePath = menu.routerPath ? (menu.routerPath.startsWith('/') ? menu.routerPath : '/' + menu.routerPath) : ''
const newItem = {
    ...menu,
    // 优先使用后端返回的具体链接 (href/LinkUrl)，否则回退到动态路径
    href: menu.href || routePath,
    // 保留动态路径供路由生成使用
    routePath: routePath, 
    ...
}
```

### 3. 后端种子数据确认 (`MenuSeeder.Data.cs`)
确保所有涉及频道的菜单节点，`LinkUrl` 均为具体 ID，而 `RouterPath` 保留动态参数。
```csharp
// 示例
var newsList = new MenuNode(
    211, 
    "内容列表", 
    "news_list", 
    Permissions.Article.News.View, 
    "/article/list/1",           // LinkUrl: 具体 ID -> 映射到 Href
    "", 
    "article/list.vue", 
    "/article/list/:channelId",  // RouterPath: 动态参数
    ...
);
```

## 验证结果
1. 侧边栏菜单链接现在指向 `/article/list/1` (News), `/article/list/2` (Photo) 等具体路径。
2. 点击菜单后，前端路由匹配 `/article/list/:channelId`，解析出参数 `channelId = 1`。
3. 后端 API 接收到请求，`PermissionAuthorizeAttribute` 正确将 `{channelId}` 替换为 `1`。
4. 权限检查通过 (`article:channel_1:view`)。
