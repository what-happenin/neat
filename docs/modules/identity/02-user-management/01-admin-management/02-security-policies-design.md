---
title: 管理员安全策略设计 (Security Policies Design)
---

# 管理员安全策略设计 (Security Policies Design)

> **版本**: V1.0
> **适用范围**: 管理员账号体系 (Admin/SuperAdmin)

## 1. 密码复杂度控制 (Password Complexity)

### 1.1 策略目标
防止管理员使用弱密码，降低暴力破解风险。

### 1.2 配置规范
基于 ASP.NET Core Identity 的 `IdentityOptions` 进行全局配置：

| 规则项 | 要求 | 说明 |
| :--- | :--- | :--- |
| **最小长度** | 8 位 | `RequiredLength = 8` |
| **数字** | 必须包含 | `RequireDigit = true` |
| **小写字母** | 必须包含 | `RequireLowercase = true` |
| **大写字母** | 必须包含 | `RequireUppercase = true` |
| **特殊字符** | 必须包含 | `RequireNonAlphanumeric = true` (!@#$%^&*) |
| **唯一字符数** | 至少 1 个 | `RequiredUniqueChars = 1` |

### 1.3 实现方式
在 `Startup.cs` 或 `Program.cs` 中配置服务：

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

### 1.4 交互体验
*   **前端校验**：注册/修改密码表单需实时提示密码强度。
*   **后端校验**：Identity 框架自动拦截不合规密码，errors信息需本地化为中文返回。

---

## 2. 强制修改初始密码 (Force Password Change)

### 2.1 策略目标
防止新创建的账号或重置后的账号长期使用初始密码（通常是默认密码或由管理员设置的临时密码）。

### 2.2 业务流程
1.  **触发场景**：
    *   管理员在后台创建新管理员账号时。
    *   管理员重置了某用户的密码时。
2.  **登录拦截**：
    *   用户使用账号/密码登录成功。
    *   系统检查 `ForceChangePassword` 标记。
    *   若为 `true`，强制重定向至“修改密码”页面，禁止访问其他功能。
3.  **解锁条件**：
    *   用户成功提交符合复杂度要求的新密码。
    *   系统将 `ForceChangePassword` 更新为 `false`。

### 2.3 数据模型
在 `ApplicationUser` 表中扩展字段：

| 字段名 | 类型 | 默认值 | 说明 |
| :--- | :--- | :--- | :--- |
| `ForceChangePassword` | `boolean` | `false` | 标记是否需要强制改密 |

### 2.4 预留扩展
当前仅在数据库层面预留字段，具体拦截逻辑（中间件或 Filter）待后续迭代实现。
