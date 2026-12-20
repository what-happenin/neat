# Changelog（对外升级口径）

> **本文是仓库根的对外升级入口**，集中记录破坏性变更与版本索引入口；**对内完整变更历史见文档站** [clients/docs/changes/版本变更日志.md](clients/docs/changes/版本变更日志.md)（Keep a Changelog 全量记录）。
>
> **约定**：发布新版本前，必须在本文件补一条该版本摘要，并同步更新文档站版本变更日志。升级请遵循「**模板快照 + CHANGELOG + 迁移脚本**」三件套口径。

所有显著变更均遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.0.0/) 与 [语义化版本](https://semver.org/lang/zh-CN/)。

---

## [Unreleased]

> 下一版本待发布内容占位。

---

## [v0.1.14] - 2026-12-20

主题：**体验与监控补强 + 调度管理线上化**。

### Added

- **定时任务管理**：后端任务管理 API（`/api/admin/system/tasks` 九端点）+ 管理端页面（列表 / 富配置编辑 / 启停 / 立即执行 / 执行日志抽屉 / 执行统计）；任务计划改为**数据库配置（SysRecurringJob）为主**，首次启动一次性导入 3 条内置任务，删除不复活
- 命令式调度支持：单任务「立即执行」触发
- 全局搜索（Ctrl+K 快捷搜索当前账号可见菜单，纯前端）
- 后端启用响应压缩（gzip）；生产 nginx 默认启用 gzip 压缩（SSE 实时通道豁免）
- 滑块行为验证码（登录页，可切换图形/滑块形态）
- 字典管理、锁屏功能、岗位管理（含主归属岗位）、登录页配置、在线用户监控、公告跑马灯等

### Changed

- dev 本地开发模式绕过登录验证码（`shouldRequireCaptcha` 前端判定，后端 Development/Local/Test 环境豁免）
- 登录界面布局对齐；多标签页布局改造；代码生成工具（分解包下载 / 配置持久化 / 界面优化）
- 移动端（uni-app Vue3 + @wot-ui/ui v2）大量原型与业务示例功能
- 版本号 SSOT：`server/src/Web/appsettings.json` → `App:Version = v0.1.14`（与 tag 对齐）

### Fixed

- 授权覆盖收口：Job / FileAsset / Upload Controller 写接口补齐 `[PermissionAuthorize]`
- 后端集成测试套件补滑块形态验证码豁免用例（AuthLoginSmokeTests 11/11）
- 前端 type-check 存量错误修复（定时任务页 `useListHelpers` 泛型 / DTO 映射 / TaskLogDrawer 原型死代码）

> 完整明细见文档站 [版本变更日志](clients/docs/changes/版本变更日志.md)。

---

## 版本索引（完整历史见文档站）

| 版本 | 主题 | 链接 |
| :-- | :-- | :-- |
| v0.1.14 | 体验与监控补强 + 调度管理线上化 | [文档站日志](clients/docs/changes/版本变更日志.md#014) |
| v0.1.13 | 安全 + 多语言 + 分包等 | [文档站日志](clients/docs/changes/版本变更日志.md) |
| v0.1.12 → v0.0.1 | 完整版本历史 | [文档站日志](clients/docs/changes/版本变更日志.md) |