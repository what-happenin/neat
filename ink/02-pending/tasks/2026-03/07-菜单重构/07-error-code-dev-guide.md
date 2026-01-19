# 后端业务错误码与异常处理开发规范

## 1. 核心设计理念

本次重构的核心目标是**彻底分离“HTTP 状态码”与“业务错误码”**，消除两者混用带来的歧义。

*   **HTTP 状态码 (Status Code)**：仅用于表示通信层面的结果（如 200 通信成功、401 未认证、403 禁止访问、500 服务器崩了）。
*   **业务错误码 (Business Error Code)**：用于精确描述业务层面的错误原因（如 40002 参数错误、40101 令牌过期、40300 无权限）。

## 2. 现有机制说明

### 2.1 ErrorCode 定义规范
文件位置：`server/Common/Enums/ErrorCode.cs`

现在的 `ErrorCode` 采用 **5位数字** 设计，不再复用 400/404 等 HTTP 状态码（除了 Success=200 保持惯例）。

| ErrorCode | 含义 | 映射 HTTP 状态码 | 说明 |
| :--- | :--- | :--- | :--- |
| **200** | 操作成功 | 200 OK | 正常请求 |
| **40100** | 认证失败 | **401 Unauthorized** | 未登录或 Token 无效 |
| **40101** | 令牌过期 | **401 Unauthorized** | Token 过期，前端据此自动刷新 |
| **40300** | 无权限 | **403 Forbidden** | 已登录但无资源访问权限 |
| **40000** | 通用失败 | **400 Bad Request** | 默认的业务逻辑错误 |
| **40002** | 参数错误 | **400 Bad Request** | 参数校验失败 |
| **40400** | 资源不存在 | **404 Not Found** | ID 无效或数据被删 |
| **50000** | 服务器错误 | **500 Internal Error** | 未捕获的异常 |

### 2.2 异常抛出规范 (ResponseException)
文件位置：`server/Common/Exceptions/ResponseException.cs`

**✅ 推荐写法：**
只指定 `Message` 和 `ErrorCode`，**不要**指定 HTTP 状态码。

```csharp
// 场景 1: 通用业务错误 (HTTP 400, Code 40000)
throw new ResponseException("当前班级已满员"); 

// 场景 2: 指定具体业务错误 (HTTP 400, Code 40002)
throw new ResponseException("身份证号格式错误", ErrorCode.ParamError);

// 场景 3: 权限拦截 (HTTP 403, Code 40300)
throw new ResponseException("您无权导出此数据", ErrorCode.NoPermission);
```

**❌ 禁止写法：**
不要手动传递 HTTP 状态码，这会破坏统一映射规则。

```csharp
// 禁止：不要手动传 403，系统会自动根据 ErrorCode.NoPermission 推导
throw new ResponseException("无权限", ErrorCode.NoPermission, 403); 
```

### 2.3 自动映射机制
文件位置：`server/API/Filters/GlobalExceptionFilter.cs`

过滤器会自动捕获 `ResponseException`，并执行以下逻辑：
1.  **提取 ErrorCode**：获取异常中携带的业务码（如 40101）。
2.  **推导 StatusCode**：
    *   `401xx` -> 映射为 HTTP **401**
    *   `403xx` -> 映射为 HTTP **403**
    *   `404xx` -> 映射为 HTTP **404**
    *   `5xxxx` -> 映射为 HTTP **500**
    *   其他所有业务错误（`400xx`） -> 统一映射为 HTTP **400**

## 3. 后续扩展建议与分析

### 3.1 业务码分段扩容建议
随着系统变大，`ErrorCode` 枚举可能会变得非常长。建议未来按照**功能模块**划分号段：

*   **10000 - 19999**: 系统级错误 (System)
    *   10001: 数据库连接失败
    *   10002: Redis 连接失败
*   **20000 - 29999**: 用户中心 (Identity/Auth)
    *   20001: 账号不存在
    *   20002: 密码错误
    *   20003: 验证码错误
*   **30000 - 39999**: 教务管理 (Learning)
    *   30001: 课程未发布
    *   30002: 报名人数超限

**扩展方式**：
在 `ErrorCode.cs` 中增加注释分段，或者如果未来拆分微服务，可以每个服务维护自己的 ErrorCode 枚举，只要保持 `int` 类型传输即可。

### 3.2 国际化 (i18n) 支持
当前的 `ResponseException` 也是硬编码中文消息。
未来扩展时，可以修改 `ResponseException`，使其支持 `MessageKey`：

```csharp
// 抛出时使用 Key
throw new ResponseException("User.PasswordError", ErrorCode.AuthFailed);

// 过滤器中翻译
var message = _localizer[ex.Message]; // "密码错误" or "Incorrect password"
```

### 3.3 前端统一处理
前端拦截器 (`http.js`) 已经适配了这套规范：
*   **HTTP 401** -> 触发 Token 刷新（无视业务码）。
*   **HTTP 403** -> 弹窗提示“无权限”。
*   **HTTP 400** -> 读取 Body 中的 `message` 进行 Toast 提示。

**建议**：前端后续可建立一个 `ErrorCodeMap`，针对特定的业务码（如 `40003 字段重复`）进行特殊的 UI 交互（例如高亮重复的表单项），而不仅仅是弹窗。
