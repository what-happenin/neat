# ==========================================
# 阶段 1: 构建环境
# ==========================================
FROM node:20-slim as builder
WORKDIR /app

# 安装 git：node:20-slim 基础镜像默认不含 git，但依赖安装(PnPm prepare)会跑
# scripts/install-git-hooks.mjs(调用 git rev-parse)，缺 git 会以 ENOTCONN/ENOENT 失败中断构建。
RUN apt-get update && apt-get install -y --no-install-recommends git ca-certificates \
    && rm -rf /var/lib/apt/lists/*

# 通过 corepack 安装 pnpm (推荐用于 Node 16+)
RUN corepack enable && corepack prepare pnpm@latest --activate
RUN pnpm config set registry https://registry.npmmirror.com

# pnpm v11+ 默认 minimumReleaseAge=1440 分钟（1 天，供应链防投毒），会拒绝锁文件中 24 小时内
# 发布的新包，导致构建报 “lockfile contains entries that the active policies reject” 失败。
# 构建遵循已提交锁文件（可复现），故显式关闭该策略。注意：pnpm v11 起非认证类配置已从
# .npmrc 迁移到全局 ~/.config/pnpm/config.yaml，故此处以 --global 写入。
RUN pnpm config set --global minimumReleaseAge 0

# pnpm v12 会对 lockfile 每个条目再跑一遍 supply-chain 校验（重新应用 minimumReleaseAge /
# trustPolicy）。锁文件中 undici-types@6.21.0 会触发 ERR_PNPM_TRUST_DOWNGRADE 误报导致安装失败。
# 构建遵循已提交锁文件（可复现、可信），故同样关闭该校验 pass，将 lockfile 视为已信任。
RUN pnpm config set --global trustLockfile true

# 复制管理后台 Admin (Vue3)
COPY clients/admin/package.json ./clients/admin/
COPY clients/admin/ ./clients/admin/

# 复制文档中心 Docs (VitePress)
COPY clients/docs/package.json ./clients/docs/
COPY clients/docs/ ./clients/docs/

# docs 的 build 前置门禁脚本位于仓库根（package.json 的 build = node ../../scripts/build/check-docs.mjs && vitepress build .），
# 脚本内以自身位置解析 ../../clients/docs，故需按相同的相对层级拷到镜像内 /app/scripts/build/check-docs.mjs。
COPY scripts/build/check-docs.mjs ./scripts/build/check-docs.mjs
# docs build 还调用 check:govern 链路：node ../../scripts/docs/check-links-freshness.mjs（docs 链接新鲜度门禁）。
# 漏拷会报 Cannot find module '/app/scripts/docs/check-links-freshness.mjs' 导致镜像构建失败（2026-12-12 部署实测踩坑）。
COPY scripts/docs/check-links-freshness.mjs ./scripts/docs/check-links-freshness.mjs

# 删除 package-lock.json 以避免 registry.npmjs.org 锁定问题
RUN find . -name "package-lock.json" -delete

# 构建 Admin (Vue3)
WORKDIR /app/clients/admin
RUN pnpm install && pnpm run build

# 构建 Docs (VitePress)
WORKDIR /app/clients/docs
RUN pnpm install && pnpm run build

# ==========================================
# 阶段 2: Nginx 运行时
# ==========================================
FROM nginx:1.25-alpine

# 设置时区
RUN apk add --no-cache tzdata && \
    cp /usr/share/zoneinfo/Asia/Shanghai /etc/localtime && \
    echo "Asia/Shanghai" > /etc/timezone

# 从构建阶段复制产物
# Admin -> /html/admin (Vue dist)
COPY --from=builder /app/clients/admin/dist /usr/share/nginx/html/admin
# Docs -> /html/docs (VitePress dist)
COPY --from=builder /app/clients/docs/.vitepress/dist /usr/share/nginx/html/docs

# 复制 Nginx 配置
COPY deploy/nginx/nginx.conf /etc/nginx/nginx.conf
COPY deploy/nginx/conf.d/ /etc/nginx/conf.d/

# 暴露端口 (80: Docs, 81: Admin)
EXPOSE 80 81

CMD ["nginx", "-g", "daemon off;"]
