# 身份认证安全增强功能测试用例 (v1.0)

本文档基于 [身份认证安全增强需求规格说明书 (FR-01 ~ FR-06)](../../../05-organized/04-module-reference/identity/01-authentication/06-auth-security-enhancement-requirements.md) 编写，用于验证新开发的身份认证安全功能。

## 1. 测试环境准备
- **后端服务**: 确保 `Neat.Server` 已启动，且数据库迁移已最新（包含 `AddForceChangePassword`, `AddRefreshTokenExpiredTime` 等迁移）。
- **前端管理端**: 确保 `Neat.Admin` 已启动。
- **工具**: Postman / Swagger UI (用于接口测试), 浏览器 (用于端到端测试)。

---

## 2. 测试用例详细列表

### FR-01: 登录锁定策略 (Account Lockout)

| 用例编号 | TC-AUTH-01 |
| :--- | :--- |
| **测试目的** | 验证连续输错密码 5 次后，账户是否被自动锁定 15 分钟。 |
| **前置条件** | 存在一个状态正常的测试账号 (e.g., `test_lockout`)。 |
| **测试步骤** | 1. 打开登录页面或使用 Postman 调用 `/api/auth/login`。<br>2. 输入正确的用户名，输入**错误**的密码。<br>3. 重复步骤 2，连续尝试 5 次。<br>4. 第 6 次输入**正确**的密码进行登录。 |
| **预期结果** | 1. 前 5 次尝试均返回“用户名或密码错误”。<br>2. 第 6 次尝试（即使密码正确）应返回 HTTP 403 Forbidden。<br>3. 错误响应体中包含 Message: "账户已锁定，请于 {时间} 后重试"。<br>4. 数据库中该用户的 `LockoutEnd` 字段应有值，且为当前时间约 +15 分钟。 |

| 用例编号 | TC-AUTH-02 |
| :--- | :--- |
| **测试目的** | 验证管理员手动解锁功能。 |
| **前置条件** | 账号 `test_lockout` 处于锁定状态。 |
| **测试步骤** | 1. 使用超级管理员登录管理后台。<br>2. 进入“管理员列表”页面。<br>3. 找到已锁定的账号，点击“解锁”按钮（黄色锁图标）。<br>4. 再次尝试使用 `test_lockout` 登录（输入正确密码）。 |
| **预期结果** | 1. 解锁操作提示成功。<br>2. 再次登录应成功，返回 Token。 |

---

### FR-02: 令牌生命周期管理 (Token Lifecycle)

| 用例编号 | TC-AUTH-03 |
| :--- | :--- |
| **测试目的** | 验证 RefreshToken 的过期时间是否正确写入数据库。 |
| **前置条件** | 正常登录。 |
| **测试步骤** | 1. 调用登录接口 `/api/auth/login`。<br>2. 登录成功后，查询数据库 `System.User` 表。<br>3. 检查 `RefreshToken` 和 `RefreshTokenExpiredTime` 字段。 |
| **预期结果** | 1. `RefreshToken` 不为空。<br>2. `RefreshTokenExpiredTime` 应为当前时间 +7 天（允许少量误差）。 |

| 用例编号 | TC-AUTH-04 |
| :--- | :--- |
| **测试目的** | 验证使用过期的 RefreshToken 刷新 Token 失败。 |
| **前置条件** | 数据库中手动将某用户的 `RefreshTokenExpiredTime` 修改为过去的时间。 |
| **测试步骤** | 1. 使用 Postman 调用 `/api/auth/retoken`。<br>2. Body 中填入该用户的 `refreshToken`。 |
| **预期结果** | 1. 接口返回 HTTP 401 Unauthorized。<br>2. 错误码应为 `Auth.TokenExpired` 或相关提示。 |

