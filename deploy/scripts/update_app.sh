#!/bin/bash
# =================================================================
# DataORG 项目一键更新脚本
# 功能：拉取最新代码 -> 重新构建镜像 -> 重启服务 -> 清理垃圾
# 用法：chmod +x update_app.sh && ./update_app.sh
# =================================================================

set -e  # 遇到错误立即退出

# 输出带颜色的日志函数
log_info() {
    echo -e "\033[32m[INFO] $1\033[0m"
}

log_error() {
    echo -e "\033[31m[ERROR] $1\033[0m"
}

# 1. 拉取最新代码
log_info "1. 正在拉取最新代码 (git pull)..."
git pull || { log_error "代码拉取失败，请检查网络或 git 状态"; exit 1; }

# 显示当前分支和版本信息，便于排查
log_info "当前分支与版本："
git branch --show-current
git log -1 --format="%h - %s (%cd)"

# 2. 重新构建并启动服务
# --build: 强制重新构建镜像 (确保包含最新代码)
# -d: 后台运行
# --remove-orphans: 清理 docker-compose.yml 中已删除的服务容器
log_info "2. 正在重新构建并重启服务..."
docker compose up -d --build --remove-orphans

# 3. 检查服务状态
log_info "3. 检查服务运行状态..."
docker compose ps

# 4. 清理旧镜像
# 这里的 prune 会删除所有未被容器使用的悬空镜像 (dangling images)
# 通常是构建新镜像后剩下的旧版本镜像
log_info "4. 清理无用的旧镜像..."
docker image prune -f

log_info "更新完成！"
