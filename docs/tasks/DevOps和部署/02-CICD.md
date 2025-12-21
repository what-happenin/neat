# Ubuntu20.04部署更新操作步骤

目标：在 Ubuntu 20.04 上以“独立 compose + 内部统一入口 Nginx（18080，仅内网）”运行 EDUA；随后由现有 Hub/Nginx 统一对外发布（子域或子路径）。本指南仅覆盖服务器侧部署与联通，不包含本地构建细节（见《02_edua_docker构建指南》）。

---

## 0. 前提与准备

- 系统：Ubuntu 20.04 LTS（x64），具备 sudo 权限的用户（示例：hongjy）
- 目录：建议部署到 /home/hongjy/edua
- 域名（示例）：edua.hongjy.cn（由 Hub 统一 TLS）
- 你已准备好的项目文件（从本地上传）：
  - docker-compose.yml
  - deploy/（包含 nginx 配置、日志目录、mssql 数据目录）
  - Server/API/Dockerfile
  - Admin/dist（前端构建产物）
  - 以及项目源代码（按需）

> 上传工具建议：WinSCP（图形化）或 scp/rsync（命令行）。

---

## 1. 安装 Docker 与 Compose

```bash
# 1) 安装 Docker Engine（官方脚本）
curl -fsSL https://get.docker.com | sudo bash

# 2) 安装 compose 插件（如未自动装上）
sudo apt-get install -y docker-compose-plugin

# 3) 当前用户加入 docker 组（免 sudo）
sudo usermod -aG docker $USER
newgrp docker

# 4) 验证版本
docker --version
docker compose version

# 5) 设置 Docker 开机自启（可选）
sudo systemctl enable docker
```

---

## 2. 放置项目文件

```bash
# 示例：新建部署目录并进入
mkdir -p /home/hongjy/edua
cd /home/hongjy/edua

# 将以下内容从本地上传到当前目录：
# - docker-compose.yml
# - deploy/（包含 nginx/conf.d/edua.conf、logs、data/mssql 等）
# - Server/API/Dockerfile
# - Admin/dist
# - （可选）其余项目源码
```

权限建议：

```bash
# 确保日志与数据目录存在（如未随上传带来）
mkdir -p deploy/logs/nginx deploy/data/mssql
# 赋予当前用户写权限（如需要）
chmod -R u+rwX deploy

# 2) 把卷目录改给 UID 10001（官方镜像 mssql 用户）
sudo chown -R 10001:0 ./deploy/data/mssql
sudo chmod -R 770      ./deploy/data/mssql
# 如用 macOS / WSL2 可省略 chmod，Linux 需保证 group 可写
```

### 2.x 使用 Git 拉取项目（免手动上传）

说明：若不想手动逐个上传文件，可在服务器直接用 Git 拉取仓库代码。为避免在服务器安装 Node 构建前端，建议将“已构建的前端产物”随发布分支一并提交（目录建议为 web/admin/dist 或 Admin/dist，与 compose 中挂载路径一致）。

步骤：
sh

# 0) 进入部署目录（如不存在先创建）

mkdir -p /home/hongjy/edua && cd /home/hongjy/edua

# 1) 安装 git（Ubuntu）

sudo apt-get update && sudo apt-get install -y git

# 2) （可选）配置 SSH 拉取：将服务器公钥加到代码托管平台

# cat ~/.ssh/id_rsa.pub  # 如无密钥：ssh-keygen -t ed25519 -C "edua-deploy"

# 3) 克隆仓库（推荐拉取发布分支或 tag；以下示例使用 release 分支）

# HTTPS

git clone --depth=1 --single-branch -b dev <https://gitee.com/allenhong/edua.git> .

# 或 SSH

# git clone --depth=1 --single-branch -b release/edua-v1 git@<your-git-host>:<org>/<repo>.git

# 4) 确认前端产物（二选一）

# A. 发布分支已包含构建产物：web/dist 或 Admin/dist（推荐） → 无需额外操作

# B. 若未包含 dist：需单独上传 dist 到上述目录（或在服务器安装 Node 构建，不推荐）

# 5) 初始化目录权限（若需要）

mkdir -p deploy/logs/nginx deploy/data/mssql
chmod -R u+rwX deploy

### 2.x 配置 Docker 镜像加速器（可选，国内网络推荐）

#### <https://1ms.run/user?menu=10> 毫秒镜像加速

#### <https://gist.github.com/y0ngb1n/7e8f16af3242c7815e7ca2f0833d3ea6> (国内镜像加速方案)
>
> 目的：解决从 Docker Hub 拉取镜像（如 nginx）超时的问题。以阿里云加速器为例，演示如何在 Linux 上“找到、编辑并保存” daemon.json。

1) 获取阿里云专属加速地址  （不是阿里云的机器不让使用了。）

- 登录“阿里云 ACR 控制台” → 找到“镜像加速器”页面  
- 复制专属加速地址，形如：https://<你的ID>.mirror.aliyuncs.com

2) 编辑 /etc/docker/daemon.json

```bash
# 创建配置目录（如不存在）
sudo mkdir -p /etc/docker

# 备份旧文件（若不存在会忽略错误）
sudo cp /etc/docker/daemon.json /etc/docker/daemon.json.bak 2>/dev/null || true

# 使用 nano 编辑（推荐新手；vim 用户可改用 sudo vim /etc/docker/daemon.json）
sudo nano /etc/docker/daemon.json
```

