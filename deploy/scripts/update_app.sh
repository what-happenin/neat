#!/bin/bash

# ==============================================================================
# 项目一键更新脚本 —— 【在服务器本机运行】
#
# 定位：本脚本是「服务器侧」的更新入口，与同目录的 deploy-neat.ps1 成对使用：
#   - deploy-neat.ps1（开发机）：本地推送后 SSH 到服务器强制同步并重建容器；
#   - 本脚本（服务器）：在服务器上直接 git pull + compose up，无需开发机介入。
#
# 功能：拉取最新代码 -> 重新构建镜像 -> 重启服务 -> 清理旧镜像
# 用法：chmod +x deploy/scripts/update_app.sh && ./deploy/scripts/update_app.sh
# 作者：WhatHappenin
# 日期：20260103
# ==============================================================================

# 设置错误时立即退出
set -e

# 定义日志前缀
LOG_PREFIX="[INFO]"
ERR_PREFIX="[ERROR]"

# 颜色定义
GREEN='\033[0;32m'
RED='\033[0;31m'
NC='\033[0m' # No Color

function log_info() {
    echo -e "${GREEN}${LOG_PREFIX} $1${NC}"
}

function log_error() {
    echo -e "${RED}${ERR_PREFIX} $1${NC}"
}

# 1. 进入项目根目录 (假设脚本在 deploy/scripts/ 下，需回退两级)
# 获取脚本所在目录的绝对路径
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
PROJECT_ROOT="$(dirname "$(dirname "$SCRIPT_DIR")")"

cd "$PROJECT_ROOT"
log_info "进入项目根目录: $PROJECT_ROOT"

# 2. 拉取最新代码
log_info "1. 正在拉取最新代码 (git pull)..."
if git pull; then
    log_info "代码拉取成功。"
else
    log_error "代码拉取失败，请检查网络或 Git 状态。"
    exit 1
fi

# 显示当前分支和版本信息，便于排查
log_info "当前分支与版本："
git branch --show-current
git log -1 --format="%h - %s (%cd)"

# 3. 重新构建并重启服务
# --build: 强制构建镜像
# -d: 后台运行
# --remove-orphans: 移除未在 compose 文件中定义的容器
log_info "2. 正在重新构建并重启服务..."
if docker compose up -d --build --remove-orphans; then
    log_info "服务启动成功！"
else
    log_error "服务启动失败，请检查 Docker 日志。"
    exit 1
fi

# 4. 清理悬空镜像 (Dangling images)
# 仅清理未被使用的构建缓存镜像，避免磁盘占满
log_info "3. 清理旧镜像..."
docker image prune -f

log_info "=== 更新完成！ ==="
log_info "你可以使用 'docker compose logs -f' 查看实时日志。"
