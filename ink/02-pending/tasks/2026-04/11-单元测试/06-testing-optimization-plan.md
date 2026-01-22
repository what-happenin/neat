# 单元测试与集成测试优化方案建议

> **现状分析**:
> 目前项目已包含基础的测试架构 (`UnitTests` + `IntegrationTests`)，并配置了基于 `WebApplicationFactory` + `InMemory Database` 的集成测试环境。
> **存在问题**: 集成度较为初级，缺乏方便的鉴权 (Auth) 辅助、数据预置 (Seeding) 和覆盖率规划。

---

## 1. 必须优化的基础设施 (Infrastructure)

在编写更多业务测试之前，建议先完善以下 3 个基础设施。这将磨刀不误砍柴工，极大降低后续写测试的难度。

### 1.1 封装“一键登录”辅助方法
**现状**: 每次测试需要登录接口的代码都要手写 `PostAsJsonAsync("/login")`，代码重复且繁琐。
**建议**: 在 `IntegrationTestBase` 或 `CustomWebApplicationFactory` 中封装 `AuthenticateAsync()` 方法。

```csharp
// 目标效果：测试代码只需一行就能获得“管理员权限”
var client = _factory.CreateClient();
await _factory.AuthenticateAsync(client, "admin"); // 自动登录并设置 Header
```

### 1.2 数据预置 (Data Seeding)
**现状**: `CustomWebApplicationFactory` 中的 `EnsureCreated()` 只是建了空表。测试时如果需要一个“已存在的用户”或“默认配置”，都需要在每个测试里手动创建，非常麻烦。
**建议**: 在 `CustomWebApplicationFactory` 的 `ConfigureWebHost` 中注入种子数据。
*   **必须预置**: 默认管理员账号 (admin)、默认角色、系统基础字典。
*   这样测试代码就可以直接假设 `db.Users.First(x => x.UserName == "admin")` 是存在的。

### 1.3 统一测试基类 (Test Base Class)
**现状**: 每个测试类都重复写构造函数注入 Factory。
**建议**: 创建 `IntegrationTestBase` 类。
```csharp
public class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory<Program>>
{
    protected readonly HttpClient _client;
    protected readonly CustomWebApplicationFactory<Program> _factory;

    public IntegrationTestBase(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }
}
// 以后写测试直接继承这个基类，_client 拿来就用
```
**已完成**: 已创建 `IntegrationTestBase` 类，并重构了 `AuthorizeApiTests`。

---

## 2. 必须覆盖的测试场景 (Must-Have)

作为小团队，不要追求 100% 覆盖率（那是大公司的 KPI）。你需要优先覆盖那些**“一旦挂了全公司都得加班”**的核心功能。

### 2.1 P0 级：核心链路 (Core Flow)
这些功能如果不通，系统等于不可用。
*   **认证与授权 (Auth)**:
    *   登录成功是否返回 Token？
    *   错误的密码是否返回 400/401？
    *   不带 Token 访问 `[Authorize]` 接口是否被拒绝？
*   **数据权限 (Data Scope)**:
    *   用户A 是否**真的**看不到 用户B 的数据？（这是 InMemory 数据库测试的重点，防止 SQL `Where` 条件漏写）。

### 2.2 P1 级：核心业务 (Key Business)
针对本项目 (`Testing` 模块)：
*   **试卷生成 (Test Paper Generation)**:
    *   如果逻辑中有“随机抽取题目”，必须写单元测试验证随机算法是否公平，或者是否会报错（如题目不够时）。
*   **题库导入 (Import)**:
    *   Excel 解析逻辑（通常很脆弱，容易空指针）。

---

## 3. 优化路线图 (Roadmap)

建议按以下顺序执行优化：

1.  **Week 1: 改造基座**
    *   实现 `IntegrationTestBase`。
    *   实现 `AuthenticateAsync` 自动登录助手。
    *   在 `CustomWebApplicationFactory` 中加入 `SeedData` (至少包含 admin 用户)。

2.  **Week 2: 覆盖 P0**
    *   为 `AuthController` 补全测试。
    *   随便找一个简单的 CRUD (如 `QuestionBankController`) 编写“增删改查”完整测试，作为后续开发的**样板代码 (Boilerplate)**。

3.  **Week 3: 持续集成**
    *   确保 `git push` 后，CI 流水线会自动运行 `dotnet test`。只有测试变绿才允许合并代码。

---

## 4. 关于 InMemory 数据库的警告

目前使用的是 `Microsoft.EntityFrameworkCore.InMemory`。
*   **优点**: 极快，无需安装任何软件。
*   **缺点**: 它不是关系型数据库。它**不支持**外键约束检查、复杂的 SQL 函数 (如 `DateDiff`)、事务隔离级别。
*   **建议**: 
    *   对于当前阶段（小团队、MVP），**InMemory 足够了**。
    *   如果未来发现“测试通过但上线报错”（通常是因为 SQL 语法差异），则需要考虑升级为 **Testcontainers** (在 Docker 中启动真实的 SQL Server/PostgreSQL 进行测试)，但这会增加运行测试的时间成本。
