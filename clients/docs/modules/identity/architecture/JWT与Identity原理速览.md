---
title: JWT 与 ASP.NET Core Identity 原理速览
lastUpdated: true
---

# JWT 与 ASP.NET Core Identity 原理速览

> 这篇文档不讲具体业务，只回答三个问题：
> 1）JWT 认证大致是怎么工作的？
> 2）ASP.NET Core Identity 在 Neat 里扮演什么角色？
> 3）在代码里应该优先用哪些 Identity API？

---

## 1. JWT 认证的核心思路

用一句话描述：

> 用户登录一次 → 服务器发给他一张“签名的票”（JWT） → 之后每次请求都带着这张票 → 服务器只验证票是否有效，而不再查库比密码。

### 1.1 JWT 长什么样

典型结构：`{header}.{payload}.{signature}`，三个部分都用 Base64Url 编码。

- Header（头部）：说明这是个 JWT，用什么算法签名，例如：
    - `{ "alg": "HS256", "typ": "JWT" }`
- Payload（负载）：实际携带的数据（Claims），例如：
    - 用户 Id、用户名、角色、签发时间、过期时间等；
- Signature（签名）：服务端用 SecretKey 对前两部分做 HMAC-SHA256，防篡改。

在 Neat 里，生成逻辑在：
`Services/Foundation/Security/JwtTokenService.cs` 的 `CreateTokenAsync`

### 1.2 后端如何验证 JWT

在 ASP.NET Core 中一般是通过认证中间件来做：

1. 前端在请求头加上：`Authorization: Bearer {accessToken}`；
2. 后端 JWT 中间件会：
   - 用配置的 `IdentitySettings:Jwt:SecretKey` 校验签名；
   - 校验 `exp`（过期时间）、`nbf`（生效时间）等；
   - 校验 Issuer、Audience 是否匹配；
3. 校验通过后，中间件会把 JWT 里的 Claims 放到 `HttpContext.User` 上；
4. 后续控制器里的 `[Authorize]`、角色要求等，都是基于这些 Claims 来判断。

这就是“无状态认证”：
**每个请求都自带完整身份信息，后端不需要查会话表就能知道“你是谁，有什么角色”。**

---

## 2. Neat 中 JWT 的具体设计

### 2.1 Token 携带了哪些信息

在 `CreateTokenAsync` 里构造了这些 Claim：

- 标准时间字段（均为 Unix 秒）：
    - `nbf`（Not Before）：当前时间；
    - `exp`（Expires）：当前时间 + `IdentitySettings:Jwt:AccessTokenExpiresMinutes` 分钟（配置）；
    - `iat`（签发时间）/ `jti`（令牌唯一 Id）：用于支撑"全局踢出时间戳"与"会话级踢出"。
- 用户相关：
    - `NameIdentifier`：用户 Id；
    - `Name`：用户名。
- 角色相关：
    - 使用 `_userManager.GetRolesAsync(user)` 获取角色名集合；
    - 每个角色名写一条 `ClaimTypes.Role`。

**没有**直接写组织、数据权限等信息：
这些信息在接口执行时，再通过数据库+中间件计算（例如 DataScopeMiddleware）。

### 2.2 AccessToken vs RefreshToken

在 Neat 里：

- AccessToken：
    - 就是上面说的 JWT；
    - 短期有效（用 `exp` 控制）；
    - 不存数据库。
- RefreshToken：
    - 一串随机字符串（用 `RandomNumberGenerator` 生成）；
    - 存在 `ApplicationUser.RefreshToken` 字段里，过期时间存 `RefreshTokenExpiredTime`（默认天数由 `IdentitySettings:Jwt:RefreshTokenExpiresDays` 控制）；
    - 用于在 AccessToken 过期后换取新 Token。

刷新逻辑在：
`JwtTokenService.GetRefreshTokenAsync`

大致流程：

1. 前端持有 RefreshToken；
2. 调 `POST /api/auth/v1/auth/retoken`，带上 RefreshToken；
3. 后端按 RefreshToken 查出对应用户，检查 `RefreshTokenExpiredTime` 是否已过期（已过期则拒绝刷新）；
4. 再调用 `CreateTokenAsync` 发新 AccessToken + 新 RefreshToken；
5. 用户表中的 RefreshToken 会被覆盖成最新的那一个。

---

## 3. ASP.NET Core Identity 在 Neat 中的角色

Identity 可以理解为一套“用户/密码/角色/锁定/密码重置”的底层框架，Neat 是在它之上做了自己的业务包装。

### 3.1 关键实体

（具体定义在 Model 层与 AppDbContext，这里只说角色）

- `ApplicationUser`：
    - Identity 的用户表；
    - 存储：用户名、邮箱、手机、密码 Hash、锁定信息、状态、OrgId、DataScope 等。
- `ApplicationRole`：
    - Identity 的角色表（内置角色名常量见 `Core/Constants/Identity/RoleNames.cs`：`SuperAdmin`、`SystemAdmin`、`Member`）。
- `ApplicationUserRole`：
    - 用户与角色之间的多对多关系表。

你可以把它们当作“认证基础数据”，上面再叠加你自己的管理员表、菜单表、数据权限表等。

### 3.2 关键服务对象

在 Neat 的服务层中，经常看到这些注入：

