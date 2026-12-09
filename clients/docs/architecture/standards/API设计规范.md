---
title: API 设计规范
order: 20
lastUpdated: true
tags: [api, 路由规范, 控制器, 访问面, 版本号]
summary: "Neat 后端 API 的权威设计规范：按访问面划分 Area、按路径表达版本号、目录/路由/Swagger 分组三者一致。"
---

# API 设计规范

> **适用范围**：`server/` 下所有后端 API 的开发、控制器重构，以及 Template 控制器的同步调整。

本规范用于统一 NEAT 项目的 API 设计与开发风格，确保接口的可读性、可维护性与长期演进能力。自「控制器分域调整」起，接口设计不再沿用按业务模块混合挂载的旧方式。

> **一句话结论**：接口按「访问面」收口到 `admin / auth / client / openapi` 四个 Area（`callback` 为预留访问面），目录、路由、Swagger 分组三者必须一致，且不保留旧路由兼容层。

---

## 1. API 路由规范 (Routing)

### 1.1 总体结构

统一采用如下路由结构：

```text
/api/{access-scope}/[{version}/]{module}/{resource}[/{id}][/{action}]
```

- **`/api`**：统一前缀。
- **`access-scope`**：访问面，只允许 `admin`、`auth`、`client`、`openapi`、`callback`。
- **`version`**：`auth`、`client`、`openapi` 使用路径版本号，当前统一为 `v1`；`admin`、`callback` 不带版本号。
- **`module`**：业务域名称，全小写，多单词 kebab-case。
- **`resource`**：资源名称，使用复数，全小写，多单词 kebab-case。
- **`id`**：资源唯一标识。
- **`action`**：仅当标准 REST 动词不足以表达语义时使用。

### 1.2 访问面定义

| 访问面 | 路由前缀 | 说明 |
| --- | --- | --- |
| `admin` | `/api/admin/...` | 后台管理端接口，不带版本号 |
| `auth` | `/api/auth/v1/...` | 前后台共用认证入口（登录 / 注册 / 令牌 / 登出 / 三方授权），强制版本号 |
| `client` | `/api/client/v1/...` | 网站前台 / H5 / 小程序共用，强制版本号 |
| `openapi` | `/api/openapi/v1/...` | 对外开放平台接口，强制版本号 |
| `callback` | `/api/callback/...` | 支付通知、Webhook、OAuth 回调，不带版本号 |

**禁止**使用 Header 版本策略；**禁止**保留旧 `admin/client/auth/account/system` 双路由兼容写法。

> **提示（落地状态）**：目前 `Admin`、`Auth`、`OpenApi` 三个访问面已有控制器落地；`Client` 已在 Swagger 声明分组但尚无独立 Area 控制器（客户端日志暂经 `POST /api/client/logs` 过渡上报，未走版本号）；`Callback` 结构预留、尚未落地。新增这两类接口时按本规范补齐 Area 与版本号。

### 1.3 版本号维护

版本号不允许散写在控制器字符串中，必须集中维护（`server/src/Core/Constants/Framework/ApiRouteVersions.cs`）：

```csharp
namespace Core.Constants;

public static class ApiRouteVersions
{
    public const string V1 = "v1";
}
```

后端与前端 API 模块统一引用同一版本口径；升级版本时优先改常量与集中路由定义，不做全仓字符串手改。

### 1.4 路由示例

| 场景 | 推荐路由 |
| --- | --- |
| 后台获取菜单列表 | `GET /api/admin/identity/menus` |
| 后台获取角色列表 | `GET /api/admin/identity/roles` |
| 登录（前后台共用） | `POST /api/auth/v1/auth/login` |
| 公开注册（前后台共用） | `POST /api/auth/v1/auth/register` |
| 刷新令牌（前后台共用） | `POST /api/auth/v1/auth/retoken` |
| 当前登录用户资料 | `GET /api/admin/identity/account/profile` |
| OpenAPI 心跳检测 | `GET /api/openapi/v1/ping` |
| 客户端日志上报（过渡端点） | `POST /api/client/logs` |

> **要点**：`auth/login`、`account/profile` 属于会话与账户上下文入口，允许不使用复数资源形式；但同一类入口不允许混用两套命名口径。
>
> **提示**：认证入口已从历史上的 `api/client/v1/auth/*` 迁至 `api/auth/v1/auth/*`。**改路由必须同步测试**——集成测试的统一入口是 `IntegrationTests/Helpers/TestAuth.cs` 里的路由常量（`LoginPath` / `RefreshTokenPath` / `RegisterPath` / `LogoutPath`），只认这一处。

---

