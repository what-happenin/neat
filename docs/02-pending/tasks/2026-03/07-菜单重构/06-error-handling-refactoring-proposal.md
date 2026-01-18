# 后端异常处理与状态码重构分析报告

## 1. 现状问题诊断

经过对 `ErrorCode.cs`、`ResponseException.cs`、`GlobalExceptionFilter.cs` 以及多个业务 Service 的深入分析，发现当前系统存在以下核心问题：

### 1.1 状态码 (Status Code) 与 业务码 (Error Code) 混淆
目前系统混用了 HTTP 状态码和业务错误码，导致前端处理逻辑复杂，且容易产生歧义。

*   **ErrorCode 定义混乱**：
    *   `AuthFailed = 401` (正确)
    *   `TokenExpired = 403` (**错误**：令牌过期应属于认证失败，标准应为 401)
    *   `NoPermission = 407` (**不规范**：407 是代理认证，业务无权限应为 403)
    *   `Fail = 400` (模糊：业务逻辑失败统称为 400)
    *   `Error = 500` (正确)

*   **ResponseException 设计冗余**：
    *   `ResponseException` 同时包含 `int _code` (HTTP 状态码) 和 `ErrorCode _errorCode` (业务码)。
    *   构造函数默认值 `code = 400`，`errorCode = ErrorCode.Fail`。
    *   开发者在使用时经常混淆这两个参数，或者只传 message，导致默认使用 400/Fail。

### 1.2 异常抛出不规范
在 Service 层（如 `ManagerRoleService.cs`），大量使用 `throw new ResponseException(...)`。
由于 `ResponseException` 默认构造函数使用 HTTP 400，导致大部分业务逻辑错误（如“名称重复”、“记录不存在”）都返回 HTTP 400。虽然这在 RESTful 中是可以接受的，但配合前端的拦截器逻辑，缺乏细粒度的控制。

### 1.3 拦截器逻辑缺陷
`GlobalExceptionFilter` 捕获 `ResponseException` 后：
```csharp
HandlerException(context, warnResponse, cmsException.GetCode());
```
它直接使用异常中携带的 `_code` 作为 HTTP 响应状态码。如果开发者在抛出异常时没有显式指定 code (通常只传 message)，则默认为 400。

## 2. 重构方案建议

**核心原则：HTTP 状态码负责通信层面的结果，业务 Code 负责具体的业务场景细分。**

### 2.1 明确 HTTP 状态码定义
后端 API 应当严格遵守 HTTP 语义返回状态码，不再随意自定义。

| HTTP Status | 含义 | 适用场景 |
| :--- | :--- | :--- |
| **200 OK** | 成功 | 所有业务执行成功的请求（包括查询为空） |
| **400 Bad Request** | 请求错误 | 参数校验失败、格式错误、业务逻辑校验不通过（如库存不足、名称重复） |
| **401 Unauthorized** | 未认证 | 未提供 Token、Token 无效、Token 过期 |
| **403 Forbidden** | 禁止访问 | 已认证但无权限访问该资源 |
| **404 Not Found** | 资源未找到 | 请求的资源不存在 (ID 不存在) |
| **500 Internal Error** | 服务器错误 | 未捕获的系统异常、数据库连接失败等 |

### 2.2 重构 ErrorCode (业务码)
将 `ErrorCode` 从 HTTP 状态码的影子里剥离出来，建立独立的业务错误码体系。
为了兼容现有逻辑，**第一阶段**可以保留枚举名称，但必须修正其对应的 HTTP 映射关系。

