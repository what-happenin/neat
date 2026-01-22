---
title: "[已废弃] 日志规范开发文档 (NLog)"
order: 90
lastUpdated: true
---

# [已废弃] 日志规范开发文档 (NLog)

> **注意**: 本文档描述的 NLog 方案已被 Serilog + Seq 结构化日志方案取代。请参考 [结构化日志架构](./structured-logging-architecture.md) 和 [结构化日志开发指南](./structured-logging-guide.md)。


## 📋 概述

本文档详细介绍了 edua 项目的日志记录规范、配置说明和最佳实践，旨在帮助开发人员正确使用日志系统，提高系统的可维护性和问题排查效率。

## 🏗️ 日志架构

### 技术栈

- **日志框架**: NLog
- **集成方式**: NLog.Web.AspNetCore
- **配置文件**: `nlog.config`
- **依赖注入**: Microsoft.Extensions.Logging

### 整体架构图

```mermaid
graph TD
    A[应用程序] --> B[ILogger接口]
    B --> C[NLog Provider]
    C --> D[NLog配置]
    D --> E[文件目标]
    D --> F[控制台目标]
    E --> G[所有日志文件]
    E --> H[信息日志文件]
    E --> I[errors日志文件]
    F --> J[开发环境控制台]
```

## ⚙️ 配置详解

### 1. NLog配置文件结构

```xml
<nlog xmlns="http://www.nlog-project.org/schemas/NLog.xsd"
      xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
      autoReload="true"
      maxArchiveDays="7"
      maxArchiveFiles="10"
      internalLogLevel="Info">
```

**配置参数说明**:

- `autoReload="true"`: 配置文件修改后自动重新加载
- `maxArchiveDays="7"`: 归档文件保留7天
- `maxArchiveFiles="10"`: 最多保留10个归档文件
- `internalLogLevel="Info"`: NLog内部日志级别

### 2. 日志目标配置

#### 📁 文件目标

| 目标名称 | 文件路径 | 用途 | 保留期 |
|---------|----------|------|--------|
| allfile | `logs/all/all-{date}.log` | 所有级别日志 | 30天 |
| info | `logs/info/info-{date}.log` | Info和Warning | 30天 |
| error | `logs/error/error-{date}.log` | Error和Fatal | 90天 |
| console | 控制台输出 | 开发环境调试 | - |

#### 📂 目录结构

```
logs/
├── all/
│   ├── all-2024-01-15.log
│   └── archive/
│       └── all-1.log
├── info/
│   ├── info-2024-01-15.log
│   └── archive/
├── error/
│   ├── error-2024-01-15.log
│   └── archive/
```

### 3. 日志布局格式

```
${longdate}|${event-properties:item=EventId_Id}|${uppercase:${level}}|${logger}|${message} ${exception:format=tostring}|url: ${aspnet-request-url}|action: ${aspnet-mvc-action}
```

**字段说明**:

- `${longdate}`: 完整日期时间
- `${level}`: 日志级别
- `${logger}`: 记录器名称
- `${message}`: 日志消息
- `${exception}`: 异常信息
- `${aspnet-request-url}`: 请求URL
- `${aspnet-mvc-action}`: MVC动作

## 📊 日志级别规范

### 级别定义

| 级别 | 数值 | 用途 | 示例场景 |
|------|------|------|----------|
| **Trace** | 0 | 最详细的调试信息 | 方法进入/退出 |
| **Debug** | 1 | 调试信息 | 参数验证、数据转换 |
| **Info** | 2 | 一般信息 | 业务操作记录 |
| **Warn** | 3 | 警告信息 | 业务异常、性能警告 |
| **Error** | 4 | errors信息 | 系统异常、操作失败 |
| **Fatal** | 5 | 致命errors | 系统崩溃、严重故障 |

### 使用指导原则

#### ✅ 正确使用

