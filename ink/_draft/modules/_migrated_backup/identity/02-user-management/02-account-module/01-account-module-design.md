---
title: 账号模块设计 (Account Module Design)
---

# 账号模块设计 (Account Module Design)

> **版本**: V1.0 (精简版)
> **核心目标**: 实现“教师账号自助注册”与“邮箱找回密码”。

## 1. 范围与目标
- **本期支持**:
  - 教师账号自助注册（仅 UserName + Password）。
  - 通过邮箱找回密码（邮件链接 + Token）。
- **暂不支持**:
  - 短信/验证码注册与找回。
  - 子管理员管理。

## 2. 角色策略
- **教师角色**:
  - 默认绑定 `Name="Teacher"` (RoleType=1)。
  - 赋权策略：优先按 `Name="Teacher"` 查找，`Title="教师"` 兜底。

## 3. 架构设计

### 3.1 核心组件
- **UserRegistrationCore (通用注册内核)**:
  - 位置: `Server/Services/Common/UserRegistrationCore.cs`
  - 职责: 封装账号唯一性校验、ApplicationUser 创建、角色赋予、扩展表(Managers/Members)初始化的通用逻辑。
  - 生命周期: Scoped。
- **ManagerService**:
  - 职责: 处理教师注册业务，调用 `UserRegistrationCore`。

### 3.2 数据模型
- **ApplicationUser** (Identity核心表):
  - 承载认证、密码、锁定状态。
- **Managers** (管理员扩展表):
  - 承载教师/管理员的业务信息 (RealName, Avatar)。
  - 本期新增建议字段: `RegIp`, `RegTime`。
- **ApplicationRole**:
  - 使用种子数据: `Name=Teacher`, `RoleType=1`。

## 4. 功能requirements

### 4.1 教师注册
- **输入**: UserName, Password
- **流程**:
  1. 校验用户名唯一性。
  2. 创建 `ApplicationUser`。
  3. 赋予 `Teacher` 角色。
  4. 创建 `Managers` 记录。
- **输出**: ManagersDto

### 4.2 邮箱找回密码
- **流程**:
  1. **发起**: 输入 Email -> 校验存在 -> 生成 Identity Token -> 发送邮件。
  2. **重置**: 输入 Email + NewPassword + Token -> 验证 Token -> 重置密码。
- **安全**: 接口统一返回成功消息，防止邮箱枚举。

## 5. 接口定义 (API)

| 方法 | 路由 | 描述 |
| :--- | :--- | :--- |
| POST | `/account/manager/register` | 教师注册 (User+Pwd) |
| POST | `/account/manager/forgot-password` | 发送重置邮件 |
| PUT | `/account/manager/reset-password` | 执行密码重置 |

## 6. 设计决策记录 (Design Rationale)
**为什么用户分三张表 (ApplicationUser / Members / Managers)?**
- **解耦**: 认证 (Identity) 与 业务 (Business) 分离。
- **灵活性**: 同一个 `ApplicationUser` 可以同时拥有 `Members` (作为会员消费) 和 `Managers` (作为管理员管理) 的身份，而无需字段冲突。
