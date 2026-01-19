---
title: CMS8 异常处理机制文档
---

# CMS8 异常处理机制文档

## 概述

本项目采用了完善的全局异常处理机制，通过统一的异常过滤器、自定义异常类和标准化的响应格式，确保系统异常的统一处理和友好的errors信息返回。

## 核心组件

### 1. 全局异常过滤器 (GlobalExceptionFilter)

**位置**: `Server/API/Filters/GlobalExceptionFilter.cs`

**功能**:

- 捕获所有未处理的异常
- 区分自定义异常和系统异常
- 记录异常日志
- 返回统一格式的errors响应

**处理逻辑**:

```csharp
public void OnException(ExceptionContext context)
{
    // 1. 处理自定义异常 (ResponseException)
    if (context.Exception is ResponseException cmsException)
    {
        // 记录警告日志
        // 返回自定义errors码和消息
    }
    
    // 2. 处理系统异常
    // 记录详细errors日志
    // 开发环境返回详细信息，生产环境返回友好提示
}
```

### 2. 自定义异常类 (ResponseException)

**位置**: `Server/Common/Helpers/ResponseException.cs`

**特点**:

- 继承自 `ApplicationException`
- 支持自定义errors码和HTTP状态码
- 可序列化，便于日志记录

**构造函数**:

```csharp
// 默认构造函数
ResponseException() // 默认: Fail(400), 400状态码

// 自定义构造函数
ResponseException(string message, ErrorCode errorCode, int code)
```

### 3. errors码枚举 (ErrorCode)

**位置**: `Server/Common/Emums/ErrorCode.cs`

**定义的errors类型**:

```csharp
public enum ErrorCode
{
    Success = 200,        // 操作成功
    Fail = 400,          // 操作失败
    AuthFailed = 401,    // 认证失败
    TokenExpired = 403,  // 令牌过期
    NotFound = 404,      // 资源不存在
    Inoperable = 405,    // 禁止操作
    NoPermission = 407,  // 无权限
    RepeatField = 416,   // 字段重复
    ParamError = 422,    // 参数errors
    Error = 500,         // 服务器errors
    ManyRequests = 503   // 请求过于频繁
}
```

### 4. 统一响应格式 (ResponseMessage)

**位置**: `Server/Common/Helpers/ResponseMessage.cs`

**响应结构**:

```json
{
    "code": 200,                    // errors码
    "message": "操作成功",          // errors信息
    "request": "GET /api/users"     // 请求路径(可选)
}
```

**静态方法**:

```csharp
ResponseMessage.Success("操作成功")  // 成功响应
ResponseMessage.Error("操作失败")    // 失败响应
```

## 异常处理流程

### 1. 自定义异常处理流程

```mermaid
graph TD
    A[业务逻辑抛出ResponseException] --> B[GlobalExceptionFilter捕获]
    B --> C[提取自定义errors码和消息]
    C --> D[记录Warning级别日志]
    D --> E[返回JSON响应]
    E --> F[设置HTTP状态码]
    F --> G[标记异常已处理]
```

### 2. 系统异常处理流程

```mermaid
graph TD
    A[系统抛出未处理异常] --> B[GlobalExceptionFilter捕获]
    B --> C[递归读取异常信息]
    C --> D[记录Error级别日志]
    D --> E{环境判断}
    E -->|开发环境| F[返回详细errors信息]
    E -->|生产环境| G[返回友好提示信息]
    F --> H[返回JSON响应]
    G --> H
    H --> I[设置500状态码]
    I --> J[标记异常已处理]
```

## 使用示例

### 1. 抛出自定义异常

```csharp
// 基本用法
throw new ResponseException("用户不存在", ErrorCode.NotFound, 404);

// 使用默认值
throw new ResponseException("操作失败"); // 默认Fail(400)

// 参数验证失败
throw new ResponseException("参数格式errors", ErrorCode.ParamError, 422);
```