| 用例编号 | TC-AUTH-05 |
| :--- | :--- |
| **测试目的** | 验证 Token 旋转机制（刷新后旧 Token 失效）。 |
| **前置条件** | 用户持有有效的 RefreshToken (RT_Old)。 |
| **测试步骤** | 1. 调用 `/api/auth/retoken`，使用 RT_Old。<br>2. 记录返回的新 RefreshToken (RT_New)。<br>3. **再次**尝试使用 RT_Old 调用 `/api/auth/retoken`。 |
| **预期结果** | 1. 第一次刷新成功，返回 RT_New。<br>2. 第二次刷新失败（因为数据库中的 Token 已更新为 RT_New，RT_Old 已不匹配）。 |

---

### FR-03: 主动安全登出 (Secure Logout)

| 用例编号 | TC-AUTH-06 |
| :--- | :--- |
| **测试目的** | 验证登出后 RefreshToken 被立即销毁。 |
| **前置条件** | 用户已登录。 |
| **测试步骤** | 1. 前端点击“退出登录”按钮，或调用 `/api/auth/logout`。<br>2. 查询数据库该用户的记录。 |
| **预期结果** | 1. 接口返回成功。<br>2. 数据库中该用户的 `RefreshToken` 和 `RefreshTokenExpiredTime` 字段应为 NULL。 |

---

### FR-04: 凭证变更强制下线 (Force Sign-out)

| 用例编号 | TC-AUTH-07 |
| :--- | :--- |
| **测试目的** | 验证修改密码后，所有设备强制下线（RefreshToken 失效）。 |
| **前置条件** | 用户 A 在浏览器 A 登录，持有有效 Token。 |
| **测试步骤** | 1. 用户 A 在浏览器 A 中修改密码。<br>2. 修改成功后，尝试使用**修改密码前**获取的 RefreshToken 调用 `/api/auth/retoken`。 |
| **预期结果** | 1. 刷新 Token 接口应返回失败 (HTTP 401)。<br>2. 数据库中该用户的 RefreshToken 字段应在改密瞬间被置空或更新。 |

---

### FR-05: 强制修改初始/重置密码 (Force Password Change)

| 用例编号 | TC-AUTH-08 |
| :--- | :--- |
| **测试目的** | 验证管理员新建账号后，首次登录强制改密流程。 |
| **前置条件** | 管理员新建一个账号 `new_user`，密码默认为 `Pass1234!`。 |
| **测试步骤** | 1. 使用 `new_user` 登录管理后台。<br>2. 观察登录后的页面跳转。<br>3. 尝试手动修改浏览器 URL 访问其他页面 (e.g., `/manager/list`)。<br>4. 在强制改密页面输入新密码并提交。 |
| **预期结果** | 1. 登录成功，但自动跳转至 `/manager/password` (修改密码页)。<br>2. 手动修改 URL 无效，会被路由守卫拦截并跳回修改密码页。<br>3. 改密成功后，方可访问其他菜单。 |

| 用例编号 | TC-AUTH-09 |
| :--- | :--- |
| **测试目的** | 验证数据库标记位的变化。 |
| **前置条件** | 同上。 |
| **测试步骤** | 1. 新建账号后，查询数据库 `ForceChangePassword` 字段。<br>2. 用户完成改密后，再次查询该字段。 |
| **预期结果** | 1. 初始状态：`ForceChangePassword` = 1 (True)。<br>2. 改密后：`ForceChangePassword` = 0 (False)。 |

---

### FR-06: 密码复杂度控制 (Password Complexity)

| 用例编号 | TC-AUTH-10 |
| :--- | :--- |
| **测试目的** | 验证密码复杂度校验（8位+大小写+数字+特殊字符）。 |
| **前置条件** | 在注册、新建用户或修改密码页面。 |
| **测试步骤** | 尝试设置以下密码：<br>1. `123456` (太短，无字母)<br>2. `password` (无数字/大写/符号)<br>3. `Pass1234` (无符号)<br>4. `Pass1234!` (符合要求) |
| **预期结果** | 1. 失败，提示长度或字符要求。<br>2. 失败。<br>3. 失败。<br>4. **成功**。 |

## token 过期死循环了。
