---
title: 多库与异构数据库支持方案 v2.0 (外部系统集成版)
order: 2
lastUpdated: true
---

# 多库与异构数据库支持方案 v2.0 (外部系统集成版)

## 1. requirements背景

当前项目的核心requirements从“内部模块拆分”转向了“外部多系统集成”。具体场景如下：

1.  **核心业务库 (MainDB)**：当前应用的主数据库，需保留读写分离的架构设计，但在当前阶段配置为**单库运行**（读写共用同一连接）。
2.  **外部老系统集成 (Legacy Systems)**：
    *   **教学系统 (3个)**：`ExpressTrain`, `AmazonTrain`, `AliTrain`。这三个系统数据库表结构一致。
    *   **考试系统 (2个)**：`ExamB2B`, `ExamB2C`。这两个系统数据库表结构一致。
    *   特点：这些库仅需连接能力，**不需要读写分离**。
3.  **日志/非结构化数据 (LogDB)**：
    *   引入 MySQL 存储高频日志、埋点数据（异构数据库支持）。

## 2. 总体架构设计

采用 **"多上下文 (Multi-DbContext) + 通用工厂 + 动态配置"** 的模式。

### 2.1 核心设计原则

1.  **物理统一，逻辑预留**：核心业务库在代码层面保留 `Write/Read` 区分，但在配置层面指向同一物理库。
2.  **专用上下文与实例复用**：
    *   为教学系统定义 `TeachingDbContext`，通过传入不同**实例名称**连接到 Express/Amazon/Ali。
    *   为考试系统定义 `ExamDbContext`，通过传入不同**实例名称**连接到 B2B/B2C。
3.  **异构支持**：工厂根据配置的 `DBType` (SqlServer/MySQL/Oracle) 动态选择驱动。

## 3. 详细设计方案

### 3.1 配置文件结构 (`appsettings.json`)

配置结构支持“完整模式”（支持读写分离）和“通过模式”（仅连接字符串）。

```json
{
  "ConnectionStrings": {
    // 1. 核心业务库 (当前读写分离降级为单库)
    "MainDB": {
      "Type": "SqlServer",
      "WriteConnection": "Server=127.0.0.1;Database=EduaMain;...",
      "ReadConnectionList": [], // 留空，代码自动降级使用 WriteConnection
      "Strategy": "Polling"
    },

    // 2. 日志库 (MySQL)
    "LogDB": {
      "Type": "MySql",
      "WriteConnection": "Server=192.168.1.100;Database=EduaLogs;...",
      "ReadConnectionList": []
    },

    // 3. 教学系统 (复用 TeachingDbContext)
    "ExpressTrain": {
      "Type": "SqlServer",
      "WriteConnection": "Server=Express_Server;Database=TrainDB;..."
    },
    "AmazonTrain": {
      "Type": "SqlServer",
      "WriteConnection": "Server=Amazon_Server;Database=TrainDB;..."
    },
    "AliTrain": {
      "Type": "SqlServer",
      "WriteConnection": "Server=Ali_Server;Database=TrainDB;..."
    },

    // 4. 考试系统 (复用 ExamDbContext)
    "ExamB2B": {
      "Type": "SqlServer",
      "WriteConnection": "Server=B2B_Server;Database=ExamDB;..."
    },
    "ExamB2C": {
      "Type": "SqlServer",
      "WriteConnection": "Server=B2C_Server;Database=ExamDB;..."
    }
  }
}
```

### 3.2 DbContext 定义 (多上下文)

新增专门用于连接外部系统的 Context，位于 `server/DBFactory/External` 目录。

```csharp
// 1. 教学系统通用 Context
public class TeachingDbContext : BaseExternalDbContext
{
    public TeachingDbContext(DBType dbType, string connectionString) : base(dbType, connectionString) { }
    // DbSet<Student> Students { get; set; } ...
}

// 2. 考试系统通用 Context
public class ExamDbContext : BaseExternalDbContext
{
    public ExamDbContext(DBType dbType, string connectionString) : base(dbType, connectionString) { }
    // DbSet<ExamPaper> ExamPapers { get; set; } ...
}

// 3. 基础抽象类 (处理 OnConfiguring)
public abstract class BaseExternalDbContext : DbContext
{
    // 统一处理 UseSqlServer / UseMySql / UseOracle 逻辑
}
```

### 3.3 工厂层改造 (`DbContextFactory`)

工厂实现了泛型 `Create<TContext>` 方法，支持传入实例名称。

**接口定义**：
```csharp
public interface IDbContextFactory
{
    // 获取主库 (保持兼容)
    AppDbContext CreateContext(WriteRoRead type = WriteRoRead.Read);

    // 核心扩展：获取指定实例的 Context
    TContext Create<TContext>(string? instanceName = null, WriteRoRead type = WriteRoRead.Read) where TContext : DbContext;
}
```

**调用示例**：

```csharp
// 1. 连接 ExpressTrain 教学系统
var expressContext = _dbFactory.Create<TeachingDbContext>("ExpressTrain");

// 2. 连接 AmazonTrain 教学系统
var amazonContext = _dbFactory.Create<TeachingDbContext>("AmazonTrain");

// 3. 连接 ExamB2B 考试系统
var examB2BContext = _dbFactory.Create<ExamDbContext>("ExamB2B");

// 4. 连接 LogDB (使用默认命名约定，无需传 instanceName)
var logContext = _dbFactory.Create<LogDbContext>();
// 自动寻找 "ConnectionStrings:LogDb" 或 "ConnectionStrings:Log"
```

### 3.4 读写分离自动降级逻辑

在 `DbContextFactory` 中实现了智能降级：

1.  检查 `ReadConnectionList` 配置。
2.  如果配置为空 (`null` 或 `Count == 0`)：
    *   **自动降级**：直接使用 `WriteConnection` 创建连接。
    *   **效果**：无需修改代码中的 `WriteRoRead.Read` 调用，仅通过配置即可切换单库/读写分离模式。

## 4. 实施总结

1.  **代码实现**：
    *   已修改 `DbContextFactory.cs` 和 `IDbContextFactory.cs`。
    *   已创建 `BaseExternalDbContext` 及 `TeachingDbContext`, `ExamDbContext`。
    *   代码路径：`server/DBFactory/External/`。

2.  **兼容性**：
    *   完全兼容 v1.0 方案（v1.0 提倡的 LogDbContext 拆分在本方案中同样支持）。
    *   `AppDbContext` 的现有调用方式不受任何影响。

3.  **后续工作**：
    *   在 `appsettings.json` 中配置实际的连接字符串。
    *   使用 Entity Framework Core Tools 生成 `TeachingDbContext` 和 `ExamDbContext` 的具体实体模型。
