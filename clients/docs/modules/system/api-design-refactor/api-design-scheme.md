---
title: API 接口设计方案 (v1.0 · 已废弃)
---

> **DEPRECATED 已废弃**：本方案主张「取消 admin/client 区分、双路由兼容、暂不加版本号」，已被 [API 设计规范](../../../architecture/standards/api-design-specs.md) 全面取代。本页仅作历史追溯，**请勿据此开发**。

# API 接口设计方案 (v1.0)

> **版本**: 1.0
> **适用场景**: 10人左右研发团队、快速迭代、模块化单体架构
> **核心目标**: 统一规范、降低维护成本、可扩展

## 一、 核心原则 (Core Principles)

1. **资源导向 (Resource Oriented)**: URL 只描述“资源”，不描述“身份”。
    * ✅ `/api/learning/courses` (获取课程)
    * ❌ `/admin/learning/courses` (管理员获取课程 - errors，身份应由 Token 决定)
2. **实用主义 (Pragmatism)**:
    * 不盲目追求完美 RESTful (必要时允许动词，如 `/publish`)。
    * **暂不引入版本号** (内部开发直接迭代，避免维护多版本成本)。
3. **模块化 (Modularity)**: 接口分组与代码工程结构保持一致 (System, Learning, Testing)。

---

## 二、 URL 路由规范

统一前缀，取消 `admin` / `client` 区分。

### 1. 标准格式

```
/api/{module}/{resource}[/{id}]/{action}
```

* **Prefix**: 统一使用 `/api`。
* **Module**: 业务模块名 (对应文件夹/命名空间)，小写。
    * `system` (系统: 用户, 角色, 字典, 站点)
    * `learning` (学习: 课程, 目录)
    * `testing` (测评: 题库, 试卷)
    * `member` (会员)
* **Resource**: 资源名，**复数**，小写。
* **Action** (可选): 特殊动作，动词。

### 2. 对比示例

| 场景 | 旧方式 (存在问题) | **新规范 (推荐)** | 说明 |
| :--- | :--- | :--- | :--- |
| **系统区域** | `/admin/area` | `/api/system/areas` | 移除 admin，复数资源 |
| **站点详情** | `/admin/site/{id}` | `/api/system/sites/{id}` | 统一入口 |
| **前台站点** | `/client/site/{key}` | `/api/system/sites/key/{key}` | 特殊查询用明确路径 |
| **发布课程** | `/learning/course/publish` | `/api/learning/courses/{id}/publish` | 资源+ID+动作 |

---

## 三、 Controller 开发规范

### 1. 为什么不拆分 Admin/Client Controller？
在小团队开发中，**推荐合并**。

* **代码复用**: 实体(Entity)、服务(Service)、DTO 往往是高度重合的。
* **维护成本**: 拆分后，加一个字段需要改两个 Controller，容易漏改。
* **权限控制**: 通过 `[Authorize]` 属性控制，而不是通过拆分文件。

### 2. 命名与结构

* **类名**: `{Module}{Resource}Controller` (避免同名冲突，如 `SystemSiteController`)
* **特性**:

    ```csharp
    [Route("api/[controller]")] // 或显式指定 [Route("api/testing/questions")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "testing")] // 必须指定分组
    public class QuestionController : ControllerBase { ... }
    ```

### 3. 如何区分前后台逻辑？
同一个 Controller 中，通过**方法名**或**路由**区分（如果逻辑差异巨大）。

```csharp
// 1. 通用查询 (后台用，或者前台列表用)
[HttpGet]
[Authorize("ManagePolicy")] // 只有管理员能调
public Task<IActionResult> GetList([FromQuery] PageParam param) { ... }

// 2. 详情 (通用)
[HttpGet("{id}")]
public Task<IActionResult> Get([FromRoute] int id) { ... }

// 3. 前台专用逻辑 (如需要加密、特殊过滤)
[HttpGet("public/{key}")] // 显式路由区分
[AllowAnonymous] // 允许匿名
public Task<IActionResult> GetPublicInfo([FromRoute] string key) { ... }
```

