# 数据库迁移 (Migration) 指南

本目录包含 Neat 项目的数据库迁移、版本管理与生产环境部署规范。

## 文档索引

- **[01. 开发工作流 (Development Workflow)](./01-dev-workflow.md)**  
  面向开发人员：如何创建迁移、更新本地数据库、处理冲突。

- **[02. 生产部署与脚本管理 (Production Deployment)](./02-production-deploy.md)**  
  面向运维/发布：如何生成生产环境脚本、脚本目录结构、版本管理策略。

- **[03. 常见问题 (Troubleshooting)](./03-troubleshooting.md)**  
  常见errors（如 Identity Insert、Schema 冲突）的解决方案。

## 核心原则

1.  **Code-First**: 数据库结构变更必须通过 C# Entity 修改，严禁手动修改数据库表结构。
2.  **单一来源**: `server/DBFactory` 项目是数据库定义的唯一真理来源。
3.  **不可变历史**: 除非是本地尚未提交的迁移，否则严禁删除或修改 `Migrations` 文件夹中的历史文件。
4.  **幂等脚本**: 生产环境脚本必须是幂等的（Idempotent），包含 `IF NOT EXISTS` 检查，可重复执行而不报错。
