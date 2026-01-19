---
title: Neat 项目配置管理开发指南
---

# Neat 项目配置管理开发指南

本文档旨在指导开发者在 Neat 项目中如何规范地使用配置。项目中采用了 **静态配置（文件）** 与 **动态配置（数据库）** 相结合的策略。

## 1. 核心决策原则：配置放哪里？

在开发新功能需要添加配置项时，请遵循以下决策流程：

| 特性 | 静态配置 (`appsettings.json`) | 动态配置 (`SysConfig` 表) |
| :--- | :--- | :--- |
| **生效时机** | 程序启动时加载 (需重启生效) | 运行时实时读取 (无需重启) |
| **管理方式** | 运维/开发人员修改文件或环境变量 | 管理员在后台界面可视化修改 |
| **典型场景** | 数据库连接串、Redis 地址、监听端口、密钥(Secret) | 网站标题、Logo、上传限制、开放注册开关、业务规则参数 |
| **环境相关性** | 强相关 (Dev/Prod 配置通常不同) | 弱相关 (通常跟随业务数据) |
| **敏感度** | 高 (数据库密码、API Key) | 中/低 (业务参数) |

### 快速判断口诀
*   **它是基础设施吗？** (数据库、缓存、对象存储的连接信息) -> **放 `appsettings.json`**
*   **它需要运维人员配置吗？** (部署时决定的参数) -> **放 `appsettings.json`**
*   **它是业务规则吗？** (如：积分规则、上传文件大小限制) -> **放 `SysConfig`**
*   **客户/管理员需要经常改吗？** -> **放 `SysConfig`**

---

## 2. 静态配置 (appsettings.json)

静态配置主要用于 **系统初始化** 和 **基础设施连接**。