---

## 四、 版本控制策略 (Versioning)

**目前决策**: **不需要**物理版本号。

### 1. 为什么现在不加？

* **成本**: 引入版本号意味着要维护 `v1` 和 `v2` 两套代码。对于 10 人团队，requirements变更频繁，维护旧版本是巨大的负担。
* **现状**: 前端(Web/App)通常是自己人开发，接口变了，前端跟着改即可（Breaking Change 内部消化）。

### 2. 什么时候加？

* 当有**外部第三方**接入时。
* 当 App 发版后无法强制更新，且新接口彻底不兼容旧 App 时。

### 3. 未来如何扩展？
如果未来必须加，推荐使用 `Microsoft.AspNetCore.Mvc.Versioning` 组件。
无需修改 URL (如 `/api/v1/...`)，推荐使用 **Header 版本控制**：

* 请求头: `api-supported-versions: 1.0`
* 这种方式对现有 URL 侵入最小。

---

## 五、 Swagger 分组配置

放弃 `Admin` / `Default` 分组，采用**领域模块**分组。

### 1. 推荐分组

* `System`: 系统基础 (Site, Area, User, Role)
* `Member`: 会员中心
* `Learning`: 课程学习
* `Testing`: 考试测评

### 2. 代码实现 (Extensions/SwaggerExtensions.cs)
修改 Swagger 配置，使其自动识别 `ApiExplorerSettings`。

```csharp
// 示例配置
options.SwaggerDoc("system", new OpenApiInfo { Title = "系统模块" });
options.SwaggerDoc("learning", new OpenApiInfo { Title = "学习模块" });
// ...

options.DocInclusionPredicate((docName, apiDesc) =>
{
    // 根据 Controller 上的 GroupName 属性进行匹配
    if (!apiDesc.ActionDescriptor.EndpointMetadata.OfType<ApiExplorerSettingsAttribute>().Any())
        return docName == "system"; // 默认归到 system 或其他

    var groupName = apiDesc.ActionDescriptor.EndpointMetadata
        .OfType<ApiExplorerSettingsAttribute>()
        .FirstOrDefault()?.GroupName;

    return docName == groupName;
});
```

---

## 六、 现有代码重构与迁移指南 (Migration)

针对你提到的现有代码问题，按以下步骤处理：

### 1. 新模块 (Testing / Learning)

* **直接执行新规范**。
* Controller 加上 `[Route("api/testing/questions")]`。
* Swagger 加上 `[ApiExplorerSettings(GroupName = "testing")]`。

### 2. 旧模块 (System / Member) - SiteController / AreaController

* **现状**: 路由混乱 (`admin/site`, `/client/site`)，混杂在一起。
* **第一步 (兼容)**: 保持现有 `[Route("admin/...")]` 不动，保证现有后台不挂。
* **第二步 (新增)**: 在 `SiteController` 上新增一个 **并列** 的 Route 特性：

    ```csharp
    [Route("admin/site")] // 兼容旧的
    [Route("api/system/sites")] // 新的规范
    public class SiteController ...
    ```

    *这样同一个接口可以通过两个 URL 访问，前端可以逐步迁移。*

### 3. Swagger 调整

* 修改 `SwaggerExtensions.cs`，去掉 `v8` / `admin` 这种无意义的分组。
* 统一改为 `System`, `Learning` 等模块名。
* 给旧的 Controller 补上 `[ApiExplorerSettings(GroupName = "system")]`。

---

## 七、 总结 (Summary)

1. **URL**: `/api/{module}/{resource}`
2. **Controller**: 只有一个，不拆 Admin/Client。
3. **Admin Prefix**: 去掉。权限由 Token 决定。
4. **Version**: 暂不加。
5. **Swagger**: 按模块分。

此方案既解决了 `SiteController` 路由混乱的问题，也为新模块 `QuestionController` 提供了清晰的指引，且不需要引入复杂的版本控制组件。
