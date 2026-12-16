# Changelog（对外升级口径）

> **本文是仓库根的对外升级入口**，集中记录破坏性变更与版本索引入口；**对内完整变更历史见文档站** [clients/docs/changes/版本变更日志.md](clients/docs/changes/版本变更日志.md)（Keep a Changelog 全量记录）。
>
> **约定**：发布新版本前，必须在本文件补一条该版本摘要，并同步更新文档站版本变更日志。升级请遵循「**模板快照 + CHANGELOG + 迁移脚本**」三件套口径。

所有显著变更均遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.0.0/) 与 [语义化版本](https://semver.org/lang/zh-CN/)。

---

## [Unreleased]

### Added

- 全局搜索（Ctrl+K 快捷搜索当前账号可见菜单，纯前端）
- 后端启用响应压缩（gzip）；生产 nginx 默认启用 gzip 压缩（SSE 实时通道豁免）
- 根目录新增本 CHANGELOG.md（对外升级口径入口）

### Changed

> 本区段示例；发布时按实际变更补记。完整明细见文档站版本变更日志。

---

## 版本索引（完整历史见文档站）

| 版本 | 主题 | 链接 |
| :-- | :-- | :-- |
| v0.1.14-rc（进行中） | 体验与监控补强 | [文档站日志](clients/docs/changes/版本变更日志.md#unreleased) |
| v0.1.13 | 安全 + 多语言 + 分包等 | [文档站日志](clients/docs/changes/版本变更日志.md) |
| v0.1.12 → v0.0.1 | 完整版本历史 | [文档站日志](clients/docs/changes/版本变更日志.md) |