- `UserManager<ApplicationUser>`：
    - 管理用户相关操作（创建、修改密码、设置邮箱/手机、锁定、解锁、获取角色等）。
- `SignInManager<ApplicationUser>`：
    - 处理登录逻辑（检查密码是否正确、是否锁定、记录登录失败次数等）。
- `RoleManager<ApplicationRole>`：
    - 负责创建、修改角色，以及查询角色信息。

这些服务都由框架自动注入（通过 DI），不用你自己 new。

---

## 4. 在项目里常用的 Identity API（新人重点）

### 4.1 用户登录：只调用 SignInManager

你在 JWT 登录里已经用了（`AuthenticationWorkflowService.VerifyPasswordAsync`）：
`_signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false)`

建议记住几个要点：

- 不要自己去比对 `PasswordHash`，一律交给 `SignInManager`；
- 这里传 `lockoutOnFailure: false`，即密码校验本身只回答"密码对不对"；失败计数与防爆破锁定由服务层的 `ISecurityPolicyEnforcer` 统一处理，不走 Identity 内置锁定；
- 如果你想知道失败原因，可以看返回的 `SignInResult`：
    - `Succeeded`、`IsLockedOut`、`RequiresTwoFactor` 等。

### 4.2 创建用户：只调用 UserManager

典型用法（在 `IdentityUserService.AddAsync`（`Services/Modules/Identity/IdentityUserService.cs`）中已有类似逻辑）：

- 创建用户：
    - `var result = await _userManager.CreateAsync(user, plainPassword);`
    - 会自动：
        - 生成密码 Hash；
        - 校验密码复杂度；
        - 检查用户名/邮箱是否重复（根据配置）。
- 设置角色：
    - `await _userManager.AddToRoleAsync(user, roleName);`

关键点：

- 不要自己写密码 Hash；
- 不要绕过 UserManager 直接写 User 表，否则 Identity 的很多检查都失效。

### 4.3 修改用户名/邮箱/手机：用专门的 Set 方法

示例（来自 `IdentityUserService.UpdateAsync`，Set 调用在其私有方法 `UpdateIdentityCoreFieldsAsync` 中）：

- `SetUserNameAsync(user, newName)`；
- `SetEmailAsync(user, newEmail)`；
- `SetPhoneNumberAsync(user, newPhone)`；

好处：

- Identity 会自动维护规范化字段（NormalizedUserName / NormalizedEmail）；
- 会做唯一性检查；
- 你不用考虑这些细节。

### 4.4 修改密码 / 重置密码：用 Identity Token

两种场景：

1. 已登录用户修改密码（通常用 `ChangePasswordAsync`）；
2. 忘记密码 + 验证码重置（Neat 用的是第二种）。

在 Neat 的重置流程中：

- 先根据手机/邮箱 + 验证码找到用户；
- 使用：
    - `var token = await _userManager.GeneratePasswordResetTokenAsync(user);`
    - `await _userManager.ResetPasswordAsync(user, token, newPassword);`

Identity 会：

- 校验这个 Token 是否与用户匹配、是否过期；
- 自动更新密码 Hash；
- 根据配置检查密码强度。

### 4.5 获取角色 / 检查权限

你在生成 JWT 时已经用到：

- `var roleNames = await _userManager.GetRolesAsync(user);`

另外还有：

- `IsInRoleAsync(user, roleName)`：判断用户是否属于某个角色；
- 控制器上可以用 `[Authorize(Roles = "SuperAdmin, SystemAdmin")]` 来限制访问。

---

## 5. Identity + JWT：在 Neat 里的组合方式

总结一下 Neat 当前的设计：

- **Identity** 负责：
    - 账号的“真伪”：密码对不对、账号有没有被锁；
    - 账号的“属性”：用户名、邮箱、角色、状态。
- **JWT** 负责：
    - 把这些“已经确认过的身份信息”打包成一张签名的票；
    - 令牌在一段时间内可重复使用，减少数据库压力。
- **自定义的 JwtTokenService** 负责把二者串起来：
    - 登录时 → 调 Identity 先确认账号；
    - 通过后 → 手工构造 JWT（带上用户 Id 和角色）；
    - 同时生成 RefreshToken 并更新用户表；
    - 刷新时 → 通过 RefreshToken + LastLoginTime 再发一张新票。

从使用角度，如果你要在项目里加一个新的登录方式（比如“扫码登录”）：

1. 先想办法拿到一个 `ApplicationUser`（Identity 世界里的用户）；
2. 只要能确定他是谁，就可以直接调用 `CreateTokenAsync(user.Id)`；
3. 剩下的 JWT 和 RefreshToken 逻辑完全复用。

---

## 6. 给你的阅读建议

如果你觉得概念还是有点绕，可以按这个顺序再看一遍代码：

1. 后端接口入口：
   `Web/Areas/Auth/Controllers/AuthorizeController.cs`
2. 认证服务实现：
   `Services/Foundation/Security/JwtTokenService.cs`
3. 模型与 Identity 绑定方式：
   - ApplicationUser / ApplicationRole 的定义；
   - AppDbContext 里对 Identity 的继承。
4. 最后回到这篇文档，对照每个步骤，脑子里画一个流程：
   - 登录请求进来 → Identity 检查账号 → JwtTokenService 发票 → 中间件验证票。
