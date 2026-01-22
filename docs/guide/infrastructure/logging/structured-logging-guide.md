---
title: 结构化日志开发指南
order: 20
lastUpdated: true
---

# 结构化日志开发指南

> **适用范围**: 后端开发人员
> **目标**: 掌握结构化日志的正确打法，拒绝 `String.Format`，学会使用 Seq 高效排查问题。

## 1. 什么是结构化日志？

**传统日志 (Bad)**:
```csharp
_logger.LogInformation("用户 " + userId + " 下单失败，金额：" + amount);
// 结果: "用户 1001 下单失败，金额：99.00" (这只是一串字符，无法按金额筛选)
```

**结构化日志 (Good)**:
```csharp
_logger.LogInformation("用户 {UserId} 下单失败，金额：{Amount}", userId, amount);
// 结果: 一个 JSON 对象
// {
//   "Message": "用户 1001 下单失败，金额：99.00",
//   "UserId": 1001,
//   "Amount": 99.00
// }
```

**核心优势**:
*   你可以查询 `Amount > 1000` 的所有日志。
*   你可以统计 `UserId` 出现频率最高的 Top 10 用户。

## 2. 最佳实践 (Do's & Don'ts)

### 2.1 必须使用模板占位符
*   ❌ **禁止**: `_logger.LogInfo($"处理订单 {id}");` (字符串拼接，丢失结构信息)
*   ✅ **正确**: `_logger.LogInfo("处理订单 {OrderId}", id);` (保留 OrderId 属性)

### 2.2 属性命名规范
*   使用 **PascalCase** (大驼峰) 命名属性，如 `{OrderId}`, `{UserId}`, `{ElapsedMs}`。
*   保持全局一致性：不要一会儿叫 `{UserId}`，一会儿叫 `{User_Id}`。

### 2.3 记录对象 (Destructuring)
如果你想记录一个复杂的对象（如 DTO），在占位符前加 `@`：

```csharp
var order = new { Id = 1, Items = new[] { "Apple", "Banana" } };
_logger.LogInformation("提交订单数据: {@Order}", order);
```
这将把 `order` 对象序列化为 JSON 结构存储，而不是调用 `.ToString()`。

### 2.4 记录异常
异常对象必须作为第一个参数传递，而不是放在消息模板里：

*   ❌ **错误**: `_logger.LogError("保存失败: " + ex.Message);`
*   ✅ **正确**: `_logger.LogError(ex, "保存订单 {OrderId} 失败", orderId);`

## 3. 本地开发如何查看日志？

### 方案 A: 控制台 (最快)
Serilog 的控制台输出经过美化，不同级别颜色不同，适合快速扫视。

### 方案 B: Seq (最强)
项目已配置 Docker 版 Seq。
1.  确保 Docker 容器已启动 (`docker compose up -d seq`)。
2.  浏览器访问: [http://localhost:5341](http://localhost:5341)。

#### Seq 常用查询语法 (SQL-like)
在 Seq 顶部的搜索栏输入：

*   **找错误**:
    ```sql
    @Level = 'Error'
    ```
*   **找特定用户的日志**:
    ```sql
    UserId = '10086'
    ```
*   **找慢请求 (耗时 > 1秒)**:
    ```sql
    Elapsed > 1000
    ```
*   **复杂组合**:
    ```sql
    Application = 'Neat.Server' and @Level = 'Error' and Message like '%Timeout%'
    ```
*   **SQL 查询 (Signals)**:
    点击 `Signals` 可以保存常用过滤器。

## 4. 链路追踪 (Trace Context)

系统已自动注入 `RequestId`。
在 Seq 中，点击任意一条日志的 **RequestId** 属性 -> 选择 **"Find"**，即可筛选出该次 HTTP 请求全链路的所有日志（从 Controller 到 Service 再到 DB）。

## 5. 如何手动添加上下文？

如果你需要在一段代码逻辑中加入公共属性（例如在一个循环处理中）：

```csharp
using (LogContext.PushProperty("BatchId", batchId))
{
    foreach(var item in items)
    {
        // 这里的每条日志都会自动带上 BatchId 属性
        _logger.LogInformation("处理条目 {ItemName}", item.Name);
    }
}
```

## 6. 常见错误排查

*   **日志没出来？**
    *   检查 `appsettings.Development.json` 中的 `MinimumLevel`。
    *   检查是否在 `Log.CloseAndFlush()` 之前程序就崩了。
*   **Seq 连不上？**
    *   检查 Docker 容器状态: `docker ps`。
    *   检查端口 5341 是否被占用。

---
**记住：日志是写给机器看的，也是写给未来的自己看的。请善待日志。**
