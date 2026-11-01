# 部署目录说明

## 目录结构

```
deploy/
├── data/           # 数据持久化目录（运行时产物，已忽略）
│   ├── mssql/      # SQL Server 数据文件 + 引擎日志
│   └── redis/      # Redis AOF 持久化
├── logs/           # 日志目录（运行时产物，已忽略）
│   ├── app/        # 后端 API 的 Serilog 文件日志（挂载自容器 /app/logs）
│   └── nginx/      # Nginx 日志
├── nginx/          # Nginx 配置文件
│   ├── nginx.conf
│   └── conf.d/
│       ├── web.conf
│       ├── admin.conf
│       └── api.conf
├── compose/        # 编排覆盖文件
│   └── docker-compose.test.yml   # 测试环境差异（-Env Test 自动叠加）
├── scripts/        # 部署运维脚本
│   ├── deploy-neat.ps1   # 开发机（Windows）发布入口
│   └── update_app.sh     # 服务器本机更新
├── example.env     # 环境变量模板（复制为仓库根 .env）
└── README.md       # 本文件
```

## 重要说明

### 📁 数据目录 (`data/`)

- **用途**：Docker 容器的数据持久化
- **内容**：SQL Server 数据文件（`.mdf` / `.ldf`）、SQL Server 自身引擎日志（`mssql/log/`）、`mssql/secrets/`；以及 Redis 的 AOF 文件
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
      # 挂载的是 /var/opt/mssql（父目录），因此数据库文件与引擎日志都会落在此处
      - ./deploy/data/mssql:/var/opt/mssql

  neat-redis:
    volumes:
      - ./deploy/data/redis:/data

  neat-api:
    volumes:
      - ./deploy/logs/app:/app/logs # Serilog 文件日志，落盘到宿主机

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

## 密钥治理 (Secrets)

项目需要的全部敏感项及其注入方式：

| 变量 | 用途 | 注入方式 |
| :--- | :--- | :--- |
| `DB_PASSWORD` | SQL Server `sa` 口令 | 根目录 `.env`（compose 必填） |
| `JWT_SECRET_KEY` | JWT 签名密钥（≥32 字节） | `.env`，或后端环境变量 `IdentitySettings__Jwt__SecretKey` |
| `ALIYUN_ACCESS_KEY_ID` / `ALIYUN_ACCESS_KEY_SECRET` | 对象存储与 OCR | `.env` |
| `ALIYUN_BAILIAN_API_KEY` | 百炼大模型 | `.env` |

初始化 `.env` 与生成随机口令：

```bash
cp deploy/example.env .env
openssl rand -base64 24          # 生成 DB_PASSWORD / JWT_SECRET_KEY，每次生成一个
```

**缺失时的行为是刻意的快速失败**：根目录没有 `.env`（或未设置 `DB_PASSWORD`）时 `docker compose` 会直接报错退出并提示配置方式；后端启动时若 JWT 密钥缺失或短于 32 字节，同样启动即失败。仓库与编排中**不存在任何内置默认口令**。

**本地开发**：后端连接串与 JWT 密钥请写入 `server/src/Web/appsettings.Local.json`（已被 `.gitignore` 忽略，加载顺序最后、会覆盖其他 appsettings），或改用环境变量 `ConnectionStrings__DefaultConnection` / `IdentitySettings__Jwt__SecretKey`。`neat-secrets.md` 是留给自己存放密钥笔记的位置，同样已被忽略。

### 轮换流程 (Rotation)

1. 生成新值后只写入 `.env` 或服务器上的秘密管理，不要在聊天、工单、文档里明文传递。
2. 数据库口令：先执行 `ALTER LOGIN sa WITH PASSWORD = '新口令';`，再更新 `.env`，然后 `docker compose up -d neat-sqlserver neat-api`。
3. JWT 密钥：更换后所有已签发 Token 立即失效，用户需重新登录；重启 `neat-api` 即生效。
4. 阿里云 AccessKey：先在控制台创建新 Key 并更新 `.env` 验证通过，再在控制台禁用/删除旧 Key。

### 若密钥曾进入 Git 历史

用 `git log -S "<密钥片段>" --all --oneline` 可以确认是否发生过提交。一旦发生，**必须按已泄露处理**：立即在对应平台轮换该密钥，再用 `git filter-repo`（或 `bfg --replace-text`）重写历史并强制推送。重写会改变所有提交 SHA、需要团队统一协调，且具有破坏性，操作前务必备份仓库。

## 发布入口 (Release Entries)

仓库提供两个发布入口，职责不同，不要混用：

| 入口 | 运行位置 | 行为 | 适用场景 |
| :--- | :--- | :--- | :--- |
| `deploy/scripts/deploy-neat.ps1` | Windows 开发机 | 校验工作区干净 → `git push` → SSH 到服务器 `git reset --hard` + `docker compose up -d --build` | 从本地一键发布 |
| `deploy/scripts/update_app.sh` | 服务器本机 | `git pull` + `docker compose up -d --build` + 清理悬空镜像 | 服务器上手动更新 |

> **提示**：`deploy/scripts/deploy-neat.ps1` 会让服务器强制与 `origin/<当前分支>` 同步（`git reset --hard`），服务器上的本地改动会被丢弃。生产机无需本地改动，可直接发布；测试机所需的差异已固化在编排覆盖文件中（见下），同样不会丢。

### 目标环境 (Environments)

`deploy/scripts/deploy-neat.ps1` 用 `-Env` 选择目标环境，默认为生产：

| 环境 | 服务器 | 部署目录 | 编排 |
| :--- | :--- | :--- | :--- |
| `Prod`（默认） | `192.168.1.200` | `/srv/app/neat` | 仅 `docker-compose.yml` |
| `Test` | `192.168.233.129` | `/home/hongjy/neat` | 叠加 [compose/docker-compose.test.yml](compose/docker-compose.test.yml) |

```powershell
.\deploy\scripts\deploy-neat.ps1                    # 生产，全部模块
.\deploy\scripts\deploy-neat.ps1 Frontend           # 生产，仅前端
.\deploy\scripts\deploy-neat.ps1 -Env Test          # 测试，全部模块
.\deploy\scripts\deploy-neat.ps1 Backend -Env Test  # 测试，仅后端
```

> **提示**：用 Windows 自带的 Windows PowerShell 5.1 即可（脚本已兼容），无需另装 PowerShell 7（`pwsh`）。若提示脚本「未数字签名」，执行一次 `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`。

测试机与生产机有 3 处环境差异，已全部固化在 `deploy/compose/docker-compose.test.yml`：环境变量切 `Test`、外部网络由 `service_mesh` 改指向测试机已有的 `hub_network`、直连暴露 `18080`/`18081`。因为差异进了仓库，测试机上的手工改动可以丢弃，部署不再需要事后打补丁。

## 端口暴露 (Ports)

- `neat-sqlserver`：默认开放 `14333 -> 1433`（`.env` 的 `DB_PORT` 可调），供开发机从局域网直连调试（内网部署，风险可控）。若上公网请改回注释以保持数据库不对外暴露。
- `neat-gateway` 与 `neat-redis`：`ports` 默认**注释掉**，仅容器网络内互通（`neat-api → neat-sqlserver:1433`、`→ neat-redis:6379`）。
- 端口由测试环境 overlay `deploy/compose/docker-compose.test.yml` 额外暴露 `18080` / `18081`（网关），数据库端口沿用主 compose 的 `14333`。
