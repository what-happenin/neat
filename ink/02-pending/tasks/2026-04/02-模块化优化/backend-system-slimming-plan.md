# 后端 System 模块瘦身方案 (Backend System Slimming Plan)

> **状态**: 待定 (Pending)
> **创建时间**: 2026-01-20
> **背景**: 当前 `Services/System` 目录臃肿，包含大量非核心业务（如CMS、支付、消息通知），导致 System 模块职责不单一，维护成本高。
> **目标**: 将非核心业务拆分到独立的模块（CMS, Payment, Message），实现“核心稳定，扩展灵活”。

## 1. 现状分析 (Current State)

目前 `server/Services/System` 和 `server/API/Controllers/System` 混合了基础架构和具体业务逻辑。

### 1.1 待拆分文件清单

| 模块归属 | Service (原位置: Services/System) | Controller (原位置: API/Controllers/System) |
| :--- | :--- | :--- |
| **CMS** | `SiteService.cs`<br>`SiteChannelService.cs`<br>`SiteMenuService.cs`<br>`SiteOAuthService.cs`<br>`SiteOAuthLoginService.cs` | `SiteController.cs`<br>`SiteChannelController.cs`<br>`SiteMenuController.cs`<br>`SiteOAuthController.cs`<br>`SiteOAuthLoginController.cs` |
| **Payment** | `PaymentService.cs`<br>`SitePaymentService.cs` | `PaymentController.cs`<br>`SitePaymentController.cs` |
| **Message** | `NotifyTemplateService.cs`<br>`SmsService.cs` | `NotifyTemplateController.cs` |

### 1.2 保留文件 (Kernel)

以下文件保留在 `System` 模块，作为系统的核心骨架：
- `UserService.cs` (用户)
- `SysOrgService.cs` (组织架构)
- `SysAppService.cs` (应用接入)
- `ConfigService.cs` (系统配置)
- `FileAssetService.cs` / `FileService.cs` (文件服务)
- `AreaService.cs` (行政区划)
- `JobService.cs` (定时任务)
- `JwtTokenService.cs` (认证)
- `DataPermissionGuard.cs` (数据权限)

## 2. 实施方案 (Execution Plan)

由于涉及大量文件移动和命名空间修改，建议分模块逐步执行，或者编写 PowerShell 脚本批量处理。

### 2.1 目录结构调整

在 `server/Services` 和 `server/API/Controllers` 下新建目录：

```text
server/
├── Services/
│   ├── CMS/          <-- 新建
│   ├── Payment/      <-- 新建
│   └── Message/      <-- 新建
└── API/
    └── Controllers/
        ├── CMS/      <-- 新建
        ├── Payment/  <-- 新建
        └── Message/  <-- 新建
```

### 2.2 命名空间重构 (Namespace Refactoring)

文件移动后，必须更新命名空间以符合 C# 规范。

*   **CMS**: `Services.System` -> `Services.CMS`, `API.Controllers.System` -> `API.Controllers.CMS`
*   **Payment**: `Services.System` -> `Services.Payment`, `API.Controllers.System` -> `API.Controllers.Payment`
*   **Message**: `Services.System` -> `Services.Message`, `API.Controllers.System` -> `API.Controllers.Message`

### 2.3 依赖注入更新 (Dependency Injection)

检查 `Program.cs` 或 `ServiceCollectionExtensions.cs` 中的服务注册代码：

```csharp
// 现状
services.AddScoped<SiteService>(); // 引用了 using Services.System;

// 修改后
using Services.CMS; // 需要新增引用
services.AddScoped<SiteService>();
```

### 2.4 API 路由兼容性策略 (Route Compatibility)

这是一个**高风险点**。默认情况下，Controller 移动位置不影响路由（只要 Controller 名称不变），除非路由定义使用了 `[Route("[controller]")]` 且依赖于某种约定，或者我们想同时更改 URL 结构。

*   **策略 A (保守 - 推荐)**: 保持 API 路径不变。
    *   即使文件移到了 `API/Controllers/CMS/SiteController.cs`，只要 Controller 类名没变，且没有区域(Area)限制，路由通常保持 `/api/site` 或 `/api/system/site` (取决于原有的 Route Attribute)。
    *   **检查**: 如果原 Controller 有 `[Route("api/system/[controller]")]`，移动后建议改为显式路由 `[Route("api/system/site")]` 以保持兼容，或者批量替换前端调用路径后，改为 `[Route("api/cms/[controller]")]`。

*   **策略 B (彻底重构)**: 更新 API 路径。
    *   将路由改为 `api/cms/site`。
    *   **代价**: 需要全量搜索替换前端 (`admin/src/api/*`) 的所有 API 请求路径。

## 3. 脚本化执行建议 (Scripting)

鉴于手动修改容易出错，建议编写 PowerShell 脚本执行以下步骤：

1.  **Move-Item**: 移动文件到新目录。
2.  **Replace-Content**:
    *   在移动后的文件中，将 `namespace Services.System` 替换为 `namespace Services.CMS` (依此类推)。
    *   在移动后的文件中，将 `namespace API.Controllers.System` 替换为 `namespace API.Controllers.CMS`。
3.  **Global Search & Replace**:
    *   在整个解决方案中搜索 `using Services.System;`。
    *   如果该文件使用了 `SiteService`，则添加 `using Services.CMS;`。
    *   *注：这一步脚本化难度较大，建议利用 IDE (Visual Studio / JetBrains Rider) 的 "Move Type to Another Namespace" 重构功能，它会自动处理引用。*

## 4. 风险评估 (Risk Assessment)

1.  **合并冲突 (Merge Conflicts)**: 如果团队其他成员正在修改 `SiteService.cs`，移动文件将导致巨大的合并冲突。
    *   *缓解*: 选在代码冻结期或周末进行，通知全员。
2.  **前端中断**: 如果 API 路由发生变化且前端未同步，会导致功能瘫痪。
    *   *缓解*: 采用“策略 A”，保持路由不变。
3.  **循环依赖**: 拆分后，如果 Kernel 依赖了 Extension（例如 User 依赖 Site），会导致架构设计上的循环依赖。
    *   *缓解*: 确保依赖方向是单向的：`Extension -> Kernel`。如果 Kernel 需要调用 Extension，应使用事件总线 (EventBus) 或接口抽象。

## 5. 待办事项 (Action Items)

- [ ] 确认当前分支无未提交的更改。
- [ ] 使用 IDE 的重构工具尝试移动一个 Service (如 `SmsService`) 验证引用更新情况。
- [ ] 决定 API 路由策略 (保持不变 vs 更新)。
- [ ] 执行拆分。
- [ ] 运行全量单元测试和集成测试。
