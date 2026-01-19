# 统一认证与权限状态码重构方案

## 1. 背景与问题分析

当前系统中，前后端对于“认证失效（Token过期）”与“无权访问（权限不足）”的判断逻辑存在模糊地带，导致用户体验不一致，甚至出现误判。

### 1.1 现状痛点
1.  **状态码混用**：
    - 后端旧版 `AuthorizeFilter` 将“无权限”映射为 **401 Unauthorized**。
    - 后端新版 `PermissionAuthorize` 将“无权限”映射为 **403 Forbidden**。
    - ASP.NET Core 自带 JWT 中间件将“Token 过期”映射为 **401 Unauthorized**。
2.  **前端判断逻辑复杂**：
    - 前端拦截器在处理 401 时，需要额外判断业务码 `serverCode !== 407` 来区分是“Token 过期”还是“无权限”。
    - 如果判断逻辑出现漏洞，会导致“无权限”的请求错误地触发“Token 刷新”流程，或者“Token 过期”被误报为“无权限”。
3.  **用户反馈现象**：
    - 用户遇到“Token 失效”场景下，点击菜单提示“没有权限操作”。
    - 原因可能是：Token 过期触发 401 -> 前端尝试静默刷新 -> 刷新成功（换取了新 Token）-> **重试原请求** -> 原请求因角色权限数据未同步（Seed Data 修复后未重存）返回 403 -> 用户看到“没有权限”。
    - 虽然最终结果（403）可能是符合预期的（因为确实没权限），但整个链路的错误提示不够清晰。

## 2. 重构目标

**“上帝的归上帝，凯撒的归凯撒”** —— 将 HTTP 状态码回归其语义本质。

| 场景 | 语义 | HTTP 状态码 | 业务行为 | 前端处理 |
| :--- | :--- | :--- | :--- | :--- |
| **Token 过期 / 无效** | 未认证 (Unauthenticated) | **401** | 拒绝访问 | 拦截器捕获 -> **尝试刷新 Token** -> 成功则重试，失败则登出 |
| **权限不足** | 已认证但无权 (Unauthorized) | **403** | 拒绝执行 | 拦截器捕获 -> **直接报错** ("您没有权限...") -> 不刷新，不重试 |
| **业务逻辑错误** | 请求有效但业务失败 | **400/422** | 业务回滚 | 弹出错误消息 (Toast/Notification) |

## 3. 详细实施方案

### 3.1 后端重构 (Backend)

#### A. 统一权限过滤器 (`PermissionAuthorizeAttribute`)
确保所有权限验证只返回 **403 Forbidden**，严禁返回 401。

```csharp
// Server/API/Filters/PermissionAuthorizeAttribute.cs

private void HandlerAuthenticationFailed(AuthorizationFilterContext context, string errorMsg, ErrorCode errorCode)
{
    // 强制使用 403，与 401 (Token失效) 彻底物理隔离
    context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
    
    // 返回标准 ProblemDetails 或统一 ResponseMessage
    context.Result = new JsonResult(new ResponseMessage(errorCode, errorMsg, context.HttpContext));
}
```

#### B. 清理旧代码
- **标记废弃**：将 `AuthorizeFilterAttribute` 标记为 `[Obsolete]`，并检查项目中是否还有残留引用，全部迁移到 `PermissionAuthorizeAttribute`。
- **JWT 中间件增强**：保持现有的 `OnAuthenticationFailed` 逻辑，继续在 401 响应头中添加 `token-expired: true`，作为前端的双重确认依据。

### 3.2 前端重构 (Frontend)

#### A. 简化拦截器逻辑 (`request/http.js`)
不再依赖业务码（如 407）来推测 401 的含义。401 **只**代表 Token 问题。

```javascript
// 伪代码示例
service.interceptors.response.use(
    response => response.data,
    error => {
        const { response } = error
        const status = response?.status
        
        // --- 场景 1: 401 Token 失效 (唯一入口) ---
        if (status === 401) {
            // 不再判断 serverCode === 407，因为后端 407 必须返回 403 状态码
            
            // 可选：双重检查响应头 (如果不放心后端中间件)
            // if (response.headers['token-expired'] === 'true') { ... }
            
            return handleTokenRefresh(error)
        }
        
        // --- 场景 2: 403 无权限 (唯一入口) ---
        if (status === 403) {
            ElMessage.error('您没有权限执行此操作')
            return Promise.reject(error)
        }
        
        // ... 其他错误处理
    }
)
```

#### B. 优化刷新并发处理
当前的 `handleTokenRefresh` 已经实现了并发锁（`isRefreshing`）和请求队列（`requests`），逻辑基本正确。
需要确保：
1. **重试机制**：刷新成功后，重试原请求时，必须使用**新 Token**。
2. **死循环防护**：如果重试的请求依然返回 401（例如新 Token 依然无效），必须有机制防止无限循环刷新（例如在 config 中增加 `_retry` 标记）。

## 4. 迁移与验证步骤

1.  **全局搜索**：搜索后端代码中的 `StatusCodes.Status401Unauthorized`，确保除了 JWT 中间件外，没有业务逻辑主动返回 401。
2.  **替换旧过滤器**：将所有 Controller 上的 `[AuthorizeFilter]` 替换为 `[PermissionAuthorize]`。
3.  **前端调整**：修改 `http.js`，移除 `if (serverCode !== 407)` 判断。
4.  **测试用例**：
    - **Case 1 (Token 过期)**：手动修改 LocalStorage 中的 Token 篡改过期时间 -> 发起请求 -> 观察 Network -> 应该看到 401 -> `/retoken` -> 200 (重试成功)。
    - **Case 2 (无权限)**：使用低权限账号访问高权限接口 -> 观察 Network -> 应该直接返回 403 -> 前端提示错误，**不**发起 `/retoken`。
