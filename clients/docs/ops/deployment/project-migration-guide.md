---
title: 服务器项目迁移与重命名指南
order: 50
lastUpdated: true
---

# 服务器项目迁移与重命名指南 (DataOrg -> Neat)

> **适用场景**: 将服务器上旧的 `dataorg` 项目完全替换为新的 `neat` 项目。
> **前置条件**:
>
> 1. 服务器已安装 Docker 和 Docker Compose。
> 2. 确认旧项目 `dataorg` 数据可以删除（或已做好备份）。
> 3. 拥有服务器 `sudo` 权限。

---

> 本质是停止和删除旧项目的容器、网络，确保端口不冲突。然后重新部署一遍。详细部署步骤请参考 [Ubuntu 自动化部署](./ubuntu-auto-deployment.md)。适用于服务器部署了一个项目，但是名字不喜欢，想换一个名字的情况。

## 1. 停止并清理旧服务

在开始新部署之前，我们需要彻底清理旧的 `dataorg` 服务，防止端口冲突和资源占用。

### 1.1 停止旧服务

登录服务器，进入旧项目目录：

```bash
# 假设旧项目在 ~/dataorg
cd ~/dataorg

# 停止并删除容器、网络
# -v 参数会同时删除数据卷（既然你确认数据可删，加上这个更干净）
docker compose down -v
```

### 1.2 验证清理结果

执行以下命令，确认没有 `dataorg` 开头的容器在运行：

```bash
docker compose ps
# 或者
docker ps -a | grep dataorg
```

如果没有任何输出，说明清理干净了。

### 1.3 备份并移除旧代码 (可选)

为了不混淆，建议把旧目录改名备份，或者直接删除。

```bash
cd ~
# 方案 A：备份（推荐，给自己留条后路）
mv dataorg dataorg_backup_20260110

# 方案 B：直接删除（慎用）
# rm -rf dataorg
```

---

## 2. 部署新项目 (Neat)

现在我们将从 Gitee 拉取全新的 `neat` 代码并启动。

### 2.1 拉取代码

```bash
cd ~
# 克隆新仓库到 neat 目录
git clone https://gitee.com/allenhong/neat.git neat

# 进入新目录
cd neat
```

### 2.2 检查配置 (关键步骤)

在启动前，请务必快速检查一下配置，确保端口没有变动。

1. **查看端口映射**:

    ```bash
    cat docker-compose.yml
    ```

    * 重点看 `ports` 部分。
    * 预期：数据库与前端网关的端口映射**默认被注释掉**（数据库 `14333:1433`、网关 `18080:80`/`18081:81`），仅容器网络内互通；确需对外暴露时再取消注释。
    * Seq 面板固定绑定 `127.0.0.1`，不对外暴露。

2. **设置数据目录权限 (重要)**:
    由于 SQL Server 容器内部使用非 root 用户 (UID 10001) 运行，如果宿主机挂载目录的权限不正确，会导致数据库无法启动或无法写入数据。

    ```bash
    # 1) 确保日志与数据目录存在
    mkdir -p deploy/logs/nginx deploy/data/mssql

    # 2) 赋予当前用户写权限（方便后续操作）
    chmod -R u+rwX deploy

    # 3) 核心步骤：把 mssql 数据目录的所有权交给容器内的 mssql 用户 (UID 10001)
    # 如果不执行这一步，容器启动时会报 "Access Denied" errors
    sudo chown -R 10001:0 ./deploy/data/mssql
    sudo chmod -R 770      ./deploy/data/mssql
    ```

3. **赋予脚本执行权限**:

    ```bash
    chmod +x deploy/scripts/update_app.sh
    ```

### 2.3 启动服务

我们直接使用项目自带的一键更新/启动脚本，它会自动处理构建和启动。

```bash
./deploy/scripts/update_app.sh
```

**脚本执行过程**:

1. 自动 `git pull` 确保代码最新。
2. 自动构建 `neat-api` 和 `neat-gateway` 镜像。
3. 自动启动所有容器 (`neat-api`, `neat-gateway`, `neat-sqlserver`)。
4. 自动清理旧的中间镜像。

---

## 3. 验证部署

### 3.1 检查容器状态

```bash
docker compose ps
```

**预期输出**:
你应该能看到以下服务（名字前缀变成了 `neat`，而不是 `dataorg`）：

* `neat-api`      (Up)
* `neat-gateway`  (Up)
* `neat-sqlserver`(Up, healthy)

### 3.2 检查日志

如果有报错，先看日志：

```bash
# 查看所有日志
docker compose logs -f --tail=100

# 只看后端日志
docker compose logs -f neat-api
```

### 3.3 访问测试

* **Web 端**: `http://192.168.233.129:18080`
* **Admin 端**: `http://192.168.233.129:18081`

---

## 4. 常用维护命令速查

以后更新代码或维护，请认准 `neat` 目录。

| 操作 | 命令 |
| :--- | :--- |
| **一键更新代码并重启** | `./deploy/scripts/update_app.sh` |
| **查看服务状态** | `docker compose ps` |
| **停止服务** | `docker compose stop` |
| **重启服务** | `docker compose restart` |
| **查看实时日志** | `docker compose logs -f` |

---

## 5. 故障排查 (FAQ)

### Q: 启动时提示端口被占用 (Address already in use)？

**A**: 说明旧的 `dataorg` 容器没删干净，或者有其他服务占用了 18080/18081 端口。

* 检查占用：`sudo netstat -tulpn | grep 18080`
* 强制清理旧容器：`docker rm -f $(docker ps -aq)` (注意：这会删除服务器上**所有**容器，慎用！)

### Q: 数据库连接失败？

**A**:

1. 检查 `neat-sqlserver` 容器是否状态为 `healthy`。
2. 新项目可能修改了数据库密码或连接字符串，请检查 `server/API/appsettings.json` 和 `docker-compose.yml` 中的环境变量是否一致。
