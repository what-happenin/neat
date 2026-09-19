---
title: 配置系统架构设计
order: 10
lastUpdated: true
---

> [!TIP]
> 通用配置架构理念已沉淀至方舟知识库：[.NET 配置系统架构实践](../../../../../../ark/knowledge/backend/infrastructure/configuration/DotNet配置系统架构实践.md)。
> 本文档保留 Neat 项目中“文件 + 数据库”混合策略的物理实现细节。

# 配置系统架构设计

> **适用范围**: 后端开发人员、架构师

本文档详细说明了 Neat 项目的配置系统架构，包括设计理念、核心模式及扩展指南。

## 一、 设计理念 (Design Philosophy)

在现代 Web 应用中，配置通常分为两类：

1. **基础设施配置 (Infrastructure)**: 如数据库连接串、Redis 地址、第三方服务密钥 (AK/SK)。这类配置通常在部署时确定，且涉及敏感信息，不应在运行时随意修改。
2. **业务规则配置 (Business Rules)**: 如网站标题、注册开关、积分规则、上传限制。这类配置与业务逻辑紧密相关，运营人员需要随时在后台调整，无需重启服务。

Neat 项目采用了 **“文件 + 数据库”的混合配置策略 (Hybrid Configuration Strategy)**，结合了 ASP.NET Core 的 `Options` 模式，既保证了敏感信息的安全性，又提供了业务配置的灵活性。

---

## 二、 核心架构 (Core Architecture)

### 1. 配置分层 (Configuration Layers)

| 层级 | 存储位置 | 适用场景 | 示例 | 变更生效 |
| :--- | :--- | :--- | :--- | :--- |
| **L1 静态配置** | `.env` / `appsettings.json` | 基础设施、密钥 (Secrets)、不可变参数 | DB Connection, Redis, Aliyun AccessKey | 需重启 |
| **L2 动态配置** | 数据库 (`SysConfig` 表) | 业务规则、UI 显示设置、运营开关 | SiteName, RegStatus, UploadSize | 实时 (含缓存) |

### 2. 安全策略 (Security Strategy)

* **密钥分离**: 所有的敏感信息（密码、密钥、Token）**必须**存储在服务器环境变量或 `appsettings.json` 中，**严禁**存储在数据库 `SysConfig` 表中。
* **前端脱敏**: 管理后台配置接口（`ConfigController`）在返回配置数据时，不返回密钥明文；仅返回状态标识（如 `HasPassword: true`）供前端展示“已配置”状态。

---

## 三、 实现细节 (Implementation Details)

### 1. Options 模式与强类型绑定

项目全面采用 ASP.NET Core 的 `IOptions<T>` 模式来管理静态配置，解耦了配置读取与具体路径。

* **定义**: 在 `Core/Options` 下定义配置类（如 `AliyunOptions.cs`）。
* **注册**: 在 `Web/Extensions/ConfigurationExtensions.cs` 中绑定配置节。
* **使用**: 在 Service 中注入 `IOptions<AliyunOptions>`。

```csharp
// 示例：AliyunOptions
public class AliyunOptions
{
    public const string SectionName = "Aliyun";
    public string AccessKeyId { get; set; }
    public string AccessKeySecret { get; set; }
}
```

### 2. 动态配置存储 (SysConfig)

业务配置存储在 SQL Server 的 `SysConfig` 表中，采用 **Key-Value (JSON)** 结构。

* **实体**: `SysConfig` (Fields: `Type`, `JsonData`)
* **DTO**: 在 `Domain/Dtos/Config` 下定义具体的配置结构（如 `SiteBaseConfig.cs`, `MemberConfig.cs`）。
* **优势**: 利用 JSON 存储非结构化配置，新增配置项无需修改表结构（NoSQL 特性）。

### 3. 配置读取与缓存 (ConfigService)

`ConfigService` 负责读取动态配置，并实现了 **二级缓存** 和 **懒迁移** 机制。

* **读取逻辑**: 优先查 Redis 缓存 -> 查数据库 -> 反序列化 JSON。
* **懒迁移 (Lazy Migration)**: 为了兼容旧版架构，当读取新版配置（如 `MemberConfig`）不存在时，会自动尝试从旧版 `SysConfigDto`（大一统 JSON）中提取数据并迁移。

---

## 四、 开发指南 (Developer Guide)

### 如何新增一个业务配置？

假设我们要新增一个“积分奖励配置” (`PointConfig`)。

#### 1. 定义 DTO

在 `server/Domain/Dtos/Config/` 下创建 `PointConfig.cs`：

```csharp
public class PointConfig
{
    [Display(Name = "每日登录积分")]
    public int DailyLoginPoints { get; set; } = 10;
}
```

#### 2. 添加 API 接口

在 `ConfigController` 中添加 Get/Save 方法：

```csharp
[HttpGet("point")]
public async Task<IActionResult> GetPoint() => Ok(await _configService.GetAsync<PointConfig>());

[HttpPost("point")]
public async Task<IActionResult> SavePoint([FromBody] PointConfig config)
{
    await _configService.SaveAsync(config);
    return Ok(); // 200 OK
}
```

#### 3. 前端调用

在前端调用 `ConfigController` 的接口，并处理保存成功的反馈（检查 status === 200）。
