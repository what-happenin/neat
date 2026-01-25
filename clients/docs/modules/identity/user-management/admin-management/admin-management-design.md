---
title: 管理员管理功能设计 (Admin Management Design)
---

# 管理员管理功能设计 (Admin Management Design)

> **版本**: MVP V1.0
> **模块**: Identity / User Management

## 1. 产品定义
本模块用于管理后台系统的管理员账号，包括账号的创建、编辑、角色分配及状态控制。目标是为小型团队提供一个简洁、高效、不过度设计的权限管理入口。

## 2. 核心业务流程
- **新建管理员**: 创建登录账号 -> 分配角色 -> 完善基础信息。
- **日常维护**: 修改密码、调整角色、锁定/解锁账号。
- **审计**: 查看最后登录时间/IP (通过列表直观展示)。

## 3. 功能详细设计

### 3.1 数据模型 (Data Model)
基于 `Identity` + `业务表` 的双层设计，保持现有代码结构不变。

| 逻辑实体 | 对应表 | 关键字段 | 说明 |
| :--- | :--- | :--- | :--- |
| **账号核心** | `AspNetUsers` | `UserName`, `Email`, `PhoneNumber`, `Status`, `LastIp`, `LastTime` | 身份认证与状态 |
| **业务扩展** | `Managers` | `RealName`, `Avatar`, `IsAudit`, `AddTime` | 管理员业务属性 |
| **角色权限** | `AspNetRoles` | `RoleType`, `Title` | `RoleType > 0` 为管理员角色 |

### 3.2 列表页 (List Page)
- **路径**: `/manager/list`
- **字段展示**:
  - **用户**: 头像 + 用户名 (组合展示)
  - **姓名**: 真实姓名
  - **角色**: 所属角色名称 (Tag展示)
  - **联系方式**: 手机号 / 邮箱
  - **状态**: 正常/锁定/待审核 (Tag颜色区分)
  - **审计**: 最后登录 IP / 时间
  - **操作**: 编辑、删除
- **筛选条件**:
  - 关键字 (搜索用户名/姓名/手机)
  - 角色 (下拉选择)
  - 状态 (全部/正常/锁定...)

### 3.3 编辑/新增页 (Edit Page)
- **路径**: `/manager/edit` (新增) / `/manager/edit/:id` (编辑)
- **交互**: **独立页面** (不使用弹窗)，一行两列布局。
- **表单分组**:
  1.  **基本信息**:
      - 头像 (图片上传)
      - 角色 (必选, 下拉)
      - 状态 (单选/Switch: 正常/锁定/...)
  2.  **账号信息**:
      - 用户名 (新增必填，编辑只读)
      - 登录密码 (新增必填，编辑留空不修改)
      - 电子邮箱 (选填)
      - 手机号码 (选填)
  3.  **扩展信息**:
      - 真实姓名 (选填)
      - 启用发布审核 (Switch)

### 3.4 导入导出 (Import/Export)
- **导出**:
  - 导出结果需与当前列表的 **筛选条件一致**。
  - 格式：Excel。
- **导入**:
  - 支持 **新增** 或 **更新** 管理员（基于用户名匹配）。
  - 提供模板下载。

## 4. 接口设计 (API Specification)
复用现有 `ManagerController` 和 `ManagerService`。

| 方法 | 路由 | 描述 |
| :--- | :--- | :--- |
| GET | `/api/admin/manager` | 分页列表查询 (支持 Keyword, RoleId, Status 筛选) |
| GET | `/api/admin/manager/{id}` | 获取详情 |
| POST | `/api/admin/manager` | 新增管理员 |
| PUT | `/api/admin/manager/{id}` | 修改管理员 |
| DELETE | `/api/admin/manager/{id}` | 删除管理员 |
| GET | `/api/admin/manager/role/view/0` | 获取管理员角色列表 |
| GET | `/api/admin/manager/export` | 导出管理员列表 |
| POST | `/api/admin/manager/import` | 导入管理员数据 |
| GET | `/api/admin/manager/import/template` | 下载导入模板 |
