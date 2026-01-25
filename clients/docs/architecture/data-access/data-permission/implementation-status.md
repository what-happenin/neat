---
title: 数据权限实施状态与剩余工作
order: 2
lastUpdated: true
---

# 数据权限实施状态与剩余工作

## 1. 已完成核心模块 (Completed)

### 1.1 核心架构
- **接口定义**: `IDataScoped` (包含 `CreateId`, `OrgId`)。
- **全局过滤**: `AppDbContext` 已实现 `HasQueryFilter`，支持：
  - `BypassQueryFilters` (跳过过滤)
  - `IsSuperAdmin` (超管豁免)
  - `DataScopeMode.Self` (仅本人)
  - `DataScopeMode.OrgOnly/OrgAndChild` (组织隔离)
- **自动拦截**: `AuditInterceptor` 已实现，自动填充 `CreateId` 和 `OrgId`。
- **中间件**: `DataScopeMiddleware` 已实现，负责解析 Token 并初始化 `DataScopeContext`。

### 1.2 扩展集成
- **Hangfire 支持**: `BackgroundDataScopeFilter` 已实现。
  - 支持后台任务自动继承触发者的权限上下文。
  - 支持 `[BackgroundDataScope(Bypass=true)]` 豁免。

### 1.3 实体适配
- **AuditableEntity**: 默认实现 `IDataScoped`。
- **业务表**: 核心业务表（如 `Job`, `SysFile` 等）已接入。

## 2. 待建设功能 (Pending / To Do)

### 2.1 前端管理界面 (Frontend)
- [ ] **组织管理页**: `SysOrg` 的增删改查 UI (Tree Table)。
- [ ] **用户归属配置**: 用户编辑弹窗中增加 `OrgId` (下拉树) 和 `DataScope` (下拉框) 配置。

### 2.2 逻辑增强 (Enhancement)
- [ ] **公共数据策略**: 完善 `OrgId == null` 的公共数据可见性处理（目前建议通过继承调整或显式 IgnoreFilter）。
- [ ] **逻辑复用**: 将 `BackgroundDataScopeFilter` 中的 `AllowedOrgIds` 计算逻辑提取为共享服务 (`DataPermissionHelper`)，避免与中间件逻辑重复。

## 3. 暂缓开发 (Deferred)

- **多组织关联 (SysUserOrg)**:
  - 目前仅支持单一 `OrgId`。
  - 跨部门/自定义权限 (`DataScopeMode.Custom`) 暂通过硬编码或简单逻辑处理，完整的多对多配置表暂缓。

- **角色-组织绑定 (SysRoleOrg)**:
  - 角色目前为全局生效，不绑定特定组织。

