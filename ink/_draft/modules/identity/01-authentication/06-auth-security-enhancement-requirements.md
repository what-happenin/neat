---
title: 身份认证安全增强requirements规格说明书 (v1.0)
---

# 身份认证安全增强requirements规格说明书 (v1.0)

## 1. 引言

### 1.1 背景与目标
当前 Neat 项目的身份认证基于 ASP.NET Core Identity + JWT 实现。现有版本在“登录安全防护”和“Token 生命周期管理”方面存在短板，例如：
- 缺乏明确的账户锁定机制，存在暴力破解风险；
- RefreshToken 缺乏显式过期时间，仅依赖“最后登录时间”判断，不够严谨；
- 登出和改密后，旧的凭证（RefreshToken）未在服务端失效，存在安全隐患。

本requirements文档旨在**明确**上述安全增强功能的具体实现方案，消除技术决策的不确定性，指导开发团队直接进行编码实现。

### 1.2 适用范围
- 后端服务：`Neat.Server`
- 涉及模块：`AuthorizeController`, `JwtTokenService`, `ApplicationUser`

---

## 2. 核心技术决策 (Architecture Decisions)

为避免开发过程中的反复讨论，现做出以下强制性技术决策：

1.  **Token 存储策略**：
    - 继续沿用 **数据库存储 RefreshToken** 方案，不引入 Redis。
    - **单设备登录限制**：每个用户仅维护**一个**有效的 RefreshToken。新登录会覆盖旧 Token（即后登录者踢掉先登录者）。
    
2.  **Token 刷新策略 (Rotation)**：
    - 采用 **RefreshToken 旋转 (Rotation)** 机制。
    - 每次调用刷新接口，必须生成**全新**的 AccessToken 和 RefreshToken，并使旧 RefreshToken 立即失效。

3.  **锁定机制**：
    - 完全复用 ASP.NET Core Identity 原生 `Lockout` 功能，不重复造轮子。

---

## 3. 功能requirements详细设计

### FR-01: 登录锁定策略 (Account Lockout)

#### 3.1 业务规则
- **触发条件**：用户连续输入密码errors达到 **5次**。
- **锁定行为**：
    - 账户自动锁定 **15分钟**。
    - 锁定期间，即使用户输入正确密码，也直接拒绝登录。
- **重置条件**：
    - 15分钟后自动解锁。
    - 或管理员在后台手动解锁（调用 `SetLockoutEndDateAsync`）。

#### 3.2 接口响应规范
当登录被锁定时，接口 `POST /auth/login` 必须返回明确的结构化errors：

- **HTTP Status**: `403 Forbidden`
- **Error Code**: `Auth.UserLocked`
- **Message**: "账户已锁定，请于 {解锁时间} 后重试" (时间格式: yyyy-MM-dd HH:mm)。

#### 3.3 实现指引
- 在 `Startup.cs` 或 `Program.cs` 的 Identity 配置中硬编码以下默认值，但允许通过 `appsettings.json` 覆盖：
    ```csharp
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    ```

### FR-02: 令牌生命周期管理 (Token Lifecycle)

#### 4.1 数据模型变更
在 `ApplicationUser` 实体中增加 **显式过期时间** 字段，不再隐式依赖 `LastLoginTime`。

| 字段名 | 类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `RefreshToken` | `string` | No | (现有字段) 刷新令牌哈希值 |
| `RefreshTokenExpiredTime` | `DateTime?` | No | **(新增)** 刷新令牌的绝对过期时间 |

#### 4.2 生成逻辑 (Login/RefreshToken)
- **AccessToken 有效期**：`120分钟` (短效，无状态)。
- **RefreshToken 有效期**：`7天` (长效，用于续期)。
- **逻辑**：
    1. 生成 RefreshToken 字符串。
    2. 计算 `expiredTime = DateTime.Now.AddDays(7)`。
    3. 将两者同时写入数据库 `ApplicationUser` 表。

#### 4.3 校验逻辑 (RefreshToken Flow)
在 `POST /auth/retoken` 接口中，必须按顺序执行以下校验：
1. **存在性校验**：数据库中是否存在该用户的 RefreshToken？
2. **匹配校验**：前端提交的 Token 是否与数据库字段一致？
3. **过期校验**：`DateTime.Now > User.RefreshTokenExpiredTime`？
    - 若已过期：视为无效，返回 HTTP 401，errors码 `Auth.TokenExpired`，前端需跳转登录页。
    - 若未过期：允许刷新。

### FR-03: 主动安全登出 (Secure Logout)

#### 5.1 业务规则
用户点击“退出登录”时，服务端必须销毁当前凭证，防止该 RefreshToken 被再次使用。

#### 5.2 接口逻辑
- **接口**：`POST /auth/logout`
- **动作**：
    1. 获取当前登录用户 ID。
    2. 将数据库中该用户的 `RefreshToken` 和 `RefreshTokenExpiredTime` 字段**置空 (NULL)**。
    3. 调用 `SignInManager.SignOutAsync()` (清理 Cookie，保持兼容性)。
- **结果**：
    - AccessToken：由于是 JWT 且无黑名单机制，在过期前（<120分钟）仍然有效。这是 JWT 的权衡，**可以接受**。
    - RefreshToken：立即失效，攻击者无法续期。

### FR-04: 凭证变更强制下线 (Force Sign-out)

#### 6.1 场景定义
当发生以下敏感操作时，必须强制使该用户的所有 RefreshToken 失效，迫使其重新登录：
1. 用户修改密码 / 重置密码。
2. 管理员在后台修改了该用户的密码。
3. 管理员禁用了该用户。

