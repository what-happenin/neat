# 服务器磁盘清理与 Docker 维护指南

本文档提供 Ubuntu 服务器磁盘空间清理、Docker 资源管理以及旧项目（如 edua）清理的操作指南。

## 1. 磁盘空间分析

在执行清理前，首先确认哪些目录占用了大量空间。

### 1.1 查看整体磁盘使用率
```bash
df -h
```
关注 `Mounted on` 为 `/` 的行，查看 `Use%`。

### 1.2 查找大文件/目录
从根目录开始查找占用最大的文件夹（通常是 `/var` 或 `/home`）：
```bash
# 查看根目录下各一级目录大小
sudo du -sh /* 2>/dev/null | sort -rh | head -n 10

# 深入查看 /var 目录（Docker 数据通常在此）
sudo du -sh /var/* 2>/dev/null | sort -rh | head -n 10
```

---

## 2. Docker 资源清理 (最常见原因)

Docker 的镜像、容器、卷和构建缓存往往是磁盘占用的主要来源。

### 2.1 自动清理 (推荐)
清理所有**未使用**的容器、网络、镜像（无标签的悬空镜像）和构建缓存：
```bash
docker system prune
```
*系统会提示确认，输入 `y` 继续。*

### 2.2 深度清理 (慎用)
如果空间依然不足，可以清理所有**未被运行中容器使用**的镜像：
```bash
docker system prune -a
```
**注意**：这会删除所有停止的容器和未使用的镜像，下次启动服务时需要重新拉取/构建镜像。

### 2.3 查看 Docker 空间占用
```bash
docker system df
```

### 2.4 清理 Docker 日志
容器运行久了日志文件会很大。
```bash
# 查看大日志文件
sudo find /var/lib/docker/containers/ -name "*-json.log" -type f -size +100M -exec ls -lh {} \;

# 清空日志（不重启容器）
sudo sh -c 'truncate -s 0 /var/lib/docker/containers/*/*-json.log'
```

---

## 3. 清理旧项目 (Edua)

如果你确定不再需要旧的 Edua 容器和镜像，可以手动删除。

### 3.1 停止并删除容器
```bash
# 查找名字包含 edua 的容器
docker ps -a | grep edua

# 停止并删除（替换 container_name_or_id 为实际名称或ID）
# 例如：
docker stop edua-web edua-api edua-sqlserver
docker rm edua-web edua-api edua-sqlserver
```

### 3.2 删除相关镜像
```bash
# 查找相关镜像
docker images | grep edua

# 删除镜像
docker rmi <image_id>
```

### 3.3 删除未使用的数据卷
**警告**：这将永久删除数据库数据，请确保已备份！
```bash
docker volume ls | grep edua
docker volume rm <volume_name>
```

---

## 4. Ubuntu 系统清理

### 4.1 清理 Apt 缓存
清理已下载的安装包文件：
```bash
sudo apt-get clean
```

### 4.2 移除不再需要的依赖包
清理孤立的软件包：
```bash
sudo apt-get autoremove
```

### 4.3 清理 Systemd 日志
如果是 `systemd-journal` 占用过大：
```bash
# 查看日志占用
journalctl --disk-usage

# 只保留最近 1GB 的日志
sudo journalctl --vacuum-size=1G

# 或者只保留最近 2 天的日志
sudo journalctl --vacuum-time=2d
```

---

## 5. 定期维护建议

1.  **设置 Docker 日志轮转**：
    在 `/etc/docker/daemon.json` 中配置日志大小限制，防止无限增长：
    ```json
    {
      "log-driver": "json-file",
      "log-opts": {
        "max-size": "100m",
        "max-file": "3"
      }
    }
    ```
    *修改后需重启 Docker: `sudo systemctl restart docker`*

2.  **定期检查**：
    建议每月运行一次 `docker system prune`。
