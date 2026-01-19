---
title: 目录结构与脚本说明
order: 80
lastUpdated: true
---

# 目录结构与脚本说明

## 1. 目录结构调整方案

为了适应团队开发协作，以及后续脚本工具的扩展，对项目根目录下的 `scripts` 和 `docs` 目录进行职能拆分与重组。

### 1.1 核心原则
*   **职能分离**：文档 (`docs`)、数据库 (`database`)、工具脚本 (`scripts`) 相互独立，避免混杂。
*   **环境隔离**：区分开发辅助脚本 (`dev`) 与 运维部署脚本 (`ops`)。
*   **标准化命名**：统一使用英文小写 + 下划线命名，避免中文乱码与跨平台兼容性问题。

### 1.2 新目录结构树

```text
/
├── database/                 # [New] 数据库相关资源
│   ├── backups/              # 数据库备份文件 (.bak)
│   ├── seeds/                # 数据初始化/种子数据脚本
│   └── scripts/              # 通用数据库维护脚本 (如清理、修正等)
│
├── scripts/                  # 工具脚本集合
│   ├── dev/                  # 开发辅助工具 (本地运行)
│   │   └── refactor/         # 重构/代码生成相关脚本
│   └── ops/                  # 运维/部署脚本 (服务器运行)
│
└── docs/                     # 项目文档 (仅存放 .md, .pdf, 图片等)
    ├── development/          # 开发规范与指南
    ├── infrastructure/       # 架构设计文档
    └── ...
```

---

## 2. 命名规范

### 2.1 文件与目录命名
*   **通用规则**：全小写英文，单词间用下划线 `_` 分隔 (Snake Case)。
*   **禁止事项**：禁止文件名包含中文、空格、特殊符号。

### 2.2 数据库脚本命名
*   **格式**：`{Sequence}_{Action}_{Description}.sql`
*   **示例**：
    *   `01_init_test_data.sql` (初始化测试数据)
    *   `02_remove_foreign_keys.sql` (移除外键)
    *   `V1.0.1__add_user_table.sql` (版本化升级脚本 - 预留)

### 2.3 工具脚本命名
*   **格式**：`{verb}_{noun}.{ext}`
*   **示例**：
    *   `convert_encoding.py`
    *   `backup_db.sh`

---

## 3. 迁移执行计划 (本次调整)

### 3.1 数据库文件迁移 (`docs/db`, `docs/sql` -> `database/`)
| 原路径 | 新路径 | 说明 |
| :--- | :--- | :--- |
| `docs/db/EDUA_完整_20251221.bak` | `database/backups/edua_full_20251221.bak` | 规范文件名 |
| `docs/sql/01_测试数据.sql` | `database/seeds/01_init_test_data.sql` | 归类为种子数据 |
| `docs/sql/02_删除数据库外键.sql` | `database/scripts/02_remove_foreign_keys.sql` | 归类为维护脚本 |

### 3.2 脚本文件迁移 (`scripts/` -> `scripts/dev`, `scripts/ops`)
| 原路径 | 新路径 | 说明 |
| :--- | :--- | :--- |
| `scripts/convert_to_utf8_lf.py` | `scripts/dev/convert_encoding.py` | 简化名称 |
| `scripts/remove_dt_prefix.py` | `scripts/dev/refactor_frontend.py` | 明确用途 |
| `scripts/mssql_backup.sh` | `scripts/ops/backup_db.sh` | 运维脚本归类 |

### 3.3 后续扩展建议
*   **数据库升级**：若未来引入非 EF Core 的 SQL 变更脚本，建议在 `database/migrations/` 下按版本号管理 (e.g., `V1.0__init.sql`).
*   **文档清理**：`docs` 目录应保持纯净，不再存放二进制文件或脚本。
