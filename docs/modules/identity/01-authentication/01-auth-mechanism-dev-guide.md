---
title: 身份认证开发文档（Neat 项目）
---

# 身份认证开发文档（Neat 项目）

> 范围说明：本篇只关注「身份认证」相关能力，包括登录 / 登出、JWT Token 生成与校验、刷新机制、密码重置与策略、Token 失效行为等，不涉及管理员管理、用户列表等后台管理功能。

---

## 1. 模块定位与边界

- 本模块负责：
  - 用户如何证明“我是我”（用户名密码、手机验证码、第三方登录）；
  - 系统如何签发与校验 Token（JWT + RefreshToken）；
  - Token 在什么情况下生效 / 失效；
  - 密码如何设置 / 重置（策略目前偏基础，可后续增强）。
- 不负责：
  - 用户 / 管理员列表、增删改查（由 ManagerService 等模块负责）；
  - 菜单权限、数据权限、组织架构的具体规则（见对应模块文档）。

主要涉及代码：

- 控制器（对外接口）：
  - [AuthorizeController](file:///c:/Users/hongj/source/my-projects/neat/server/API/Controllers/System/AuthorizeController.cs)
- 认证服务：
  - [JwtTokenService](file:///c:/Users/hongj/source/my-projects/neat/server/Services/System/JwtTokenService.cs)
- 身份模型（只提到关键点）：
  - `ApplicationUser`、`ApplicationRole`、Identity 相关表（定义在 Model 层与 AppDbContext 中）。

---

## 2. 技术栈与整体架构

### 2.1 使用的框架与库

- ASP.NET Core Identity
  - 负责：用户模型、密码 Hash、登录验证、锁定策略、密码重置 Token 等。
  - 核心类型：
    - `UserManager<ApplicationUser>`
    - `SignInManager<ApplicationUser>`
    - `RoleManager<ApplicationRole>`
- JWT（JSON Web Token）
  - 用作访问接口的凭证（AccessToken）；
  - 使用对称加密密钥（HMAC-SHA256）签名。
- 自定义认证服务
  - `JwtTokenService` 实现 `ITokenService`：
    - 统一封装登录 / 刷新 / 重置密码 / 生成 Token 等操作；
    - 使用项目统一的 `IDbContextFactory` + `_context` 访问数据库。

### 2.2 配置项

JWT 相关配置通过 `IConfiguration` 注入，常见键如下（读取路径见 `JwtTokenService.CreateTokenAsync`）：

- `Authentication:Issuer`：JWT 签发者（Issuer）；
- `Authentication:Audience`：JWT 接收者（Audience）；
- `Authentication:SecretKey`：对称加密密钥（用于签名）；
- `Authentication:Expired`：AccessToken 过期时间（分钟）。

> 建议：SecretKey 长度足够、保存在安全位置，不应提交到公开仓库。

---

## 3. 登录流程（Authentication）

### 3.1 用户名密码登录

接口入口：

- 路由：`POST /auth/login` 或 `POST /api/system/auth/login`
- 控制器方法：`AuthorizeController.Login`  
  [AuthorizeController.cs](file:///c:/Users/hongj/source/my-projects/neat/server/API/Controllers/System/AuthorizeController.cs#L39-L48)

调用链：

1. 控制器接收 `LoginDto`（包含 UserName、Password、验证码等）。
2. 调用 `JwtTokenService.LoginAsync(LoginDto)`：
   - 建立 DbContext：  
     `_context = _contextFactory.CreateContext(WriteRoRead.Write);`
   - 校验图形验证码：
     - 从 `_cacheService` 读取验证码（Key 为 `loginDto.CodeKey`）；
     - 比对失败抛出 `ResponseException("验证码有误，请重试")`；
     - 成功后删除缓存中的验证码。
   - 查找用户：
     - `_context.Set<ApplicationUser>().AsNoTracking()`
     - 登录名支持：用户名 / 邮箱 / 手机号 任意匹配。
   - 校验账号状态：
     - `Status == 1`：未验证；
     - `Status == 2`：待审核；
     - `Status == 3`：异常；
     - 以上状态均直接抛出异常，禁止登录。
   - 密码验证与锁定策略：
     - 使用 `SignInManager.PasswordSignInAsync(user.UserName, loginDto.Password, false, false)`；
     - PasswordSignInAsync 内部会：
       - 比对密码 Hash；
       - 根据 Identity 配置处理登录失败次数与锁定（Lockout）；
     - 若 `loginResult.Succeeded == false`，抛出“用户名或密码不正确”。
   - 登录通过后，调用 `CreateTokenAsync(user.Id)` 生成 Token。
3. 控制器将 `Tokens`（AccessToken + RefreshToken）作为响应返回给前端。

当前行为要点：

- 图形验证码在登录入口层做校验，防止暴力破解；
- 密码强度、锁定次数等策略主要依赖 Identity 的选项配置（不在 JwtTokenService 里硬编码）；
- 登录成功后不会立即写登录日志到单独表，但会更新用户信息中的 `LastLoginTime` 和 `LastLoginIp`。

### 3.2 手机验证码登录

接口入口：

- 路由：`POST /auth/login/phone`
- 控制器方法：`AuthorizeController.LoginPhone`  
  [AuthorizeController.LoginPhone](file:///c:/Users/hongj/source/my-projects/neat/server/API/Controllers/System/AuthorizeController.cs#L50-L58)

调用链与逻辑（见 `JwtTokenService.PhoneAsync`）：

1. 建立 DbContext；
2. 从 `_cacheService` 读取验证码字符串，用于二次校验：
   - 实际存储的是 `Md5(phone + code)`；
   - 登录时根据 `modelDto.Phone + modelDto.CodeValue` 重新计算 md5，与缓存比对；
   - 校验通过后删除缓存中的验证码；
3. 根据手机号查找用户：
   - `_context.Set<ApplicationUser>().AsNoTracking().FirstOrDefaultAsync(x => x.PhoneNumber == modelDto.Phone)`；
4. 校验账号状态（同用户名密码登录）；
5. 不经过密码校验，直接调用 `CreateTokenAsync(user.Id)` 颁发 Token。

适用场景：

- 短信验证码一键登录；
- 找回密码前的身份验证（配合 Reset 接口）。

### 3.3 第三方授权登录（OAuth 预留）

服务方法：`JwtTokenService.OAuthAsync(int userId)`  
[JwtTokenService.OAuthAsync](file:///c:/Users/hongj/source/my-projects/neat/server/Services/System/JwtTokenService.cs#L122-L148)

当前状态：

- 暂未对外暴露独立 API，在服务层提供统一入口；
- 预期用法：第三方登录完成后，已在本地定位到 userId，直接调用此方法：
  - 根据 userId 查 `ApplicationUser`；
  - 校验账号状态；
  - 调用 `CreateTokenAsync(user.Id)` 生成 Token。

后续建议（见文末 P1/P2）：

- 可以扩展为 `/auth/oauth` 接口，根据不同 Provider 处理回调，并统一发放 Token。

---

## 4. JWT Token 生成与内容

核心生成逻辑：`JwtTokenService.CreateTokenAsync(int userId)`  
[JwtTokenService.CreateTokenAsync](file:///c:/Users/hongj/source/my-projects/neat/server/Services/System/JwtTokenService.cs#L232-L297)

步骤拆解：

1. 校验 `_context` 已初始化，否则抛异常（防止误用）。
2. 使用 `_context.Set<ApplicationUser>()` 获取用户：
   - Include 导航属性：
     - `Member`
     - `Manager`
   - 目前只在 Token 中写入基础 Claim，导航属性主要为后续扩展预留。
3. 构造 Claims 列表：
   - 标准字段：
     - `nbf`（Not Before）：当前时间；
     - `exp`（Expires）：当前时间 + `Authentication:Expired` 分钟；
   - 用户字段：
     - `ClaimTypes.NameIdentifier`：用户 Id；
     - `ClaimTypes.Name`：用户名；
   - 角色字段：
     - 使用 `_userManager.GetRolesAsync(user)` 获取角色名；
     - 每个角色名作为一个 `ClaimTypes.Role` 记录。
4. 使用配置构造签名信息：
   - `var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:SecretKey"]))`
   - 加密算法：`SecurityAlgorithms.HmacSha256`
   - 颁发者 / 接收者等来自配置。
5. 生成 `JwtSecurityToken`，再序列化为字符串 `accessToken`。
6. 生成随机 `refreshToken`：
   - 使用 `RandomNumberGenerator` 生成随机字节，再转 Base64 字符串。
7. 更新用户的会话信息：
   - `user.RefreshToken = refreshToken`
   - `user.LastLoginIp`：从 `IHttpContextAccessor.HttpContext.Connection.RemoteIpAddress` 获取；
   - `user.LastLoginTime = DateTime.Now`
   - 调用 `_context.Set<ApplicationUser>().Update(user)` 并 `SaveAsync()`。
8. 返回 `new Tokens(accessToken, refreshToken)`。

需要注意：

- AccessToken 是纯 JWT，不在数据库中存储（无状态）；
- RefreshToken 存在用户表中，可用于后续刷新；
- 当前实现没有在 Token 中直接嵌入组织、数据范围等信息，这部分在后续中间件和 DbContext 中通过数据库加载。

---

## 5. Token 刷新机制

接口入口：

- 路由：`POST /auth/retoken`
- 控制器方法：`AuthorizeController.RefreshToken`  
  [AuthorizeController.RefreshToken](file:///c:/Users/hongj/source/my-projects/neat/server/API/Controllers/System/AuthorizeController.cs#L28-L37)

后端逻辑：`JwtTokenService.GetRefreshTokenAsync(string? refreshToken)`  
[JwtTokenService.GetRefreshTokenAsync](file:///c:/Users/hongj/source/my-projects/neat/server/Services/System/JwtTokenService.cs#L210-L229)

刷新流程：

1. 建立 DbContext；
2. 根据 `refreshToken` 在数据库中查找用户：
   - `_context.Set<ApplicationUser>().FirstOrDefaultAsync(x => x.RefreshToken == refreshToken)`；
3. 校验登录时间是否过期：
   - 通过 `LastLoginTime` 与当前时间比较（逻辑上期望“30 天内可刷新”）；
   - 超过阈值抛出 `ResponseException("认证过期，请重新登录", ErrorCode.TokenExpired, 403)`；
4. 如果合法，调用 `CreateTokenAsync(user.Id)` 重新生成一对新的 `AccessToken + RefreshToken` 并返回。

当前行为特征：

- RefreshToken 是**单值模型**（用户只有一个 refreshToken），每次刷新都会生成新的 RefreshToken 并覆盖旧值；
- AccessToken 的有效期由 JWT 的 `exp` 控制，过期后必须通过 RefreshToken 或重新登录获取新 Token；
- 未实现：
  - 多设备 RefreshToken（按设备区分）；
  - RefreshToken 显式过期时间字段（目前依赖 `LastLoginTime` 和自定义逻辑）。

---

## 6. 登出与 Token 失效

### 6.1 登出（Logout）

接口入口：

- 路由：`POST /auth/logout`
- 控制器方法：`AuthorizeController.Logout`  
  [AuthorizeController.Logout](file:///c:/Users/hongj/source/my-projects/neat/server/API/Controllers/System/AuthorizeController.cs#L72-L80)

实现：

- 调用 `SignInManager.SignOutAsync()`；
- 返回 `NoContent()`。

在现有设计下：

- 如果前端使用的是**纯前后端分离 + JWT**：
  - 登出行为主要是前端删除本地存储的 AccessToken / RefreshToken；
  - `SignOutAsync` 更多是为 Cookie 身份方案兼容保留（如将来引入 Cookie 认证）。

### 6.2 Token 失效策略（当前状态）

结合前面逻辑，现在的 Token 失效主要依赖：

- AccessToken：
  - 通过 JWT 的 `exp` 控制；
  - 后端中间件在验证 JWT 时会自动拒绝过期 Token（标准行为）。
- RefreshToken：
  - 只在数据库中保存当前有效的 RefreshToken；
  - 刷新时通过 `LastLoginTime` 与当前时间间接限制刷新窗口；
  - 并没有显式的“刷新 Token 过期时间字段”。

尚未实现（可作为后续优化）：

- 主动注销时清空 RefreshToken（当前 Logout 不会清除 RefreshToken 字段）；
- 密码重置后，旧 Token/RefreshToken 自动失效；
- 支持“单点登录”或“踢出其他设备”的 Token 撤销机制；
- Token 黑名单（在 AccessToken 仍未到期情况下，主动拉黑）。

---

## 7. 密码重置与密码策略

### 7.1 重置密码流程

接口入口：

- 路由：`POST /auth/reset`
- 控制器方法：`AuthorizeController.ResetPassword`  
  [AuthorizeController.ResetPassword](file:///c:/Users/hongj/source/my-projects/neat/server/API/Controllers/System/AuthorizeController.cs#L61-L70)

实现逻辑：`JwtTokenService.ResetAsync(PasswordResetDto)`  
[JwtTokenService.ResetAsync](file:///c:/Users/hongj/source/my-projects/neat/server/Services/System/JwtTokenService.cs#L150-L208)

流程：

1. 建立 DbContext；
2. 校验验证码：
   - 根据 `modelDto.CodeKey` 从 `_cacheService` 取出值；
   - 若为空，提示“验证码已过期，请重新获取”；
   - 根据 `Method`（1-手机，2-邮箱）：
     - 组装 `phone + codeValue` 或 `email + codeValue`；
     - 使用 `IMd5HashingService.Hash32` 计算签名，与缓存值比较；
   - 若验证码不匹配，抛出“验证码有误，请重新获取”；
   - 验证通过后删除验证码；
3. 校验新密码非空；
4. 查找用户：
   - 通过手机 / 邮箱查找 `ApplicationUser`；
5. 使用 Identity 官方流重置密码：
   - `GeneratePasswordResetTokenAsync(user)` 生成一次性 Token；
   - `ResetPasswordAsync(user, token, modelDto.NewPassword)` 进行密码重置；
   - 若失败，直接把 Identity 返回的errors描述抛给前端。

特点：

- 重置密码完全走 Identity 提供的标准流程（生成内部 Token，不手写 Hash）；
- 验证码和手机 / 邮箱绑定，防止被errors使用；
- 当前重置密码不会主动使现有 AccessToken / RefreshToken 失效（可在后续优化中补充）。

### 7.2 密码策略现状

从 `JwtTokenService` 层面看：

- 创建用户时，仅检查“密码不能为空”，复杂度等规则统一由 Identity 的配置控制；
- 重置密码时，只要求新密码非空，其他约束同样依赖 Identity 的 `PasswordOptions`（长度、是否包含数字、大写、小写、特殊字符等）。

建议在配置与文档层统一说明：

- 最低密码长度；
- 是否要求至少包含数字 / 大小写 / 特殊字符；
- 是否强制定期修改密码；
- 超管 / 管理员是否要求更严格策略。

---

## 8. 已实现的身份认证功能小结

结合上文，当前“身份认证”维度已具备：

- 登录：
  - 用户名 + 密码登录（含图形验证码）；
  - 手机验证码登录；
  - 预留第三方 OAuth 登录入口（服务层）。
- Token 管理：
  - 使用 JWT AccessToken（携带基本用户 Id、用户名、角色列表）；
  - RefreshToken 持久化到用户表，每次刷新都会换新的 RefreshToken；
  - AccessToken 通过标准 JWT `exp` 字段控制有效期。
- 刷新与会话：
  - 刷新接口 `/auth/retoken`；
  - 基于 `LastLoginTime` 实现简单的“刷新窗口”控制；
  - 登录成功时更新 `LastLoginIp`、`LastLoginTime`。
- 密码相关：
  - 手机 / 邮箱验证码找回密码；
  - 使用 Identity Token 重置密码；
  - 具体密码复杂度依赖 Identity 配置。
- 登出：
  - 通过 `SignInManager.SignOutAsync()` 支持 Cookie 模式；
  - JWT 模式下主要依赖前端删除 Token。