**建议修改后的 ErrorCode.cs (第一版兼容方案):**
```csharp
public enum ErrorCode
{
    Success = 200,      // 操作成功
    
    // --- 认证与授权 (对应 HTTP 401/403) ---
    AuthFailed = 401,   // 认证失败 (未登录/Token无效)
    TokenExpired = 401, // 令牌过期 (修正：原403 -> 改为 401)
    NoPermission = 403, // 无权限 (修正：原407 -> 改为 403)
    
    // --- 客户端错误 (对应 HTTP 400/404) ---
    Fail = 400,         // 通用业务失败 (逻辑校验不通过)
    ParamError = 400,   // 参数错误 (原422 -> 建议统一为400或保持422但前端需兼容)
    NotFound = 404,     // 资源不存在
    RepeatField = 400,  // 字段重复 (原416 -> 改为 400)
    Inoperable = 400,   // 禁止操作 (原405 -> 改为 400)
    
    // --- 服务器错误 (对应 HTTP 500) ---
    Error = 500,        // 系统内部错误
    ManyRequests = 503  // 请求过频
}
```

### 2.3 统一异常处理机制 (ResponseException)
简化 `ResponseException`，使其更专注于业务逻辑中断。

**修改建议：**
1.  移除 `int _code` 字段，不再让业务层直接指定 HTTP 状态码。
2.  HTTP 状态码应由 `ErrorCode` 自动映射推导，或者在 Filter 中统一处理。

**新版 ResponseException 伪代码：**
```csharp
public class ResponseException : ApplicationException
{
    public ErrorCode ErrorCode { get; }
    
    // 构造函数只接收 Message 和 ErrorCode
    // HTTP 状态码将由 Filter 根据 ErrorCode 自动决定
    public ResponseException(string message, ErrorCode errorCode = ErrorCode.Fail) : base(message)
    {
        ErrorCode = errorCode;
    }
}
```

### 2.4 升级 GlobalExceptionFilter
修改过滤器，建立 `ErrorCode` -> `HTTP Status Code` 的自动映射逻辑。

```csharp
public void OnException(ExceptionContext context)
{
    if (context.Exception is ResponseException ex)
    {
        // 自动映射逻辑
        int statusCode = (int)ex.ErrorCode; // 默认使用枚举值
        
        // 特殊修正映射 (如果枚举值和标准HTTP码不一致)
        if (ex.ErrorCode == ErrorCode.TokenExpired) statusCode = 401;
        if (ex.ErrorCode == ErrorCode.NoPermission) statusCode = 403;
        if (ex.ErrorCode == ErrorCode.Fail) statusCode = 400;
        
        // 构造响应
        var response = new ResponseMessage(ex.ErrorCode, ex.Message, context.HttpContext);
        
        context.Result = new JsonResult(response) { StatusCode = statusCode };
        context.ExceptionHandled = true;
    }
    // ... 处理其他异常
}
```

## 3. 修改计划 (Action Plan)

为了在不破坏现有功能的前提下完成统一，建议分步执行：

**第一步：定义清理与修正 (本次任务)**
1.  **修改 `ErrorCode.cs`**：修正 `TokenExpired` (403->401), `NoPermission` (407->403)。
2.  **调整 `ResponseException.cs`**：标记 `int code` 为过时 (Obsolete)，推荐使用自动映射。
3.  **更新 `GlobalExceptionFilter.cs`**：引入智能映射逻辑，确保返回的 HTTP 状态码与业务意图一致。

**第二步：业务层渐进式替换 (后续任务)**
1.  扫描所有 `throw new ResponseException`。
2.  将 `new ResponseException("msg", ErrorCode.RepeatField)` 这种用法规范化。

## 4. 涉及文件列表

需要修改的文件：
1.  `server/Common/Enums/ErrorCode.cs` (核心枚举定义)
2.  `server/API/Filters/PermissionAuthorizeAttribute.cs` (鉴权过滤器)
3.  `server/API/Filters/GlobalExceptionFilter.cs` (异常过滤器)
4.  `server/Common/Exceptions/ResponseException.cs` (异常类定义)

此方案能确保：
- Token 过期自动刷新功能恢复 (401)。
- 权限不足提示准确 (403)。
- 业务错误统一处理 (400)。
- 接口文档语义清晰。
