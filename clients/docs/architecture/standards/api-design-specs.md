---
title: API 设计规范
order: 20
lastUpdated: true
---

# API 设计规范

> **适用范围**: 所有后端 API 开发人员

## 一、 引言

本规范旨在统一后端 API 的设计与开发风格，确保接口的可读性、可维护性和扩展性。所有新开发的模块必须严格遵循本规范，旧模块在重构时逐步迁移至本规范。

---

## 二、 API 路由规范 (URL Routing Standards)

### 1. 标准 URL 格式

API URL 应遵循 **RESTful** 风格，以**资源**为核心。

```text
/api/{module}/{resource}[/{id}]/[{action}]
```

* **前缀 (Prefix)**: 统一使用 `/api`。
* **模块 (Module)**: 对应业务模块名称，全小写。
* **资源 (Resource)**: 对应业务实体名称，**使用复数**，全小写，多单词使用中划线连接 (kebab-case)。
* **ID**: 资源的唯一标识。
* **动作 (Action)**: 可选。当标准 HTTP 动词无法满足时使用，如 `publish`, `approve` 等。

### 2. 模块定义 (Modules)

| 模块代码 | 说明 | 包含内容示例 |
| :--- | :--- | :--- |
| `system` | 系统模块 | 用户 (users), 角色 (roles), 字典 (dictionaries), 站点 (sites) |
| `member` | 会员模块 | 会员 (members), 积分 (points), 充值 (recharges) |
| `learning` | 学习模块 | 课程 (courses), 目录 (catalogs), 进度 (progresses) |
| `testing` | 测评模块 | 试卷 (test-papers), 题库 (question-banks), 题目 (questions) |

### 3. 命名示例

| 操作 | 推荐 URL | 说明 |
| :--- | :--- | :--- |
| 获取题目列表 | `GET /api/testing/questions` | 资源复数 |
| 获取单题详情 | `GET /api/testing/questions/{id}` | 指定 ID |
| 创建新题目 | `POST /api/testing/questions` | 标准 POST |
| 发布试卷 | `POST /api/testing/test-papers/{id}/publish` | 自定义动作 |

### 4. 兼容性支持 (Legacy Support)

为了保证前端现有功能不受影响，在重构期间需采用**双路由 (Dual Route)** 策略。

* 保留旧的 `admin` 或 `client` 路由。
* 新增符合规范的 `/api` 路由。
* 旧路由建议标记为将来废弃（注释说明）。

---

## 三、 控制器开发规范 (Controller Standards)

### 1. 命名规则

控制器类名应遵循 `{Module}{Resource}Controller` 格式，避免跨模块同名冲突。

* ✅ `MemberController` (会员模块)
* ✅ `QuestionController` (测评模块)
* ✅ `SystemSiteController` (若 System 模块下有 Site，避免与 Client 端的 Site 冲突时可加前缀，但在本规范中推荐统一为一个 Controller)

### 2. 必需特性 (Attributes)

每个 Controller 必须包含以下特性配置：

```csharp
// 1. 兼容旧路由 (保留直到前端完全迁移)
[Route("testing/question")]
// 2. 新标准路由
[Route("api/testing/questions")]
// 3. API 标识
[ApiController]
// 4. Swagger 分组 (必须指定，对应模块名)
[ApiExplorerSettings(GroupName = "testing")]
public class QuestionController : ControllerBase
{
    // ...
}
```

### 3. 方法实现

* **依赖注入**: 使用 Primary Constructor (C# 12) 或构造函数注入 Service。
* **逻辑分离**: 不再物理拆分 Admin/Client Controller。
    * 若逻辑一致，通过 `[Authorize]` 控制权限。
    * 若逻辑差异大，通过不同 Action 方法区分 (e.g., `GetPublicInfo`).

---

## 四、 请求与响应 (Request & Response)

### 1. HTTP 方法

严格使用 HTTP 动词表达语义：

* `GET`: 获取资源 (查询)
* `POST`: 创建资源
* `PUT`: 更新资源 (通常为全量)
* `PATCH`: 更新资源 (部分更新)
* `DELETE`: 删除资源

### 2. 参数绑定

* **URL 路径参数**: 使用 `[FromRoute]`。例如 ID。
* **查询字符串**: 使用 `[FromQuery]`。例如分页参数、筛选条件。
* **请求体**: 使用 `[FromBody]`。例如创建或更新的 DTO。

### 3. 响应格式

* **成功**: 使用 `Ok(data)` 返回 200 状态码。
* **业务errors**: 抛出 `ResponseException("errors信息")`，由全局异常过滤器捕获并返回统一errors格式。
* **未授权**: 返回 401 Unauthorized。
* **禁止访问**: 返回 403 Forbidden。

---

## 五、 文档规范 (Documentation)

### 1. XML 注释

Controller 和 Action 必须包含 XML 注释，Swagger 会自动读取生成文档。

```csharp
/// <summary>
/// 获取试卷详情
/// </summary>
/// <param name="id">试卷ID</param>
/// <returns>试卷详细信息</returns>
[HttpGet("{id}")]
public async Task<IActionResult> Get([FromRoute] int id) { ... }
```

### 2. Swagger 分组

确保 `SwaggerExtensions.cs` 已配置对应的模块分组，并在 Controller 上正确标记 `[ApiExplorerSettings(GroupName = "{module}")]`。

---

## 六、 安全规范 (Security)

### 1. 权限控制

默认所有接口均需鉴权，除非明确允许匿名。

* **需要登录**: 使用 `[Authorize]`。
* **需要特定权限**: 使用 `[PermissionAuthorize(Permissions.System.User.View)]`。权限码规范为「小写 + 冒号」（`模块:资源:动作`），定义集中在 `server/src/Core/Constants/Permissions.*.cs`；需要按请求上下文隔离时使用动态模板（如 `Permissions.Article.Dynamic.View` = `article:channel_{channelId}:view`）。
* **允许匿名**: 显式使用 `[AllowAnonymous]` (仅限登录、公开配置等接口)。

### 2. 数据安全

* 敏感数据（如密码）绝对不能明文返回。
* 列表查询必须支持分页，防止全量拉取导致内存溢出。
