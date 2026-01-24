# Ubuntu 服务器安全基线指南

## 1. 概述

本指南定义了 Neat 项目生产环境 Ubuntu 服务器的基础安全配置标准。所有新部署的服务器在上线前**必须**按此文档完成加固。

**适用范围**：Ubuntu 20.04 LTS / 22.04 LTS / 24.04 LTS

## 2. 基础系统加固

### 2.1 系统更新
确保所有软件包处于最新状态，修补已知漏洞。

```bash
sudo apt update && sudo apt upgrade -y
sudo apt autoremove -y
```

### 2.2 创建运维账号 (禁用 Root 直接登录)
永远不要使用 `root` 用户进行日常操作。

```bash
# 1. 创建新用户 (如: neat_ops)
sudo adduser neat_ops

# 2. 赋予 sudo 权限
sudo usermod -aG sudo neat_ops

# 3. 切换到新用户验证
su - neat_ops
```

### 2.3 配置 SSH 安全 (关键)
SSH 是服务器的大门，必须严防死守。

**步骤 1：配置 SSH 密钥登录**
（建议在本地机器生成公钥 `ssh-keygen -t ed25519`，然后上传）

```bash
# 在服务器上 (neat_ops 用户)
mkdir -p ~/.ssh
chmod 700 ~/.ssh
nano ~/.ssh/authorized_keys
# [粘贴你的公钥内容]
chmod 600 ~/.ssh/authorized_keys
```

**步骤 2：修改 SSH 配置文件**
编辑 `/etc/ssh/sshd_config`：

```bash
sudo nano /etc/ssh/sshd_config
```

修改以下配置项：
```ini
# 禁用 Root 登录
PermitRootLogin no

# 禁用密码登录 (仅允许密钥)
PasswordAuthentication no

# 建议修改默认端口 (可选，如改为 2222，需同步防火墙)
# Port 2222

# 仅允许特定用户
AllowUsers neat_ops
```

**步骤 3：重启 SSH 服务**
```bash
sudo service ssh restart
```

## 3. 网络防火墙 (UFW)

Ubuntu 内置的 UFW (Uncomplicated Firewall) 足够满足大多数需求。原则：**默认拒绝所有入站，仅开放必要端口**。

```bash
# 1. 设置默认策略
sudo ufw default deny incoming
sudo ufw default allow outgoing

# 2. 开放 SSH 端口 (如果是默认22)
sudo ufw allow 22/tcp
# 如果修改了 SSH 端口 (如 2222)
# sudo ufw allow 2222/tcp

# 3. 开放 Web 服务端口
sudo ufw allow 80/tcp
sudo ufw allow 443/tcp

# 4. 启用防火墙
sudo ufw enable

# 5. 查看状态
sudo ufw status verbose
```

**注意**：如果你使用 Docker，Docker 可能会绕过 UFW 直接修改 iptables。对于暴露端口（如 8080），建议在 `docker-compose.yml` 中显式绑定到 `127.0.0.1:8080`，然后通过 Nginx 反代，而不是直接暴露 `0.0.0.0:8080`。

## 4. 入侵防御 (Fail2Ban)

Fail2Ban 监控日志文件，自动封禁多次认证失败的 IP。

```bash
# 1. 安装
sudo apt install fail2ban -y

# 2. 复制配置文件 (不要直接修改 jail.conf)
sudo cp /etc/fail2ban/jail.conf /etc/fail2ban/jail.local

# 3. 编辑配置
sudo nano /etc/fail2ban/jail.local
```

**推荐配置示例**：
```ini
[sshd]
enabled = true
port    = ssh
filter  = sshd
logpath = /var/log/auth.log
maxretry = 3
bantime = 3600  # 封禁 1小时
findtime = 600  # 10分钟内失败3次即封禁
```

```bash
# 4. 重启服务
sudo systemctl restart fail2ban
sudo systemctl enable fail2ban
```

## 5. 常用服务安全建议

### 5.1 Docker 安全
*   **非 Root 运行容器**：尽量在 Dockerfile 中使用 `USER` 指令（如 .NET 8 镜像默认使用 `app` 用户）。
*   **网络隔离**：数据库容器（如 SQL Server）**不要**映射端口到宿主机（不要写 `ports: - "1433:1433"`），仅在 Docker Network 内部通过服务名访问。
*   **敏感信息**：不要将密码明文写入 `docker-compose.yml`，使用 `.env` 文件（并在 `.gitignore` 中排除）。

### 5.2 时间同步
确保服务器时间准确，这对日志审计和 Token 验证至关重要。

```bash
sudo timedatectl set-timezone Asia/Shanghai
sudo systemctl enable systemd-timesyncd
sudo systemctl start systemd-timesyncd
```

## 6. 定期维护清单

*   **每周**：检查 `sudo apt update` 是否有安全更新。
*   **每月**：检查 `/var/log/auth.log` 是否有异常登录尝试。
*   **每季度**：轮换 SSH 密钥（如果团队成员有变动）。

---
**执行完毕后验证**：
1.  尝试用 root 密码登录 -> 应失败。
2.  尝试用普通用户密码登录 -> 应失败。
3.  尝试用普通用户密钥登录 -> 应成功。
4.  访问未开放端口 -> 应超时或拒绝。