#### 6.2 实现逻辑
- 在 `ChangePasswordAsync` 或 `ResetPasswordAsync` 成功执行后：
- **必须** 立即执行：
    ```csharp
    user.RefreshToken = null;
    user.RefreshTokenExpiredTime = null;
    await _userManager.UpdateSecurityStampAsync(user); // 关键：更新安全戳
    await _context.SaveChangesAsync();
    ```

### FR-05: 强制修改初始/重置密码 (Force Password Change)

#### 7.1 业务价值
- **安全性**：管理员创建账号或重置密码时通常使用默认密码（如 `123456`），强制改密可防止该弱密码被长期使用。
- **不可抵赖性**：确保账号只有持有者本人知道密码，避免管理员知晓用户密码的风险。

#### 7.2 业务规则
1.  **触发场景**：
    - 管理员 **新建** 账号时。
    - 管理员 **重置** 某个用户的密码时。
2.  **强制流程**：
    - 用户登录成功，但系统检测到“强制改密”标记。
    - 系统返回登录成功（发放 Token），但附加 `mustChangePassword: true` 标记。
    - 前端 **强制跳转** 到修改密码页面，并 **禁用** 其他路由导航，直到改密成功。
3.  **解除条件**：
    - 用户调用“修改密码”接口成功后，后端自动清除该标记。

#### 7.3 数据模型变更
在 `ApplicationUser` 实体中增加字段：

| 字段名 | 类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `ForceChangePassword` | `bool` | Yes | 默认为 `false`。新建/重置时设为 `true`。 |

#### 7.4 接口交互设计
- **Login 接口响应**：
  ```json
  {
      "accessToken": "eyJ...",
      "refreshToken": "...",
      "mustChangePassword": true  // 新增字段
  }
  ```
- **前端处理**：
  检查到 `mustChangePassword === true` 时，使用 `router.push('/change-password')`，并在全局路由守卫中拦截其他跳转。

### FR-06: 密码复杂度控制 (Password Complexity)

#### 8.1 策略目标
防止用户设置 `123456`、`password` 等容易被字典暴力破解的弱密码。

#### 8.2 配置规范 (Identity Options)
使用 ASP.NET Core Identity 标准配置，无需额外造轮子。推荐配置如下（符合一般企业级安全要求）：

| 规则项 | 值 | 说明 |
| :--- | :--- | :--- |
| `RequiredLength` | **8** | 最小长度 8 位 |
| `RequireDigit` | **True** | 必须包含数字 (0-9) |
| `RequireLowercase` | **True** | 必须包含小写字母 (a-z) |
| `RequireUppercase` | **True** | 必须包含大写字母 (A-Z) |
| `RequireNonAlphanumeric` | **True** | 必须包含特殊字符 (!@#$等) |
| `RequiredUniqueChars` | **1** | 至少包含1个不同的字符 |

#### 8.3 实现位置
在 `Startup.cs` 或 `Program.cs` 服务配置中应用：
```csharp
services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;
});
```
- **前端适配**：修改密码表单需增加相应的正则校验提示，或捕获后端 `IdentityResult.Errors` 直接展示errors信息。

---

## 4. 接口变更汇总 (API Contract)

### 4.1 登录接口 (Login)
- **URL**: `/api/auth/login`
- **变更点**: 
    - 增加对“锁定状态”的处理逻辑。
    - 返回体增加 `refreshTokenExpiredTime` 字段（可选，供前端判断是否快过期）。

### 4.2 刷新接口 (Retoken)
- **URL**: `/api/auth/retoken`
- **请求体**: `{ "refreshToken": "..." }`
- **变更点**: 
    - 增加数据库字段 `RefreshTokenExpiredTime` 的比对逻辑。
    - 成功响应：返回**全新**的 `accessToken` 和 `refreshToken`。

### 4.3 登出接口 (Logout)
- **URL**: `/api/auth/logout`
- **变更点**: 必须执行数据库更新操作（清空 Token）。

---

## 5. 配置项 (Configuration)

在 `appsettings.json` 的 `Authentication` 节点下新增配置项：

```json
"Authentication": {
  "Jwt": {
    "SecretKey": "...",
    "Issuer": "NeatAdmin",
    "Audience": "NeatUser",
    "AccessTokenExpiresMinutes": 120,   // AccessToken 有效期
    "RefreshTokenExpiresDays": 7        // RefreshToken 有效期 (新增)
  },
  "Lockout": {                          // 锁定策略 (新增)
    "MaxFailedAccessAttempts": 5,
    "DefaultLockoutTimeSpanMinutes": 15
  }
}
```

## 6. 开发任务拆解 (WBS)

1.  **数据库迁移 (Migration)**:
    - 修改 `ApplicationUser` 实体，添加 `RefreshTokenExpiredTime`。
    - 生成并执行 EF Core Migration。
2.  **配置读取**:
    - 更新 `JwtSettings` 类，映射新增的配置项。
3.  **服务层改造 (JwtTokenService)**:
    - 修改 `CreateTokenAsync`: 写入过期时间。
    - 修改 `GetRefreshTokenAsync`: 增加过期时间校验，实现 Token 旋转。
    - 修改 `RevokeTokenAsync` (新增): 用于登出和改密时的清空操作。
4.  **控制器适配 (AuthorizeController)**:
    - 适配 Logout 接口调用 `RevokeTokenAsync`。
    - 适配 Login 接口处理 `IsLockedOut` 结果。
