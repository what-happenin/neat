# RBAC 角色权限模块优化方案

## 1. 现状分析

### 1.1 现有功能
当前 RBAC 模块实现了标准的基于角色的访问控制，包含以下核心功能：
- **角色管理**：增删改查 (CRUD)、批量删除、系统默认角色保护。
- **权限配置**：
  - **菜单/功能权限**：基于 `IdentityRoleClaim` 存储，前端通过树形组件配置。
  - **数据权限**：基于 `DataScope` 字段 (Self, Dept, DeptAndChild, Custom, All)。
- **安全机制**：
  - `IsSystem` 字段防止核心角色（如超级管理员）被误删。
  - 删除角色前校验是否仍有用户关联。

### 1.2 代码结构
- **Frontend**: Vue 3 + Element Plus, 使用 `ManagerApi` 封装大部分请求，但在 `list.vue` 中仍存在直接调用 API URL 的情况。
- **Backend**: ASP.NET Core Identity (`RoleManager`), `ManagerRoleService` 处理业务逻辑，`ManagerRoleController` 暴露 API。

## 2. 待优化项

### 2.1 前端代码优化 (Frontend)

#### A. API 调用统一封装
- **问题**：`admin/src/pages/manager/role/list.vue` 中的 `deleteItem` 和 `deleteCheckAll` 方法使用了硬编码的 URL (`/api/system/manager-roles...`)，未复用 `src/api/manager.js` 中的 `deleteRoles` 方法。
- **方案**：
  - 修改 `list.vue`，引入 `ManagerApi.deleteRoles`。
  - 移除 `useConfirmDelete` 中的 `url` 参数，改为传入 API 方法引用。

#### B. 硬编码消除与枚举统一 （枚举有统一的处理方法。可以使用）
- **问题**：`admin/src/pages/manager/role/authorize.vue` 和 `list.vue` 中存在硬编码的 `DataScope` 选项（1-5 的值）。
- **方案**：
  - 建立统一的字典/枚举文件 (e.g., `src/constants/enums.js`) 维护 `DataScope` 定义。
  - 确保前端定义与后端 `Common.Enums.DataScopeMode` 保持一致。

#### C. 权限树组件逻辑优化
- **问题**：`authorize.vue` 中包含了大量的树形结构归一化、联动选择逻辑 (`TreeUtils`)，代码较重。
- **方案**：
  - 维持现有 `TreeUtils` 抽离是对的，建议进一步检查是否有性能瓶颈（当菜单数量巨大时）。
  - 优化 `handleResourceCheck` 的父子联动逻辑，确保直观易懂。

### 2.2 后端代码优化 (Backend)

#### A. 授权保存性能优化 (Critical)
- **问题**：`ManagerRoleService.SaveAuthorizeAsync` 方法中：
  1. 移除旧 Claims 使用了 `RemoveClaimAsync` 循环，导致 N 次数据库删除操作。
  2. 添加新 Claims 使用了 `AddClaimAsync` 循环，导致 M 次数据库插入操作。
  - **影响**：当权限点较多时（如几百个），保存操作会非常慢且占用数据库连接。
- **方案**：
  - 使用 EF Core 的 `RemoveRange` 和 `AddRange` 直接操作 `ApplicationRoleClaim` 表，或者使用 `DbContext.Database.ExecuteSqlRaw` 进行批量删除。
  - **注意**：绕过 `RoleManager` 直接操作 Claims 表需要小心缓存失效问题（Identity 通常有缓存），需手动处理或确保 `SecurityStamp` 更新。

#### B. 权限标识协议健壮性（先不要修改。）
- **问题**：权限字符串格式为 `MenuName|Controller.Action`，解析逻辑依赖 `|` 和 `.` 分隔符，且依赖菜单名称 (`MenuName`) 必须唯一且匹配。
- **方案**：
  - 建议直接使用 `MenuId` 或 `PermissionCode` 作为唯一标识，而非依赖易变的 `MenuName`。
  - 如果必须维持现状，增加更严格的格式校验和错误日志。

#### C. 服务层职责分离
- **问题**：`ManagerRoleController.GetNavigation` 调用了 `_managerMenuService`。虽然方便，但让角色控制器依赖了菜单服务。
- **方案**：
  - 保持现状可接受，但如果逻辑变复杂，建议将"获取角色对应菜单"的逻辑下沉到 `ManagerRoleService`，由它去协调 `ManagerMenuService` 或直接查询关联表。



## 3. 实施计划 (Action Items)

### 第一阶段：代码清理与重构
1. [前端] 重构 `list.vue`，完全使用 `ManagerApi`。
2. [前端] 提取 `DataScope` 枚举常量。
3. [后端] 优化 `SaveAuthorizeAsync` 的批量数据库操作。



### 第三阶段：文档与测试
1. 更新 API 文档。
2. 编写角色授权的单元测试，特别是复杂的父子菜单联动逻辑。
