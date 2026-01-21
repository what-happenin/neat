# L0 基础服务开发规范

## 1. 什么是 L0 基础服务？

**L0 基础服务 (Foundation Services)** 是系统的基石，提供通用的、不依赖于具体业务场景的基础能力。
在本项目中，主要包含以下目录下的服务：
- `Services/System`：系统级配置、用户、组织、文件、站点设置等。
- `Services/Notification`：通用的通知发送能力（邮件、短信、站内信通道）。

它们类似于操作系统的 API，被上层应用（L1 业务层）调用，但绝不应该反过来依赖上层应用。

## 2. 核心原则

### 2.1 严禁反向引用 (No Upward Dependency)
*   **规则**：L0 服务 **严禁** 引用 L1 业务层（如 `Learning`, `Member`, `Article`）的 Service、Entity 或 DTO。
*   **原因**：基础层一旦依赖业务层，会导致架构循环依赖，使得基础层无法复用，且业务层的变动会波及基础层稳定性。
*   **错误示例**：
    *   ❌ 在 `UserService` 中注入 `MemberService` 来初始化会员积分。
    *   ❌ 在 `NotifyService` 中引用 `Course` 实体来解析课程名称。

### 2.2 避免内部循环依赖 (No Circular Dependency)
虽然 L0 服务之间允许相互调用，但必须遵循 **单向依赖** 链，避免 A->B->A 的死锁。
建议的 L0 内部层级（由底向上）：
1.  **原子级**：`ConfigService` (配置), `LogService` (日志)。它们不依赖任何人。
2.  **组件级**：`FileService`, `SmsService`, `EmailService`。它们可能依赖 `ConfigService` 读取配置。
3.  **聚合级**：`UserService`, `SysOrgService`, `NotifyService`。它们可能依赖 Config 或 File，但 Config 不应依赖 User。

### 2.3 数据解耦策略
如果 L0 服务确实需要业务层的数据（例如 `NotifyService` 需要知道“课程名称”来发送通知），请使用以下手段：
*   **传入参数化**：将业务数据处理成通用字符串/字典传入，而不是直接传实体对象。
*   **事件驱动**：L0 只管发布事件（如 `UserCreated`），业务层监听事件并处理后续逻辑。
*   **接口抽象**：在 `Contracts` 定义接口 `IContentProvider`，由业务层实现，L0 注入接口。

---

## 3. 开发检查清单 (Checklist)

在开发或修改 `Services/System` 和 `Services/Notification` 下的代码时，请自查：

- [ ] **引用检查**：`using` 列表中是否出现了 `Services.Learning`, `Services.Member`, `Domain.Entities.Learning` 等业务命名空间？如有，**立即删除**。
- [ ] **依赖注入检查**：构造函数中是否注入了业务层的 Service？如有，需重构为事件或聚合层调用。
- [ ] **通用性检查**：这段代码是否包含了特定的业务逻辑（如“判断课程是否过期”）？如果是，它应该移到业务层。

## 4. 目录与职责对照表

| 服务文件 (举例) | 归属 | 职责 | 允许依赖 | 禁止依赖 |
| :--- | :--- | :--- | :--- | :--- |
| `ConfigService.cs` | L0 System | 读取系统/站点配置 | Database, Cache | User, File, 任何业务层 |
| `FileService.cs` | L0 System | 文件上传、存储管理 | Config | User, Course, Article |
| `UserService.cs` | L0 System | 账号认证、角色管理 | Config, File, Org | Member, Student, Teacher |
| `NotifyService.cs` | L0 Notification | 消息分发通道 | User, Config | Order, Exam, Course |
| `SysOrgService.cs` | L0 System | 组织架构管理 | User, Config | - |

---

> **记住**：System 模块是给所有人用的，如果它依赖了某一个具体的业务，它就不再是通用的 System 了。