### 2. 控制器中的异常处理

```csharp
[HttpGet("{id}")]
public async Task<ResponseMessage> GetUser(int id)
{
    var user = await _userService.GetByIdAsync(id);
    if (user == null)
    {
        throw new ResponseException("用户不存在", ErrorCode.NotFound, 404);
    }
    return ResponseMessage.Success(user);
}
```

### 3. 服务层异常处理

```csharp
public async Task<User> CreateUserAsync(CreateUserDto dto)
{
    // 检查用户名是否重复
    if (await _repository.ExistsAsync(u => u.Username == dto.Username))
    {
        throw new ResponseException("用户名已存在", ErrorCode.RepeatField, 416);
    }
    
    // 业务逻辑...
    return user;
}
```

## 日志记录

### 1. 自定义异常日志

- **级别**: Warning
- **内容**: 完整的ResponseMessage JSON
- **用途**: 业务异常监控

### 2. 系统异常日志

- **级别**: Error  
- **内容**: 详细的异常堆栈信息
- **用途**: 系统errors排查

### 3. 日志示例

```json
// Warning级别 - 自定义异常
{
    "code": 404,
    "message": "用户不存在",
    "request": "GET /api/users/999"
}

// Error级别 - 系统异常
"异常信息：Object reference not set to an instance of an object. | at UserService.GetById..."
```

## 配置和注册

### 1. 过滤器注册

**位置**: `Server/API/Program.cs`

```csharp
builder.Services.AddControllers(setupAction =>
{
    setupAction.Filters.Add(typeof(GlobalExceptionFilter));
});
```

### 2. 模型验证异常处理

```csharp
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var problemDetails = new ValidationProblemDetails(context.ModelState);
        var resultMessage = new ResponseMessage(ErrorCode.ParamError, problemDetails.Errors.Values, context.HttpContext);
        return new BadRequestObjectResult(resultMessage);
    };
});
```

## 优势分析

### ✅ 现有机制的优点

1. **统一性强**: 所有异常都通过统一的格式返回
2. **分层清晰**: 区分业务异常和系统异常
3. **日志完善**: 不同类型异常记录不同级别的日志
4. **环境感知**: 开发和生产环境返回不同详细程度的信息
5. **扩展性好**: errors码枚举易于扩展
6. **使用简单**: 开发者只需抛出ResponseException即可

### ⚠️ 改进空间

1. **异常分类**: 可以考虑增加更细粒度的异常分类
2. **国际化支持**: errors消息暂不支持多语言
3. **异常链追踪**: 可以增加异常ID用于追踪
4. **性能监控**: 可以添加异常统计和性能指标
5. **自动重试**: 对于某些类型的异常可以考虑自动重试机制

## 建议改进方案

### 1. 增加异常分类

```csharp
public enum ExceptionCategory
{
    Business,    // 业务异常
    Validation,  // 验证异常  
    System,      // 系统异常
    External     // 外部服务异常
}
```

### 2. 添加异常追踪ID

```csharp
public class ResponseMessage
{
    public string TraceId { get; set; } = Guid.NewGuid().ToString();
    // 其他属性...
}
```

### 3. 增加异常统计

```csharp
public class ExceptionMetrics
{
    public void RecordException(ErrorCode errorCode, string controller, string action);
    public ExceptionStatistics GetStatistics();
}
```

## 总结

当前的异常处理机制已经相当完善，能够满足大多数Web API项目的requirements。它提供了：

- ✅ **完整的异常捕获和处理**
- ✅ **统一的响应格式**  
- ✅ **完善的日志记录**
- ✅ **良好的开发体验**

对于一般的业务requirements，当前机制已经足够使用。如果需要更高级的功能（如异常统计、国际化、分布式追踪等），可以在现有基础上进行扩展。

**推荐**: 当前机制可以直接投入生产使用，后续根据实际requirements进行渐进式改进。