```csharp
// Trace - 方法调用跟踪
_logger.LogTrace("方法GetById被调用，ID={Id}", id);

// Debug - 调试信息
_logger.LogDebug("开始处理获取文章标签请求，参数验证中...");

// Information - 业务操作
_logger.LogInformation("用户请求获取文章标签，ID={Id}，用户={User}", id, userName);

// Warning - 业务警告
_logger.LogWarning("用户尝试访问无权限资源，用户={User}，资源={Resource}", userName, resource);

// Error - errors处理
_logger.LogError("参数验证失败：Fields参数不合法，Fields={Fields}", param.Fields);

// Critical - 严重errors
_logger.LogCritical("数据库连接失败，系统无法正常运行");
```

#### ❌ errors使用

```csharp
// 不要在循环中记录过多日志
foreach(var item in items) 
{
    _logger.LogInformation("处理项目: {Item}", item); // ❌ 会产生大量日志
}

// 不要记录敏感信息
_logger.LogInformation("用户登录，密码: {Password}", password); // ❌ 安全风险

// 不要使用字符串拼接
_logger.LogInformation("用户" + userName + "执行了操作"); // ❌ 性能问题
```

## 🔧 依赖注入配置

### 1. Program.cs 配置

```csharp
// 注入NLog记录日志
builder.Logging.AddNLog("nlog.config");

// 获取NLog Logger用于程序启动日志
var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();

try
{
    logger.LogInformation("应用程序启动中...");
    var app = builder.Build();
    
    // 应用配置...
    
    logger.LogInformation("应用程序启动成功");
    app.Run();
}
catch (Exception ex)
{
    logger.LogCritical(ex, "应用程序启动失败");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
```

### 2. 控制器中使用

```csharp
public class ArticleLabelController : ControllerBase
{
    private readonly ILogger<ArticleLabelController> _logger;

    public ArticleLabelController(ILogger<ArticleLabelController> logger)
    {
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("开始获取文章标签，ID={Id}", id);
        
        try
        {
            var result = await _service.GetByIdAsync(id);
            _logger.LogInformation("成功获取文章标签，ID={Id}，标题={Title}", id, result.Title);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取文章标签失败，ID={Id}", id);
            throw;
        }
    }
}
```

## 📝 最佳实践

### 1. 结构化日志

使用参数化消息，而不是字符串拼接：

```csharp
// ✅ 推荐 - 结构化日志
_logger.LogInformation("用户{UserId}创建了文章{ArticleId}", userId, articleId);

// ❌ 不推荐 - 字符串拼接
_logger.LogInformation($"用户{userId}创建了文章{articleId}");
```

### 2. 异常日志记录

```csharp
try
{
    // 业务逻辑
}
catch (ValidationException ex)
{
    // 业务异常使用Warning级别
    _logger.LogWarning(ex, "数据验证失败，参数={Params}", parameters);
    throw new ResponseException("参数验证失败", ErrorCode.ParamError);
}
catch (Exception ex)
{
    // 系统异常使用Error级别
    _logger.LogError(ex, "处理请求时发生未知errors，操作={Operation}", operation);
    throw;
}
```

### 3. 性能敏感场景

```csharp
// 使用LogLevel检查避免不必要的字符串构建
if (_logger.IsEnabled(LogLevel.Debug))
{
    _logger.LogDebug("复杂对象详情: {@Object}", complexObject);
}

// 或者使用条件编译
#if DEBUG
_logger.LogDebug("调试信息: {Info}", debugInfo);
#endif
```

### 4. 业务流程日志

```csharp
public async Task<bool> ProcessOrderAsync(Order order)
{
    _logger.LogInformation("开始处理订单，订单号={OrderNo}", order.OrderNo);
    
    try
    {
        // 1. 验证订单
        _logger.LogDebug("验证订单数据，订单号={OrderNo}", order.OrderNo);
        await ValidateOrderAsync(order);
        
        // 2. 处理支付
        _logger.LogInformation("开始处理支付，订单号={OrderNo}，金额={Amount}", order.OrderNo, order.Amount);
        var paymentResult = await ProcessPaymentAsync(order);
        
        if (paymentResult.Success)
        {
            _logger.LogInformation("支付成功，订单号={OrderNo}，交易号={TransactionId}", 
                order.OrderNo, paymentResult.TransactionId);
        }
        else
        {
            _logger.LogWarning("支付失败，订单号={OrderNo}，原因={Reason}", 
                order.OrderNo, paymentResult.ErrorMessage);
            return false;
        }
        
        // 3. 更新订单状态
        await UpdateOrderStatusAsync(order.Id, OrderStatus.Paid);
        
        _logger.LogInformation("订单处理完成，订单号={OrderNo}", order.OrderNo);
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "订单处理失败，订单号={OrderNo}", order.OrderNo);
        throw;
    }
}
```

