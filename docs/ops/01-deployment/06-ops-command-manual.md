---
title: 📋 项目部署运维常用命令速查手册 (Ubuntu 20.04 + Docker)
---

# 📋 项目部署运维常用命令速查手册 (Ubuntu 20.04 + Docker)

> **适用场景**：新购阿里云/腾讯云 Ubuntu 20.04 服务器初始化、项目部署、日常运维排查。
> **目标用户**：运维新手、开发人员。

---

## 1. 🛠️ Ubuntu 基础环境初始化 (新机必做)

拿到一台全新的服务器，首先执行以下命令初始化环境。

### 1.1 更新系统与安装必备工具
```bash
# 1. 更新软件包列表并升级系统
sudo apt update && sudo apt upgrade -y

# 2. 安装常用工具
# curl/wget: 下载工具
# git: 代码拉取
# vim: 编辑器
# htop: 进程监控
# unzip: 解压工具
# ufw: 防火墙管理
sudo apt install -y curl wget git vim htop unzip ufw
```

### 1.2 设置时区 (防止日志时间errors)
```bash
# 设置为中国上海时间
sudo timedatectl set-timezone Asia/Shanghai

# 验证
date
# 输出应包含 CST (China Standard Time)
```

### 1.3 🛡️ 防火墙安全设置 (UFW)
⚠️ **注意**：操作防火墙前，**务必先开放 SSH 端口 (22)**，否则会把自己锁在外面！

```bash
# 1. 允许 SSH 连接 (必须！)
sudo ufw allow 22/tcp

# 2. 允许 Web 服务端口
sudo ufw allow 80/tcp   # HTTP
sudo ufw allow 443/tcp  # HTTPS

# 3. 允许数据库端口 (仅开发测试用，生产环境建议通过内网IP访问，不要开放外网)
# sudo ufw allow 1433/tcp

# 4. 启用防火墙
sudo ufw enable
# 输入 y 确认

# 5. 查看防火墙状态
sudo ufw status
```

---

## 2. 🐧 Vim 编辑器生存指南 (新手必看)

Linux 服务器上修改配置文件 (如 `appsettings.json`, `nginx.conf`) 必须掌握 Vim。

### 基础操作流程
1.  **打开文件**：`vim filename.txt`
2.  **进入编辑模式**：按键盘上的 `i` 键 (左下角显示 `-- INSERT --`)。
3.  **修改内容**：像记事本一样打字。
4.  **保存退出**：
    *   按 `Esc` 键退出编辑模式。
    *   输入 `:wq` (Write & Quit)，然后按回车。

### 救命命令
*   **强制退出不保存** (改乱了想重来)：按 `Esc` -> 输入 `:q!` -> 回车。
*   **搜索关键字**：按 `Esc` -> 输入 `/keyword` -> 回车 (按 `n` 查找下一个)。
*   **撤销修改**：按 `Esc` -> 按 `u`。

---

## 3. 🐳 Docker & Docker Compose 常用命令

### 3.1 安装 Docker (阿里云镜像源)
```bash
# 一键安装脚本 (使用阿里云镜像加速，速度快)
curl -fsSL https://get.docker.com | bash -s docker --mirror Aliyun

# 启动 Docker 并设置开机自启
sudo systemctl start docker
sudo systemctl enable docker
```

### 3.2 项目服务管理 (在 docker-compose.yml 所在目录执行)
```bash
# 🚀 启动/更新所有服务 (后台运行)
docker compose up -d

# 🔄 重启所有服务
docker compose restart

# 🔄 重启特定服务 (如只重启后端)
docker compose restart neat-api

# 🛑 停止并删除容器 (保留数据卷)
docker compose down
```

### 3.3 🔍 日志与排查 (核心)
```bash
# 👀 查看实时日志 (最后 100 行，持续刷新)
# 对应服务名参考 docker-compose.yml 中的 service name
docker compose logs -f --tail=100 neat-api       # 后端 API
docker compose logs -f --tail=100 neat-gateway   # Nginx 网关
docker compose logs -f --tail=100 neat-sqlserver # 数据库

# 📊 查看容器运行状态 (检查是否 Exited)
docker compose ps

# 🐚 进入容器内部 (调试文件、网络)
docker exec -it neat-api /bin/bash
```

### 3.4 🧹 清理磁盘空间
```bash
# 删除所有未使用的镜像 (释放空间)
docker image prune -f

# 删除所有未使用的容器、网络、镜像 (慎用)
docker system prune -a
```

---

## 4. 📦 Git 代码部署操作

### 4.1 拉取最新代码
```bash
# 拉取最新代码
git pull

# 如果提示有冲突，且你想直接覆盖本地修改：
git fetch --all
git reset --hard origin/main
git pull
```

### 4.2 权限处理
```bash
# 如果脚本无法执行 (Permission denied)
chmod +x deploy/sh/*.sh
```

---

## 5. 🔒 SSL 证书管理 (acme.sh)

### 5.1 安装 acme.sh
```bash
curl https://get.acme.sh | sh -s email=your@email.com
source ~/.bashrc
```

### 5.2 申请证书 (以阿里云 DNS 为例)
```bash
# 设置阿里云 Key (需先获取)
export Ali_Key="你的Key"
export Ali_Secret="你的Secret"

# 申请泛域名证书
acme.sh --issue --dns dns_ali -d hongjy.cn -d *.hongjy.cn
```

### 5.3 安装证书到 Nginx
```bash
# 将证书安装到项目映射目录
acme.sh --install-cert -d hongjy.cn \
--key-file       /home/neat/deploy/nginx/ssl/hongjy.cn.key  \
--fullchain-file /home/neat/deploy/nginx/ssl/hongjy.cn.cer \
--reloadcmd     "docker compose restart neat-gateway"
```

---

## 6. ⏰ 定时任务 (Crontab)

### 常用命令
```bash
# 编辑定时任务
crontab -e
# (第一次选编辑器推荐选 1. /bin/nano 或 /usr/bin/vim)

# 查看现有任务
crontab -l
```

### 示例：每天凌晨 3 点备份数据库
```cron
# m h  dom mon dow   command
0 3 * * * /bin/bash /home/neat/deploy/sh/backup_db.sh >> /home/neat/deploy/logs/backup.log 2>&1
```

---

## 7. 🚀 进阶技巧：命令别名 (Alias)

为了少打字，可以将常用长命令设置为别名。
编辑 `~/.bashrc`：
```bash
vim ~/.bashrc
```

在文件末尾添加：
```bash
# Docker 简写
alias dps='docker compose ps'
alias dlogs='docker compose logs -f --tail=100'
alias drestart='docker compose restart'
alias dup='docker compose up -d'
```

生效配置：
```bash
source ~/.bashrc
```

**使用效果**：
*   查日志只需输入：`dlogs neat-api`
*   看状态只需输入：`dps`
