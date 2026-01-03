## 附：文档目录整理建议

`docs/dev_ops` 目录下的文档建议按 **[序号]_[分类]_[主题]** 进行管理，保持文件名简短有序。

建议结构：  (文件名称建议中文)

*   **00-09: 需求与规范 (Standards)**
    *   `00_index.md` (索引页)
    *   `01_deployment_requirements.md` (部署需求)
*   **10-19: 基础构建 (Infrastructure)**
    *   `10_docker_build_guide.md` (Docker 构建指南)
    *   `11_linux_setup.md` (Linux 环境初始化)
*   **20-29: 部署与更新 (Operations)**
    *   `20_ubuntu_update_guide.md` (即本文档)
    *   `21_database_migration.md` (数据库迁移手册)
*   **90-99: 故障排查 (Troubleshooting)**
    *   `90_common_issues.md` (常见问题)

**整理建议**：
1.  **定期归档**：将过时的文档移动到 `archive/` 子目录。
2.  **README 索引**：在该目录下维护一个 `README.md`，列出当前生效的“权威指南”链接，避免团队成员看错旧文档。