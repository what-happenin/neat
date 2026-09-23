# 部署目录说明

## 目录结构

```
deploy/
├── data/           # 数据持久化目录
│   └── mssql/      # SQL Server 数据文件（已忽略）
├── logs/           # 日志目录（已忽略）
│   └── nginx/      # Nginx 日志
└── nginx/          # Nginx 配置文件
    ├── nginx.conf
    └── conf.d/
        ├── web.conf
        ├── admin.conf
        └── api.conf
```

## 重要说明

### 📁 数据目录 (`data/`)

- **用途**：Docker 容器的数据持久化
- **内容**：SQL Server 数据库文件 (.mdf, .ldf)
- **Git 状态**：**已忽略**（不会提交到仓库）
- **原因**：
    - 数据库文件很大，不适合版本控制
    - 每个环境的数据不同
    - 可能包含敏感数据

### 📝 日志目录 (`logs/`)

- **用途**：应用和 Nginx 日志
- **内容**：运行时日志文件
- **Git 状态**：**已忽略**（不会提交到仓库）
- **原因**：
    - 日志文件会不断增长
    - 每个环境的日志不同
    - 不需要版本控制

### ⚙️ 配置目录 (`nginx/`)

- **用途**：Nginx 配置文件
- **内容**：nginx.conf, 站点配置
- **Git 状态**：**已跟踪**（会提交到仓库）
- **原因**：
    - 配置文件需要版本控制
    - 团队协作需要共享配置

## Docker 挂载说明

在 `docker-compose.yml` 中：

```yaml
services:
  neat-sqlserver:
    volumes:
      - ./deploy/data/mssql:/var/opt/mssql/data # 数据持久化

  neat-gateway:
    volumes:
      - ./deploy/nginx/nginx.conf:/etc/nginx/nginx.conf
      - ./deploy/nginx/conf.d:/etc/nginx/conf.d
      - ./deploy/logs/nginx:/var/log/nginx # 日志输出
```

## 初始化

首次部署时，这些目录会自动创建：

```bash
# 目录结构已通过 .gitkeep 文件保留
# Docker 启动时会自动创建数据和日志文件
docker-compose up -d
```

## 清理数据

如果需要清理数据（**谨慎操作**）：

```bash
# 停止容器
docker-compose down

# 清理数据库文件（会丢失所有数据！）
rm -rf deploy/data/mssql/*

# 清理日志
rm -rf deploy/logs/*

# 重新启动
docker-compose up -d
```

## 备份建议

定期备份数据目录：

```bash
# 备份数据库
tar -czf backup-$(date +%Y%m%d).tar.gz deploy/data/mssql/

# 或使用 SQL Server 备份命令
docker compose exec sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P 'YourPassword' \
  -Q "BACKUP DATABASE [YourDatabase] TO DISK = '/var/opt/mssql/YourDatabase.bak'"
```

## 注意事项

1. ✅ **不要手动修改** `data/mssql/` 目录下的文件
2. ✅ **定期清理** `logs/` 目录，避免占用过多磁盘空间
3. ✅ **定期备份** 数据库文件
4. ✅ **权限问题**：确保 Docker 容器有读写权限

```bash
# 如果遇到权限问题
sudo chown -R 10001:0 deploy/data/mssql
sudo chmod -R 755 deploy/data/mssql
```