将以下内容粘贴进去（注意：JSON 不允许注释；把 <你的ID> 替换为你的专属加速域名）：

```json
{
  "registry-mirrors": [
    "https://<你的ID>.mirror.aliyuncs.com",
    "https://docker.m.daocloud.io"
  ],
  "dns": ["223.5.5.5", "8.8.8.8"]
}
```

保存与退出：

- nano：Ctrl+O 回车保存，Ctrl+X 退出
- vim：输入 :wq 回车

3) 使配置生效并验证

```bash
sudo systemctl daemon-reload
sudo systemctl restart docker
docker info | grep -i "Registry Mirrors" -A2
```

4) 可选：预拉常用镜像（减少首次超时）

```bash
docker pull nginx:1.25
docker pull mcr.microsoft.com/dotnet/sdk:8.0
docker pull mcr.microsoft.com/dotnet/aspnet:8.0
docker pull mcr.microsoft.com/mssql/server:2019-CU23-ubuntu-20.04   -- 生产环境建议固定版本  2019-latest
```

# 6) 构建并启动

docker compose build

# 显式指定工程名（避免与同机其他 compose 冲突）

docker compose -p edua up -d

# 构建指定的服务（示例：仅重建 API）

# docker compose build edua-api && docker compose up -d edua-api

# 7) 后续更新（切换到新 tag/分支）

-- 拉取最新的代码
git pull
git fetch --all --tags
git checkout release/edua-v1.0.1   # 或 git checkout <tag>

# 仅 API 变更

docker compose build edua-api && docker compose up -d edua-api

# compose/nginx 也变更

docker compose up -d注意：

- 若使用“容器内 SQL Server”，compose 中的 sqlserver 服务与数据卷需保留；外部 DB 则移除该服务并调整连接串。
- 请使用“私有仓库/发布分支”管理含敏感配置的 appsettings.json；若未来推到公开仓库，请先进行密钥旋转并改为环境注入。

---

## 3. 启动容器

```bash
# 首次构建镜像（本地构建方案）
docker compose build

# 后台启动
docker compose up -d

# 查看状态
docker compose ps

# 查看关键日志（按需）
docker compose logs --tail 200 edua-api
docker compose logs -f sqlserver # 活 docker logs edua-sqlserver       
docerker compose logs -f edua-admin
```

验证：

```bash
# 前端主页（Vue SPA）
curl -I http://192.168.233.129:18080/

# API 反代（按需替换健康检查路径）
curl -I http://192.168.233.129:18080/api/
```

---

## 4. Hub 对接（对外访问）

在 Hub 的 Nginx 上新增一段配置（任选其一）：

- 子域（推荐，edua.hongjy.cn）：

```nginx
server {
    listen 80;
    server_name edua.hongjy.cn;
    location / {
        proxy_pass http://127.0.0.1:18080/;  # 或者内网 IP:18080
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

- 子路径（可选，/edua/）：

```nginx
location /edua/ {
    proxy_pass http://127.0.0.1:18080/;
    proxy_http_version 1.1;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
}
```

> 子路径模式需要你在前端以 `/edua/` 为 base 构建，并在 API 侧设置 `ASPNETCORE_PATHBASE=/edua`（构建指南中已有说明）。

---

## 5.1 数据库上传备份还原

通过winscp 上传备份文件到 `deploy/data/mssql/backup` 目录下
sudo chmod 775 ./deploy/data/mssql               # mssql 仍可写，others可读

## 5. 常用维护

```bash
# 查看容器状态
docker compose ps

# 启动后台允许
docker compose up -d

# 查看/跟随日志
docker compose logs -f edua-nginx
docker compose logs --tail 200 edua-api
docker logs edua-nginx
docker logs edua-api
docker compose logs --tail 200 sqlserver



# 重新构建 API 并上线（代码更新后）
docker compose build edua-api && docker compose up -d edua-api
docker compose build edua-nginx && docker compose up -d edua-nginx

# 停止与移除（不删数据卷）
docker compose down

# 保存文件后热重载 nginx
docker compose exec edua-nginx nginx -s reload


# 或简单重启 # 重启单个服务
docker compose restart edua-nginx
docker compose restart edua-api
```

---

## 6. 基本排障

- 18080 不通：
  - 确认容器运行：`docker compose ps`
  - 检查防火墙（如启用 ufw）：`sudo ufw status`
- 502/404：
  - 检查 Admin/dist 是否存在且已挂载到 `/usr/share/nginx/html`
  - 检查 `deploy/nginx/conf.d/edua.conf` 是否正确加载
  - 查看 nginx 与 API 日志：`docker compose logs -f edua-nginx edua-api`
- DB 连接失败：
  - 容器内 SQL：将连接串 host 设置为 `edua-sqlserver,1433` 且密码与 compose 一致
  - 外部 SQL：确认容器网络能访问外部 DB（端口/防火墙）

---

## 7. 备份与数据

- SQL Server（容器内）：数据位于 `deploy/data/mssql`（卷挂载）。
- 文件上传目录：若使用本地存储，注意卷的持久化与备份（路径见你的应用配置）。
- 快速备份示例：

```bash
# 关停后做目录级别备份（示例）
docker compose down
 tar -czf backup-$(date +%F).tgz deploy/data/mssql
```

---

完成以上步骤后，EDUA 已在本机内网可访问；按第 4 步配置 Hub 反代，即可对外访问。后续迁移或上云，复用同一目录结构与 compose 文件即可。