## 2. 控制器组织规范 (Controller Organization)

控制器必须按 **Area -> 业务域** 组织，禁止继续只按业务模块平铺在 `Web/Controllers` 下。

```text
Web
├─ Areas
│  ├─ Admin/Controllers/{System, Identity, Notification, OAuth, Ai, Statistics}
│  ├─ Auth/Controllers                    (认证入口，前后台共用)
│  ├─ OpenApi/Controllers/V1
│  ├─ Client/Controllers                  (预留，未落地)
│  └─ Callback/Controllers                (预留，未落地)
```

顶层 Area 目前落地为 `Admin`、`Auth`、`OpenApi` 三块，`Client`、`Callback` 为结构预留。**禁止**新增 `Account`、`Web`、`MiniProgram` 等散列 Area——认证入口已独立为 `Auth` Area，账号资料类接口归入 `Admin/Identity`，网站前台 / H5 / 小程序新增接口时统一归入预留的 `Client` Area。

控制器命名应体现业务含义与访问面归属，同一业务域在不同 Area 下分别建控制器，禁止一个控制器混挂多个访问面路由。

---

## 3. 控制器开发规范 (Controller Development)

每个控制器必须显式声明 Area、Route、ApiController 与 Swagger 分组：

```csharp
[Area("Admin")]
[Route("api/admin/identity/menus")]
[ApiController]
[ApiExplorerSettings(GroupName = "admin")]
public class MenuController : ControllerBase
{
}
```

带版本号的访问面（`Auth` / `Client` / `OpenApi`）在路由中使用版本常量：

```csharp
[Area("Auth")]
[Route($"api/auth/{ApiRouteVersions.V1}/auth")]
[ApiController]
[ApiExplorerSettings(GroupName = "auth")]
public class AuthorizeController : ControllerBase
{
}
```

Swagger 分组按**访问面**组织（`admin` / `auth` / `client` / `openapi`），`Admin` 组再按模块目录细分为 `admin-system` / `admin-identity` / `admin-notification` / `admin-oauth` 四个子组（控制器仍统一标注 `GroupName = "admin"`）。要求：**控制器所在 Area 与 Swagger `GroupName` 必须一致**，文档分组、目录归属、路由前缀三者保持一致。

控制器只负责入口协调，不承载过重业务逻辑；后台与客户端逻辑不同时，直接拆成不同 Area 下的控制器，不做同控制器混挂。

---

## 4. 请求与响应 (Request & Response)

严格使用 HTTP 动词表达语义：`GET` 获取、`POST` 创建或执行动作、`PUT` 全量更新、`PATCH` 部分更新、`DELETE` 删除。

参数绑定统一：路径参数 `[FromRoute]`、查询参数 `[FromQuery]`、请求体 `[FromBody]`。

响应约定：

- 成功返回使用项目统一成功包装或既有标准成功模型。
- 业务异常统一抛出 `ResponseException`，由全局异常过滤器转换为标准响应。
- 未授权返回 `401`，禁止访问返回 `403`；不因新旧路由并存而额外增加响应分支。

---

## 5. 安全与权限 (Security)

默认所有接口都需要鉴权，除非明确允许匿名：

- 需要登录：`[Authorize]`
- 需要特定权限：`[PermissionAuthorize(...)]`
- 允许匿名：`[AllowAnonymous]`

权限边界按访问面归属：`Admin` 走后台权限模型，`Auth` 走认证 / 令牌上下文，`Client` 走当前登录用户上下文，`OpenApi` 走开放平台授权模型，`Callback` 走第三方签名 / 来源校验 / 幂等机制。

数据安全底线：敏感数据不得明文返回；列表查询必须支持分页或明确限制返回量；回调接口必须校验签名、来源与重复提交。

---

## 6. 约束与边界 (Constraints)

接口重构与新增时必须同时遵守：

- 不做旧路由兼容层，不保留双写法共存。
- 不把 `clients/admin` 老接口改动纳入本次范围（前端已由生成式 API 收口）。
- 不主动扩大到 Service / Repository / DTO 的全量重构。
- 边界不清时，优先遵守「访问面优先，业务域次之」。

---

**结论**：符合本规范的接口，其控制器已按访问面 Area 归位（`Admin` / `Auth` / `OpenApi` 已落地，`Client` / `Callback` 预留）、带版本的访问面只保留一套 `v1` 路由、Swagger 分组与 Area 一致，且目录 / 路由 / 文档三者对齐。

> **关联文档**：[前端调用指南](../../guide/frontend/api-contract/前端调用指南.md)（前端如何消费这些接口）、[域与模块裁剪约定](./域与模块裁剪约定.md)。
