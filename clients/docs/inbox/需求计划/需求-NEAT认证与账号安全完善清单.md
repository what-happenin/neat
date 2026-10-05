# 需求-NEAT 认证与账号安全完善清单

> 目的：对照 seed 认证安全基线（T0/T1）与 train-center(Java) 参考实现，盘点 NEAT 认证与账号安全还需完善的点，区分「既有功能优化」与「新增需求」，供开发/AI 对照立项。
>
> 参考基线：
> - seed：`需求-Auth认证模块核心功能基线_v1.0`、`需求-账号生命周期与个人中心基建规划_v1.1`、`架构-Auth核心认证与安全机制方案_v1.0`
> - 参考实现：`train-center-java/starter-auth`（登录、防爆破、动态权限、强制改密、登录审计、互斥踢人等）

---

## 1. NEAT 现状速览（认证与账号安全）

| 能力 | 现状 | 说明 |
| :--- | :--- | :--- |
| 账号密码登录 | ✅ 已有 | `AuthService.LoginAsync`，支持用户名/邮箱/手机号 |
| 手机短信登录 | ✅ 已有 | `PhoneAsync` |
| 三方登录 | ✅ 已有 | QQ / 微信（OAuthController） |
| 验证码登录 | ✅ 已有 | 图形/短信验证码（VerifyCodeController） |
| 强制改密 | ✅ 已有 | `ForceChangePassword` 字段 + 令牌标记 + 前端跳改密页 |
| 账号锁定（防爆破） | ⚠️ 部分 | 依赖 ASP.NET Identity 内置 `CheckPasswordSignInAsync(lockoutOnFailure:true)`，天数/次数走默认策略，非"5 次/15 分钟"可配置项 |
| 登出/Token 失效 | ⚠️ 部分 | `Logout` 仅吊销 refresh token，**access token(JWT)仍有效到过期**，无黑名单/踢出时间戳 |
| 踢人下线（禁用/改角色即时失效） | ⚠️ 缺失 | JWT 无状态，无全局踢出机制 |
| 动态权限 | ⚠️ 部分 | 权限随角色 claims **写入 JWT**，权限变更不即时，旧 token 用到过期 |
| 密码管理（改密/重置） | ✅ 已有 | 改密（旧密码校验）、验证码重置、邮箱找回（IdentityUserController 公开区） |
| 密码复杂度校验 | ❌ 缺失 | 无 CODE_LEVEL 密码复杂度策略 |
| 登录审计 | ⚠️ 部分 | 记录 LastLoginIp/Time，但无独立登录日志事件/个人最近登录展示 |
| 账号注册 | ⚠️ 部分 | 后台创建 + 公开 `register`（仅教师角色） |
| 账号注销 | ❌ 缺失 | 无逻辑删除 + 手机号脱敏方案 |
| 会话管理（在线设备/踢出） | ⚠️ 缺失 | 无在线会话查询与抓手 |
| 个人中心（改资料/头像） | ⚠️ 部分 | 有当前账户 info/password，无头像/资料编辑（IDOR 约束） |
| 三方账号绑定/解绑 | ❌ 缺失 | 有 OAuthProvider 配置管理，无个人中心绑解绑 openid |
| MFA / 异地登录预警 / 防重放 | ❌ 缺失 | 均未实现 |

---

## 2. 既有功能优化（Improve）

> 在 NEAT 已具备的能力上增强、补齐短木板。改动应小、低风险。

### I-1 登录防爆破可配置化【P0】

- 现状：依赖 ASP.NET Identity 内置锁定（`MaxFailedAccessAttempts`，默认天级），缺少"连续 N 次错误锁定 M 分钟"的即时体验与可配置策略。
- 目标：接入 Redis 计数器（`cacheService`），密码连续错误达阈值（默认 5 次）锁定（默认 15 分钟），过期自动解锁；阈值/时长读取配置。
- 参考：train-center `AuthController.login` 的 `lock/count: {username}` 实现。
- 落点：`AuthService.LoginAsync` / `PhoneAsync`。

### I-2 登出与强制下线：让 access token 真正失效【P0】

- 现状：`AuthorizeController.Logout` 仅吊销 refresh token，已签发的 JWT 在剩余有效期仍可访问接口（seed 明确点名的安全漏洞）。
- 目标：采用 seed「方案 B 全局踢出时间戳」：缓存维护 `auth:user:kickout:{userId}`（或库表 `LastLogoutTime`），写入时机 = 主动登出、改密、超管重置密码、禁用/删除用户、调整角色/权限。鉴权中间件比对 token 的 `iat` 与踢出时间戳，旧凭证判 401。
- 参考：seed 架构文档 §2.2 方案 B；train-center 借助 Sa-Token logout/kickout。
- 落点：`JwtTokenService`（签发时写入 `iat`）+ 新增鉴权拦截（JWT 解析处）+ `AuthorizeController.Logout`、`CurrentUserService.UpdatePasswordAsync`、`IdentityUserService`（禁用/删/重置）。

### I-3 动态权限：JWT 瘦身 + 权限缓存 + 变更联动清缓存【P0】

