---
title: 更新日志 (Changelog)
order: 2
lastUpdated: true
---

# 更新日志 (Changelog)

本文件记录 Neat 各版本的显著变更，格式遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，版本号遵循[语义化版本](https://semver.org/lang/zh-CN/)。

> **说明**：v0.0.1 ~ v0.0.6 为**事后回填**，由各 tag 区间的 Git 提交历史归纳而成，非当时记录，粒度粗于正常发布日志。自 **v0.0.7 起**改为随发布同步记录。

---

## [Unreleased]

### Added

- 健康检查端点：`/health`（就绪探针，含数据库连通性检查）与 `/health/live`（存活探针，不检查依赖）。
- `docker-compose` 为 `neat-api` 增加 healthcheck，并将 `neat-gateway` 的 `depends_on` 升级为 `condition: service_healthy`。

### Changed

- 根 `README.md` 重写：明确「底座 + SaaS 壳」双层定位，目录结构、启动命令与端口全部对齐仓库现状。
- 文档站首页与快速开始重写：移除失效的 Go / PostgreSQL 环境要求与占位符仓库地址，包管理统一为 pnpm。
- `.gitignore` 移除失效的 `pnpm-lock.yaml` 忽略项，改为显式忽略 `package-lock.json` 与 `yarn.lock`。

### Fixed

- 修正 `migration/dev-workflow.md` 中失效的工程名（`server/DBFactory` → `server/src/DataAccess`、`server/API` → `server/src/Web`、`server/Model` → `server/src/Domain`）。
- 修复 `ops/deployment/project-migration-guide.md` 中畸形代码围栏导致的整页围栏配对错乱。

### Removed

- 删除根目录与 `clients/admin`、`clients/web` 下冗余的 `package-lock.json`（本仓库统一使用 pnpm，双锁必然漂移）。

---

## [0.0.6] - 2026-01-25

主题：**DDD 结构重构与通知中心**。

### Added

- 轻量事件总线机制，并基于它开发通知中心功能。
- 后台首页重构为 dashboard 布局，新增统计与图表组件。
- 文档站 sidebar 排序优化与索引页自动生成。

### Changed

- 项目结构重构为遵循 DDD 模式；项目重命名与命名空间重构。
- 通知模板模块重构并迁移至 Notification 领域。
- 系统配置模块重构为领域驱动设计，配置文档与代码结构同步重构。
- 国际化模块重构为自动加载模式。
- 权限常量与菜单种子数据重构为模块化结构；数据权限架构文档与实现重构。
- admin 端系统设置模块 API 与样式重构，前端代码结构与样式重构，用户状态枚举统一为强类型。
- 文档结构与命名规范重构，新增 setup guide 与命名标准。

### Fixed

- 将多个实体的 `UserId` 字段改为可空类型。
- 列表高度调整。

### Removed

- 移除数据库 `system` schema 并清理无用表。
- 将 vitepress cache 移出版本控制。

---

## [0.0.5-template] - 2026-01-21

首个**模板快照**版本，仅作为模板仓库（`neat-template`）的版本锚点，不对应主干功能变更。按剪裁方案移除 `DataOrg`/`Learning`/`Testing` 三个垂直业务域后发布。

---

## [0.0.5] - 2026-01-19

主题：**权限体系与组织管理成型**。

### Added

- 数据权限基础架构设计与落地，用户列表应用通用数据权限过滤方案。
- 组织管理功能：组织架构、用户关联组织、组织树算法。
- 角色管理与授权：角色 CRUD、可配置角色数据权限、内置角色数据权限种子、分配权限独立组件。
- 菜单模块重构并实现动态路由加载，补充缺失的菜单种子数据。
- 三方应用管理与密钥管理能力，OpenAPI 接口对接授权。
- 文件资产列表管理功能。
- 手机验证码功能。
- 项目剪裁（模板化）方案。
- 阿里云 ACR 配置与容器管理规范、密钥设置规范、代码版本控制与分支管理规范。

### Changed

- 权限系统重构：统一权限标识格式与权限验证方式，新增授权动作类型。
- 内容管理菜单支持动态权限配置，不同平台共用同一套控制器权限配置。
- 身份认证安全功能增强，授权认证流程优化。
- 移除 `roletype` 相关代码，彻底重构为仅保留数据库字段。
- JSON 种子数据重构为 C# 类；建立数据库迁移脚本规范。
- 前后端代码优化与模块化重构，使其适合剪裁。

### Fixed

- 修正错误码映射与 Token 刷新逻辑。
- 修复 Token 刷新后菜单空白问题。
- 修复权限分配与菜单显示问题。

---

## [0.0.4] - 2026-01-10

**应急版本**，与 v0.0.3 同日发布，经 `hotfix/v0.0.4-urgent-fix` 分支合入。

### Fixed

- 一项紧急安全修复（`fix(security): urgent fix`）。

---

## [0.0.3] - 2026-01-10

主题：**正式定名「简序 Neat」与数据精炼功能**。

### Added

- 项目正式定名：中文名「简序」、英文名 Neat、域名 `neatu.cn`；配置文件增加 neat 中文前缀。
- 数据精炼（Smart Refine）会员版功能：会员中心数据精炼界面、模板管理 CRUD。
- 阿里云 OCR 接口对接。
- OSS 直连文件上传方式。
- 创建独立 dataorg 仓库。
- 故障排查指南、Ubuntu 部署手册容器管理章节。

### Changed

- 会员中心适配移动端界面，重构代码以提升扩展性与可维护性。
- 登录/注册页样式重构，适配移动端与 PC 左右分栏；前端响应式兼容改造。
- 数据精炼前后端代码按模块重构，封装单一职责。
- 接入 hub 网络配置；用户端增加生产环境接口转发配置。

### Fixed

- 修复 OCR 多题解析失败问题。
- 修复代理之后 SSE 请求后端无法接收的问题。
- 修复数据库连接数暴多，支持通过 IP 端口本地测试访问。
- 修复 Nuxt 部署报错；禁止预渲染所有路由。
- `vue-cropper` 改用 `ClientOnly` 与 `defineAsyncComponent`，避免 SSR 构建崩溃。
- 修复站点信息获取失败、构建容器时请求服务接口报错。
- 修正 web / admin / server 多处目录与文件名大小写。

---

## [0.0.2] - 2025-12-25

主题：**基础设施模块化与工程化治理**。

### Added

- 引入雪花算法与缓存组件。
- 密文加解密通用基础服务。
- 邮件发送组件；重构 SMS 短信服务。
- 导入导出通用组件，支持多格式文件；Excel 导入导出与题目导入导出基础版。
- 实时推送组件，用于实时反馈题目整理进度；增加暗夜模式。
- 后端多语言基础模块，附题库多语言示例。
- 数据库定时备份脚本。
- 外部接口调用能力。

### Changed

- 文件存储基础模块重构，移除静态文件帮助类。
- 移除 `CacheHelper`、`RequestHelper` 等静态帮助类，重构控制器与服务层命名空间。
- 数据访问层代码重构优化。
- 前后端配置文件区分开发环境与生产环境。
- Docker 服务接入 hub 网络；新增 `nginx.conf` 全局配置维护。
- 部署步骤沉淀为可复用资产；开发文档整理。

### Fixed

- 统一全部 C# 文件编码为 UTF-8 without BOM、换行符统一为 LF，修复 Linux 部署中文乱码（影响 289 个文件）；新增批量转码 Python 脚本。
- 修复验证码无法加载的问题。
- 修复 nginx 代理后字符乱码、SQL 本地连接需要证书的问题。
- 为 SkiaSharp 安装系统字体依赖。
- 修复数据库名字错误；修复若干异常与编译警告。
- 忽略 Docker 数据与日志目录，用 `.gitkeep` 保留目录结构。

---

## [0.0.1] - 2025-11-15

主题：**项目初始化**。

### Added

- 初始化项目仓库，添加 `README.md` 与 `LICENSE`。
- 项目 Git 配置文件。
- 测试环境安装部署与安全生产环境配置文件。
- NLog 日志组件配置与文件日志记录。

### Changed

- 重构项目，移除 历史项目 命名空间；项目重命名。
- 修改数据库名称并重建数据库，移除数据表 `dt` 前缀。

### Fixed

- 若干异常与警告修复；开发文档补充。

---

## 参考链接

- [0.0.6]: https://gitee.com/allenhong/neat/compare/v0.0.5...v0.0.6
- [0.0.5]: https://gitee.com/allenhong/neat/compare/v0.0.4...v0.0.5
- [0.0.4]: https://gitee.com/allenhong/neat/compare/v0.0.3...v0.0.4
- [0.0.3]: https://gitee.com/allenhong/neat/compare/v0.0.2...v0.0.3
- [0.0.2]: https://gitee.com/allenhong/neat/compare/v0.0.1...v0.0.2
- [0.0.1]: https://gitee.com/allenhong/neat/releases/tag/v0.0.1
- [Unreleased]: https://gitee.com/allenhong/neat/compare/v0.0.6...HEAD