### 2.1 配置文件层级
ASP.NET Core 加载配置的优先级（由低到高，后者覆盖前者）：
1.  `appsettings.json`: 全局默认配置。
2.  `appsettings.{Environment}.json`: 环境特定配置 (如 `appsettings.Development.json`)。
3.  `appsettings.Local.json`: **本地开发专用** (已在 `.gitignore` 中排除，用于存放本地连接串或个人密钥，不提交代码库)。
    *   *实现原理参考*: [ConfigurationExtensions.cs](file:///c:/Users/hongj/source/my-projects/neat/server/API/Extensions/ConfigurationExtensions.cs)

### 2.2 常用配置节点说明
*   **ConnectionStrings**: 数据库连接字符串。
*   **FileServer**: 文件存储提供程序标识 (如 `aliyun-oss` 或 `localhost`)。
*   **Aliyun / Oss**: 第三方服务的基础连接信息 (Endpoint, AccessKeyId, Bucket)。
    *   *注意*: 虽然 OSS 可以在后台管理，但 Bucket 和 Endpoint 通常属于基础设施，建议放在配置文件中。
*   **CacheSettings**: 缓存服务的初始化配置 (决定使用 Redis 还是 Memory)。

### 2.3 代码中如何读取
推荐使用 `IConfiguration` 接口。

```csharp
// 示例：在 Service 或 Controller 中注入 IConfiguration
public class MyService
{
    private readonly IConfiguration _configuration;

    public MyService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void DoWork()
    {
        // 读取简单节点
        string dbType = _configuration["ConnectionStrings:DBType"];
        
        // 读取复杂节点 (GetSection)
        var ossSection = _configuration.GetSection("Aliyun:Oss");
        string bucket = ossSection["Bucket"];
    }
}
```

> **最佳实践**: 对于复杂的配置节，建议使用 Options 模式 (强类型绑定)，但在本项目中，对于简单的基础设施读取，直接使用 `GetSection` 也是允许的（参考 [StorageExtensions.cs](file:///c:/Users/hongj/source/my-projects/neat/server/API/Extensions/StorageExtensions.cs)）。

---

## 3. 动态配置 (SysConfig 数据库表)

动态配置用于 **业务逻辑控制**，支持在管理后台界面修改，数据存储在数据库的 `SysConfig` 表中。

### 3.1 架构设计
*   **存储方式**: 数据库表 `SysConfig`，核心字段 `Type` (配置类型标识) 和 `JsonData` (JSON 序列化的配置对象)。
*   **实体定义**: [SysConfig.cs](file:///c:/Users/hongj/source/my-projects/neat/server/Model/Entities/System/SysConfig.cs)
*   **传输对象 (DTO)**: 定义具体的配置结构，如 [UploadConfigDto.cs](file:///c:/Users/hongj/source/my-projects/neat/server/Model/Dtos/Config/UploadConfigDto.cs)。

### 3.2 现有配置类型
*   **SysConfigDto**: 网站基本信息 (名称、Logo、备案号)、邮件服务设置、短信设置。
*   **UploadConfigDto**: 文件上传规则 (限制大小、允许后缀、水印设置)。
    *   *区别*: `appsettings.json` 定义 **"连哪个存储桶"**，`UploadConfigDto` 定义 **"允许传多大的文件"**。

### 3.3 开发步骤：如何新增一个业务配置？

假设我们要新增一个“积分奖励配置”。

1.  **定义 DTO**: 在 `Model/Dtos/Config` 下创建 `PointConfigDto.cs`。
    ```csharp
    public class PointConfigDto
    {
        public int DailyLoginPoints { get; set; } = 10;
        public int ArticlePostPoints { get; set; } = 50;
    }
    ```
2.  **定义枚举**: 在 `Common/Enums/ConfigType.cs` (假设存在) 或直接使用字符串常量标识这个类型，如 `PointConfig`。
3.  **读取配置**: 使用 `IConfigService`。
    ```csharp
    // 注入 IConfigService
    public class PointService(IConfigService configService)
    {
        public async Task AddLoginPoints(long userId)
        {
            // 读取配置，ConfigType 需与数据库 Type 字段一致
            var configEntity = await configService.QueryByTypeAsync(ConfigType.PointConfig);
            
            // 反序列化 (根据项目封装情况，可能需要手动反序列化或 Service 已处理)
            var pointConfig = JsonConvert.DeserializeObject<PointConfigDto>(configEntity.JsonData);
            
            // 使用配置
            int points = pointConfig?.DailyLoginPoints ?? 10;
        }
    }
    ```
4.  **配置缓存**: `ConfigService` 内部已实现缓存机制 ([ConfigService.cs](file:///c:/Users/hongj/source/my-projects/neat/server/Services/System/ConfigService.cs))，读取性能较高，无需担心频繁查询数据库。

---

## 4. 混合场景案例分析：文件存储

Neat 项目中的文件存储配置是 **静态与动态结合** 的典型案例。

1.  **静态部分 (`appsettings.json`)**:
    *   定义 **基础设施**。
    *   内容：阿里云 AccessKey、Endpoint、Bucket 名称。
    *   原因：这些连接信息通常在部署时确定，且涉及密钥安全，不适合在后台明文展示或随意修改。
    *   代码位置：[StorageExtensions.cs](file:///c:/Users/hongj/source/my-projects/neat/server/API/Extensions/StorageExtensions.cs)

2.  **动态部分 (`UploadConfigDto` / `SysConfig`)**:
    *   定义 **业务规则**。
    *   内容：`AttachSize` (最大上传大小), `FileExtension` (允许后缀), `WatermarkText` (水印文字)。
    *   原因：运营人员可能需要调整活动期间的上传限制，或者修改水印文案，这属于业务运营范畴。
    *   代码位置：[UploadConfigDto.cs](file:///c:/Users/hongj/source/my-projects/neat/server/Model/Dtos/Config/UploadConfigDto.cs)

## 5. 总结

*   **改了需要重启** -> `appsettings.json`
*   **改了立即生效** -> `SysConfig`
*   **连接串/密钥** -> `appsettings.json`
*   **业务参数/开关** -> `SysConfig`
*   **本地开发特殊配置** -> `appsettings.Local.json`