## 🔍 日志查询和分析

### 1. 日志文件位置

```bash
# 开发环境
./logs/all/all-2024-01-15.log      # 所有日志
./logs/info/info-2024-01-15.log    # 信息日志
./logs/error/error-2024-01-15.log  # errors日志

# 生产环境建议
/var/log/cms/all/
/var/log/cms/info/
/var/log/cms/error/
```

### 2. 常用查询命令

```bash
# 查看今天的errors日志
tail -f logs/error/error-$(date +%Y-%m-%d).log

# 搜索特定用户的操作
grep "用户=admin" logs/all/all-$(date +%Y-%m-%d).log

# 查看最近的异常
grep -A 5 -B 5 "Exception" logs/error/error-$(date +%Y-%m-%d).log

# 统计errors数量
grep "ERROR" logs/all/all-$(date +%Y-%m-%d).log | wc -l
```

### 3. 日志分析工具推荐

- **ELK Stack**: Elasticsearch + Logstash + Kibana
- **Seq**: 结构化日志查看器
- **Serilog**: 可替换NLog的结构化日志框架
- **Application Insights**: Azure云端日志分析

## 🚀 环境配置

### 开发环境

```xml
<!-- 开发环境：输出到控制台和文件 -->
<logger name="*" minlevel="Trace" writeTo="console" />
<logger name="*" minlevel="Debug" writeTo="allfile" />
```

### 测试环境

```xml
<!-- 测试环境：减少控制台输出，保留文件日志 -->
<logger name="*" minlevel="Info" writeTo="console" />
<logger name="*" minlevel="Debug" writeTo="allfile" />
```

### 生产环境

```xml
<!-- 生产环境：只记录重要日志，关闭控制台输出 -->
<logger name="*" minlevel="Info" writeTo="allfile" />
<logger name="*" minlevel="Warn" writeTo="info" />
<logger name="*" minlevel="Error" writeTo="error" />
```

## 📋 开发检查清单

### ✅ 代码审查要点

- [ ] 是否使用了结构化日志参数
- [ ] 日志级别是否合适
- [ ] 是否记录了关键业务操作
- [ ] 异常是否被正确记录
- [ ] 是否避免了敏感信息泄露
- [ ] 是否考虑了日志性能影响

### ✅ 部署检查要点

- [ ] 日志目录权限是否正确
- [ ] 磁盘空间是否足够
- [ ] 日志轮转是否配置
- [ ] 监控告警是否设置
- [ ] 备份策略是否制定

## 🔧 故障排查

### 常见问题

1. **日志文件未生成**
   - 检查目录权限
   - 验证配置文件路径
   - 查看NLog内部日志

2. **日志文件过大**
   - 调整归档策略
   - 优化日志级别
   - 检查循环日志

3. **性能影响**
   - 使用异步日志
   - 调整缓冲区大小
   - 减少不必要的日志

### 调试配置

```xml
<!-- 启用NLog内部日志用于调试 -->
<nlog internalLogLevel="Debug" internalLogFile="logs/nlog-internal.log">
```

## 📚 扩展阅读

- [NLog官方文档](https://nlog-project.org/)
- [ASP.NET Core日志最佳实践](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/logging/)
- [结构化日志设计指南](https://structlog.org/)

## 📞 技术支持

如有问题，请联系开发团队或在项目Issues中提出。

---

**版本**: v1.0  
**更新时间**: 2025-11-15  
**维护者**: CMS8 开发团队
