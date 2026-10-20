# 更新日志 (Changelog)

本文件记录 Neat 的显著变更，格式遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，版本号遵循[语义化版本](https://semver.org/lang/zh-CN/)。

> **完整历史**：早期版本（v0.0.x ~ v0.1.11）的详细记录见文档站《[更新日志](clients/docs/changes/版本变更日志.md)》。本文件聚焦对外开源后的版本。

---

## [Unreleased]

### Added

- 仓库规范化：`SECURITY.md`、`CONTRIBUTING.md`、`.github/ISSUE_TEMPLATE/`（缺陷 / 建议 / 疑问）、`.github/PULL_REQUEST_TEMPLATE.md`。
- 后端集成测试套件（`server/tests/IntegrationTests`），含登录冒烟与事务隔离验证。
- 角色权限声明种子 `RoleClaimSeeder`（Order=11），为 admin 角色幂等种入 59 条权限码 Claims。
- 健康检查端点 `/health`（就绪探针，含数据库连通性）与 `/health/live`（存活探针）。

### Changed

- 开源门面：项目以 **MIT 协议**完整开源，纯 MIT 开源免费；README 重写为「价值主张 + 3 步骨架 + 文档站链接」，不内嵌截图。
- 快速开始文档改用 GitHub 仓库地址（`https://github.com/AllenHongjun/neat.git`），补充 `main` + `dev` 双分支说明。
- Git 工作流规范：开发主线 `develop` 更名为 `dev`；临时分支改用**版本号**命名（`feat/v0.1.12-xxx`、`fix/v0.1.12-xxx`），不再使用日期或工单号。

### Security

- 授权覆盖收口：Job / FileAsset / Upload 三个 Controller 的写接口补齐 `[PermissionAuthorize]` 权限码校验。
- 播种补齐 admin 角色权限码 Claims，修复「新角色登录后菜单权限缺失」。

### Fixed

- pnpm 12 供应链校验误报：`deploy/nginx/Dockerfile` 增加 `pnpm config set --global trustLockfile true`，修 `ERR_PNPM_TRUST_DOWNGRADE` 导致的前端构建失败。
- pnpm 12 构建拦截：`clients/admin/pnpm-workspace.yaml` 改用 `allowBuilds` 替代 `onlyBuiltDependencies`，修 `ERR_PNPM_IGNORED_BUILDS`。
- `dotnet ef database update` 多 DbContext 歧义：明确要求 `--context AppDbContext`。

---

## [0.1.11]

- 首个可对外演示的底座版本：能力矩阵全绿（数据访问 / 认证授权 / 作业调度 / 文件存储 / 可观测 / 前端契约 / 缓存 / 测试 / 模板流水线）。
- 13 业务域、70 Controller、257 个 Domain 文件；Docker Compose 编排 + Nginx 网关部署跑通。
- 文档站上线（178 篇零断链文档）；模板裁剪快照发布。