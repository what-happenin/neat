# 服务层依赖治理与分层调用规范

## 1. 背景与问题
在当前 `Neat` 项目中，大部分业务逻辑集中在 `Services` 层。随着业务模块增加（如 `Learning`, `Member`, `Article`），出现了以下架构痛点：
- **平级调用混乱**：基础服务（如 `System` 模块）与业务服务（如 `Learning` 模块）混合，容易产生双向依赖或循环引用。
- **职责边界不清**：基础服务（如 `NotifyService`）有时为了业务需求（如“发送课程更新通知”）而直接引用业务实体，导致基础层不再纯粹，难以复用。
- **循环依赖风险**：A服务调用B服务，B服务又调用A服务，导致依赖注入失败或逻辑死锁。

## 2. 架构分层原则 (The Layering Strategy)

为了解决上述问题，建议将 Service 层在逻辑上划分为三个层次。虽然物理上可能仍在同一个程序集，但在引用关系上必须严格遵守 **"自顶向下，禁止反向"** 的原则。

### L0: 基础领域层 (Foundation / Core Domain)
- **定义**：系统最底层的通用能力，不包含任何具体业务逻辑。
- **包含模块**：
  - `System`: `ConfigService`, `FileService`, `UserService` (账号/认证基础), `LogService`.
  - `Notification`: `NotifyService` (纯通道发送，不含业务模板逻辑), `SmsService`, `EmailService`.
- **引用规则**：
  - ✅ 只能引用 `Domain` (实体/DTO) 和 `Core` (工具类)。
  - ❌ **严禁** 引用 L1 业务层服务（如不能在 `UserService` 中注入 `CourseService`）。

### L1: 业务领域层 (Business Domain)
- **定义**：具体的垂直业务模块。
- **包含模块**：
  - `Learning`: `CourseService`, `ChapterService`.
  - `Member`: `MemberService` (会员权益), `PointService`.
  - `Article`: `ArticleService`.
- **引用规则**：
  - ✅ 可以引用 L0 基础层（如 `CourseService` 可以调用 `FileService` 处理上传，调用 `NotifyService` 发送通知）。
  - ⚠️ **谨慎** 平级引用：不同业务模块间尽量减少直接调用。如果 `OrderService` 需要校验 `Course` 信息，可以通过只读接口或聚合层处理。

### L2: 应用/聚合层 (Application / Orchestration)
- **定义**：负责跨模块的业务流程编排。它本身不处理领域逻辑，而是作为“指挥官”协调 L0 和 L1。
- **包含模块**：
  - 比如 `UserRegistrationAppService` (注册流程), `OrderProcessingAppService`.
- **引用规则**：
  - ✅ 可以引用所有 L0 和 L1 服务。
  - 作用：当一个操作涉及多个模块时（例如：注册用户(System) -> 创建会员档案(Member) -> 发送欢迎券(Marketing)），由此层负责组装。

---

## 3. 解决“平级/循环调用”的技术方案

当遇到 "A模块需要触发B模块逻辑" 或 "基础模块需要业务数据" 时，请采用以下方案解耦：

### 方案 A：事件驱动 (Event-Driven Architecture) —— **推荐**
**场景**：基础服务发生变动，需要触发业务逻辑（例如：用户注册成功后，需要初始化会员积分）。
**做法**：
1. `UserService` 完成注册，发布 `UserRegisteredEvent`。
2. `UserService` **不知道** 积分系统的存在。
3. `MemberService` (或专门的 EventHandler) 订阅该事件，执行积分初始化。
**优点**：完全解耦，基础层保持纯净。
**技术栈**：`MediatR` (进程内), `CAP` (分布式), 或简单的 C# `event`.

### 方案 B：聚合服务 (Facade Pattern)
**场景**：一个接口需要同时操作多个模块的数据。
**做法**：
1. 不要让 `Service A` 去调 `Service B`。
2. 创建一个新的 `Facade` Service (或 Controller 直接协调)。
3. `Facade` -> 调用 `Service A`。
4. `Facade` -> 调用 `Service B`。
**示例**：
```csharp
// ❌ 错误做法
class UserService {
    void Register() {
        _repo.AddUser();
        _memberService.InitPoint(); // 依赖了业务层
    }
}

// ✅ 正确做法 (AppService/Facade)
class RegistrationAppService {
    void RegisterUserFlow() {
        var user = _userService.Register(); // L0
        _memberService.InitPoint(user.Id);  // L1
        _notifyService.SendWelcome(user);   // L0
    }
}
```

### 方案 C：接口回调 / 依赖倒置 (Dependency Inversion)
**场景**：基础服务确实需要获取业务数据（例如：`NotifyService` 需要获取不同业务实体的详情链接）。
**做法**：
1. 在 `Contracts` 层定义一个接口 `INotifyContentProvider`。
2. `NotifyService` 依赖这个接口。
3. 业务层 (`CourseService`) 实现这个接口。
4. DI 容器中注册实现。
**结果**：`NotifyService` 只依赖接口，不依赖具体实现类。

---

## 4. Neat 项目落地建议

结合当前项目结构 (`server/Services`)，建议采取以下渐进式重构：

1. **识别基础服务**：
   - 确认 `System` (User, Config, File) 和 `Notification` 为 **L0 基础层**。
   - 检查这些服务，确保它们 **没有** `using Services.Learning;` 或 `using Services.Member;` 等命名空间。

2. **剥离聚合逻辑**：
   - 如果发现 `UserService` 中有大量关于“会员等级”、“课程购买”的逻辑，请将其剥离。
   - 可以新建 `Services/Orchestrators` 或 `Services/App` 目录，存放跨模块的流程控制代码。

3. **引入事件总线 (轻量级)**：
   - 鉴于项目规模，建议引入 `MediatR` 或简单的进程内 EventBus。
   - 示例：`UserCreatedEvent` -> `MemberModuleHandler`。

4. **规范代码引用**：
   - 在 Code Review 时，重点检查 `using` 引用。
   - 基础模块代码中，如果出现了业务模块的 DTO/Entity，通常是架构腐化的坏味道。

## 5. 总结图示

```mermaid
graph TD
    subgraph "L2: Orchestration (App Layer)"
        RegistrationFacade
        OrderProcessFacade
    end

    subgraph "L1: Business Domain"
        CourseService
        MemberService
        OrderService
    end

    subgraph "L0: Foundation / Core"
        UserService
        ConfigService
        NotifyService
        FileService
    end

    RegistrationFacade --> UserService
    RegistrationFacade --> MemberService
    RegistrationFacade --> NotifyService
    
    CourseService --> FileService
    CourseService --> UserService
    
    MemberService --> UserService

    %% 禁止红线
    UserService -.->|❌ 禁止调用| MemberService
    NotifyService -.->|❌ 禁止调用| CourseService
```
