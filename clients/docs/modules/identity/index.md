---
title: 身份认证与访问控制
order: 10
lastUpdated: true
category: modules/identity
---

# 身份认证与访问控制

> **模块职责**: 负责全系统的用户身份识别、JWT 令牌签发及多维度的访问权限控制（RBAC）。

## 📖 核心文档

- **[架构设计](./architecture/)**: JWT 认证原理、双令牌刷新机制及安全边界。
- **[身份认证](./authentication/)**: 登录流程、令牌刷新机制。
- **[用户管理](./user-management/)**: 账号模型、角色定义及成员 UI 重构设计。

> **说明**：前端登录 / 登出与 Token 对接已归档到「[前端开发](../../guide/frontend/)」目录。

---

## 数据权限设计口径

> **定稿（2026-10-20）**：当前行级数据权限**只读用户级 `ApplicationUser.DataScope`**，角色级 `ApplicationRole.DataScope` 字段为**预留**，不参与过滤。

| 维度 | 结论 |
| :-- | :-- |
| 过滤依据 | `ApplicationUser.DataScope`（用户级） |
| 中间件 | `DataScopeMiddleware` 每次请求从 DB 读用户 `DataScope` + `OrgId`，注入 `AppDbContext.ScopeMode` / `AllowedOrgIds` |
| 角色级 `DataScope` | **预留，当前无消费方**；字段保留供未来「角色级统一」或「用户级覆盖角色级」聚合逻辑使用 |
| 支持的模式 | `All`（全局）/ `Self`（仅本人）/ `OrgOnly`（本机构）/ `OrgAndChild`（机构及下级）/ `Custom`（自定义组织） |
| 全局查询过滤器 | `AppDbContext` 对 `IDataScoped` 实体自动应用 `IsDeleted = false` + 数据范围过滤 |
| 超管放行 | `IsSuperAdmin = true` 时跳过所有数据范围过滤 |

> **扩展点**：未来若要启用角色级 DataScope，需在 `DataScopeMiddleware` 里聚合用户所有角色的 DataScope（取最高权限模式），或在 `ApplicationUser.DataScope` 赋值时由角色级聚合而来。当前不做。

---
*最后更新：2026-10-20*