- 现状：权限随角色 claims 全量塞入 JWT（令牌偏大），权限变更旧 token 不即时、`@PermissionAuthorize` 读到旧权限。
- 目标：JWT 仅存 `userId`（+角色），权限列表存缓存 `auth:perms:{userId}`；`PermissionAuthorize` 鉴权时读缓存；后台改角色/权限后清对应用户缓存，下次请求重新加载。
- 参考：train-center `StpInterfaceImpl` + `auth:perms:{userId}` 缓存；seed 架构 §3。
- 落点：`JwtTokenService.BuildClaimsAsync`、现有 `PermissionAuthorize` 过滤器、`RoleService`/`IdentityUserService`（权限变更）、缓存层。

### I-4 密码复杂度策略【P1】

- 现状：仅长度限制（前端 rules），后端无复杂度策略。
- 目标：新增 `PasswordComplexityValidator`（NONE/LOW/MEDIUM/HIGH 四档），读配置，在改密/注册/重置时校验。
- 参考：train-center `PasswordComplexityValidator`。
- 落点：`CurrentUserService.UpdatePasswordAsync`、`AuthService.ResetAsync`、注册。

### I-5 登录审计与改密安全联动【P1】

- 现状：登录仅记录当前登录信息，改密后刷新安全戳但无统一审计事件。
- 目标：发布登录成功/失败事件入库（登录日志表），个人中心展示最近 N 次；改密/重置/踢人统一联动踢出时间戳。
- 参考：train-center `LoginLogEvent`。
- 落点：新增登录日志实体/服务 + 事件发布（`AuthService`）。

---

## 3. 新增需求（New Feature）

> NEAT 当前没有、需从零建设。优先级参考 seed 的 MoSCoW。

### N-1 账号注销（P1）—— 合规必配

- 需求：C 端用户自主申请注销账号。
- 约束：逻辑删除（`IsDeleted=1`）而非物理删除；手机号等唯一字段做加盐混淆（如 `138****1234_del_随机`）防唯一索引冲突；注销后作废该用户所有 token（联动 I-2 踢出）。
- 落点：`IdentityUserService` 新增 `SelfCancelAccountAsync` + 校验（是否需要密码/二次确认）。

### N-2 个人中心资料与密码管理（P1）

- 需求：查询/修改个人资料（姓名、头像），安全红线为参数严禁传 `userId`（防 IDOR），通过当前用户上下文隐式获取；头像对接现有 FileAsset/OSS。
- 落点：新建个人中心 API（或扩展现有 /*/account/info），复用 `CurrentUserService` / `ICurrentUserService`；参照 seed §3.1 与选题「防 IDOR」。

### N-3 会话管理（在线设备/踢出）【P1】

- 需求：查看当前用户在线会话列表、主动踢出指定设备；超管可在用户管理里踢出指定用户。
- 落点：基于 I-2 踢出机制的会话维度能力，新增会话查询接口。

### N-4 三方登录账号绑定 / 解绑（P2）

- 需求：个人中心绑定/解绑微信/QQ（`open_id` 字段）；解绑前校验已设置登录密码（防死锁）。
- 落点：扩展现有 OAuth 能力，新增绑定/解绑接口。

### N-5 MFA 二次校验（P2）

- 需求：敏感操作二次校验统一注解 `[RequireMfa]`（AOP/过滤器拦截）。seed 明确为 P2，可按需立项。
- 落点：新增 MFA 校验注解/过滤器 + 二次校验接口。

### N-6 异地登录预警（P2/P3）

- 需求：登录成功事件中异步计算 IP 归属地，跨省变动触发站内信/邮件。
- 落点：联动审计事件 + 通知模块。

### N-7 SSO 预留与 OAuth2 Server（P3 不做）

- 明确不做：完整 OAuth2 Server（Authorization Code 自签发）与复杂 KYC 认证，避免过度设计（seed Won't Have 项）。

---

## 4. 优先级与排期建议（MoSCoW）

| 级别 | 项 | 建议 |
| :--- | :--- | :--- |
| P0（Must） | I-2 踢出时间戳、I-3 动态权限缓存 | 安全基线，本轮优先 |
| P1（Should） | I-1 防爆破、I-4 密码复杂度、I-5 登录审计、N-1 注销、N-2 个人中心、N-3 会话 | 下一批 |
| P2（Could） | N-4 三方绑解绑、N-5 MFA、N-6 异地预警 | 按需 |
| P3（Won't） | N-7 OAuth2 Server / KYC | 不做 |

---

## 5. 执行建议

1. 先落地 P0（踢出时间戳 + 动态权限缓存）两个安全硬缺口，二者都依赖"鉴权读缓存/时间戳"，可一并改造 JWT 签发与鉴权链路。
2. 再按 P1 补齐账号生命周期合规项（注销、个人中心、防爆破、密码策略、登录审计）。
3. 建立"架构测试围栏"或中间件约束，固化"个人中心接口不得传 userId""新接口必须接缓存权限"等规范，降低执行摩擦（与 NEAT 主张一致）。

> 备注：登录/令牌/三方授权接口归属 `auth` 分组、前端认证接口迁移 `api/auth/v1` 已在《02-身份认证模块重构》建档，本清单聚焦能力层。
