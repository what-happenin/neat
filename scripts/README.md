# EDUA 项目脚本工具集

本目录包含 EDUA 项目的开发辅助工具和运维部署脚本。

## 📁 目录结构

```text
scripts/
├── README.md                 # 本文档
├── dev/                      # 开发辅助脚本 (Local Development)
│   ├── convert_encoding.py   # 文件编码转换工具 (UTF-8 + LF)
│   └── refactor_frontend.py  # 前端重构工具 (如移除前缀)
└── ops/                      # 运维部署脚本 (Operations)
    └── backup_db.sh          # 数据库备份脚本
```

## 🛠️ 脚本使用指南

### 1. 开发辅助工具 (`scripts/dev/`)

#### 1.1 `convert_encoding.py` - 文件编码标准化
**功能**: 将项目代码统一转换为 UTF-8 (无 BOM) 编码和 LF 换行符。
**用法**:
```bash
# 在项目根目录执行
python scripts/dev/convert_encoding.py [目录路径]

# 示例：处理 server 目录
python scripts/dev/convert_encoding.py server
```

#### 1.2 `refactor_frontend.py` - 前端重构工具
**功能**: 批量处理前端组件重命名及引用更新（例如移除 `Dt` 前缀）。
**用法**:
```bash
python scripts/dev/refactor_frontend.py
```

### 2. 运维脚本 (`scripts/ops/`)

#### 2.1 `backup_db.sh` - 数据库备份
**功能**: 执行 SQL Server 数据库备份操作。
**用法**:
```bash
./scripts/ops/backup_db.sh
```
