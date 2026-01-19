# 后端 ErrorCode 规范性分析与改进建议

## 1. 现状分析

通过检查 `c:\Users\hongj\source\my-projects\neat\server\Common\Enums\ErrorCode.cs`，发现当前的 `ErrorCode` 枚举存在以下严重问题，导致了前后端鉴权逻辑的混乱。

### 1.1 语义混淆与数值冲突
`ErrorCode` 的整数值被直接用于 HTTP 响应体中的 `code` 字段，且部分值直接借用了 HTTP 状态码，部分则是自定义值。

| 枚举项 | 当前值 | 语义 | 问题分析 |
| :--- | :--- | :--- | :--- |
| **AuthFailed** | **401** | 认证失败 | **语义正确**。与 HTTP 401 一致。 |
| **TokenExpired** | **403** | 令牌过期 | **严重错误**。Token 过期属于“认证失效”，应该归为 HTTP 401。映射为 403 会导致前端误判为“权限不足”从而阻断自动刷新。 |
| **NoPermission** | **407** | 无权限 | **不规范**。HTTP 407 是 `Proxy Authentication Required`。这里用作业务上的“无权限”，容易造成误解。标准做法应映射为 HTTP 403。 |
| **UserLocked** | **423** | 账户锁定 | **语义正确**。WebDAV 扩展码 `Locked`，虽然不是标准 RESTful，但在业务中常用。 |
| **Fail** | **400** | 操作失败 | **语义模糊**。HTTP 400 是 `Bad Request`。用作通用的业务失败（如逻辑错误）不够精确，建议拆分。 |
| **Inoperable** | **405** | 禁止操作 | **语义偏差**。HTTP 405 是 `Method Not Allowed`。用作业务上的“禁止操作”会产生歧义。 |

### 1.2 混用导致的后果
1.  **Token 刷新失效**：由于 `TokenExpired` 被定义为 403，当后端检测到 Token 过期抛出此错误码时，HTTP 状态码（如果跟随 Code 设置）变成 403，前端拦截器直接报错拦截，无法触发 401 刷新逻辑。
2.  **前端判断复杂**：前端被迫同时处理 HTTP 状态码和响应体中的业务 Code，逻辑分支爆炸（如 `if (status==401 && code!=407)`）。

## 2. 改进原则

**原则一：HTTP 状态码负责通信层面的结果。**
- 200: 成功
- 401: 未认证 (Token 无效/过期/缺失) -> **前端触发登录或刷新**
- 403: 无权限 (已登录但禁止访问) -> **前端提示错误**
- 400/422: 业务验证失败 -> **前端提示错误**
- 500: 服务器错误

**原则二：业务 Code 负责具体的业务场景细分。**
业务 Code 不应再强行复用 HTTP 状态码，建议采用独立编号体系（如 100xxx）或字符串常量，避免混淆。

## 3. 修改建议 (Refactoring Plan)

### 3.1 短期修复 (Immediate Fix)
为了配合当前的菜单重构并解决 Bug，建议**立即**调整 `ErrorCode` 的部分定义，使其与 HTTP 语义对齐。

**修改方案：**

```csharp
public enum ErrorCode
{
    // ...
    
    /// <summary>
    /// 认证失败 (包含 Token 过期)
    /// </summary>
    AuthFailed = 401,

    /// <summary>
    /// 令牌过期 (废弃建议：统一合并到 AuthFailed，或改为 401)
    /// 修改建议：将值改为 401，或者在 Filter 中特殊处理映射为 HTTP 401
    /// </summary>
    TokenExpired = 401, // 原为 403 -> 改为 401

    /// <summary>
    /// 已登录但无权限
    /// </summary>
    NoPermission = 403, // 原为 407 -> 改为 403 (符合标准)

    // ...
}
```

### 3.2 长期规划 (Long-term)
建议将 `ErrorCode` 重构为纯粹的业务错误码体系，不再与 HTTP 状态码耦合。

例如：
- `AUTH_INVALID_TOKEN` (10001)
- `AUTH_EXPIRED` (10002)
- `ACCESS_DENIED` (10003)

## 4. 结论
本次 Bug (Token 过期不刷新) 的根源不仅在于 Filter 的处理逻辑，更在于 `ErrorCode.TokenExpired = 403` 这个定义本身就是错误的。

**下一步行动：**
1.  修改 `ErrorCode.cs`，将 `TokenExpired` 改为 401，将 `NoPermission` 改为 403。
2.  再次确认 `PermissionAuthorizeAttribute.cs` 的映射逻辑。
