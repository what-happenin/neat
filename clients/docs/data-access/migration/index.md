---
title: 数据库迁移
order: 4
lastUpdated: true
---

# 数据库迁移

欢迎访问 数据库迁移 模块文档。

## 目录

- [开发工作流](dev-workflow.md)
- [生产部署与脚本管理](production-deploy.md)
- [常见问题与故障排除](troubleshooting.md)

## 核心原则

1.  **Code-First**: 数据库结构变更必须通过 C# Entity 修改，严禁手动修改数据库表结构。
2.  **单一来源**: `server/DBFactory` 项目是数据库定义的唯一真理来源。
3.  **不可变历史**: 除非是本地尚未提交的迁移，否则严禁删除或修改 `Migrations` 文件夹中的历史文件。
4.  **幂等脚本**: 生产环境脚本必须是幂等的（Idempotent），包含 `IF NOT EXISTS` 检查，可重复执行而不报错。
