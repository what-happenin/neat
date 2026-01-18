# Token 过期无法自动刷新 Bug 分析报告

## 1. 问题现象
用户反馈：
> token 过期后 点击保存菜单提示 code : 401 message: "认证失败，请检查请求头或者重新登陆"。但是不会自动刷新token了。但是如果刷新了一下界面。就会自动刷新token了。

## 2. 原因分析

### 2.1 核心原因
**后端 `PermissionAuthorizeAttribute` 错误地将“认证失败”映射为了 HTTP 403 状态码。**

在 `PermissionAuthorizeAttribute.cs` 中，无论是因为“未登录/Token失效”（AuthFailed）还是“无权限”（NoPermission），`HandlerAuthenticationFailed` 方法目前**强制**返回 HTTP 403。

```csharp
// 当前代码逻辑
private void HandlerAuthenticationFailed(AuthorizationFilterContext context, string errorMsg, ErrorCode errorCode)
{
    // 问题点：强制使用了 403，即使 errorCode 是 AuthFailed (401)
    context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
    
    context.Result = new JsonResult(new ResponseMessage(errorCode, errorMsg, context.HttpContext));
}
```

### 2.2 为什么刷新页面可以？
刷新页面时，浏览器发起初始数据请求（如 `/profile` 或 `/menu`）。如果这些请求被 JWT 中间件直接拦截（在进入 Filter 之前），中间件会返回标准的 **HTTP 401**。
前端拦截器捕获到 HTTP 401，正确触发了 `handleTokenRefresh` 流程。

### 2.3 为什么点击保存不行？
点击保存时，请求进入了 Controller，触发了 `[PermissionAuthorize]` 过滤器。
过滤器检测到用户未认证 (`!IsAuthenticated`)，调用 `HandlerAuthenticationFailed`，但错误地返回了 **HTTP 403**。

前端 `http.js` 的新逻辑（以及旧逻辑）对于 HTTP 403 的处理是：
```javascript
if (status === 403) {
    ElMessage.error(msg) // 弹出 "认证失败..."
    return Promise.reject(error) // 直接拒绝，不刷新
}
```
因此，Token 刷新流程被阻断。

## 3. 是否与本次重构有关？
**是的，关系密切。**

1.  **历史遗留问题**：旧版 `AuthorizeFilter` 统一返回 401（导致了权限不足也刷新的混淆）。新版 `PermissionAuthorizeAttribute` 在设计之初为了解决混淆，倾向于使用 403，但矫枉过正，把“认证失败”也变成了 403。
2.  **重构暴露问题**：本次重构明确了“401=刷新，403=报错”的边界。这使得后端状态码的不准确性（把本该是 401 的情况发成了 403）直接导致了功能中断，而不是像以前那样可能通过模糊的逻辑（如检查 message 内容或 serverCode）侥幸通过。

## 4. 解决方案

修改 `PermissionAuthorizeAttribute.cs`，根据错误类型返回正确的 HTTP 状态码。

**修正逻辑：**
- 如果是 **认证失败** (AuthFailed / TokenExpired) -> 返回 **HTTP 401** -> 前端触发刷新。
- 如果是 **权限不足** (NoPermission) -> 返回 **HTTP 403** -> 前端报错。

```csharp
private void HandlerAuthenticationFailed(AuthorizationFilterContext context, string errorMsg, ErrorCode errorCode)
{
    // 修正：根据 ErrorCode 动态设置 HTTP 状态码
    if (errorCode == ErrorCode.AuthFailed || errorCode == ErrorCode.TokenExpired)
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
    }
    else
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
    }
    
    context.Result = new JsonResult(new ResponseMessage(errorCode, errorMsg, context.HttpContext));
}
```
