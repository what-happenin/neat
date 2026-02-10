# ==========================================
# 阶段 1: 构建环境
# ==========================================
FROM node:20-slim as builder
WORKDIR /app

# 通过 corepack 安装 pnpm (推荐用于 Node 16+)
RUN corepack enable && corepack prepare pnpm@latest --activate
RUN pnpm config set registry https://registry.npmmirror.com

# 复制工作区配置
COPY .npmrc pnpm-workspace.yaml package.json ./

# 复制 packages/shared (依赖)
COPY packages/shared/package.json ./packages/shared/
COPY packages/shared/ ./packages/shared/

# 复制客户端 (Admin & Web)
COPY clients/admin/package.json ./clients/admin/
COPY clients/admin/ ./clients/admin/

COPY clients/web/package.json ./clients/web/
COPY clients/web/ ./clients/web/

# 复制客户端 (Docs)
COPY clients/docs/package.json ./clients/docs/
COPY clients/docs/ ./clients/docs/

# 删除 package-lock.json 以避免 registry.npmjs.org 锁定问题
RUN find . -name "package-lock.json" -delete

# 安装依赖 (递归安装工作区依赖)
# 注意: 不强制使用 lockfile，因为 pnpm-lock.yaml 可能缺失
RUN pnpm install

# 构建 Admin (Vue3)
WORKDIR /app/clients/admin
RUN pnpm run build

# 构建 Web (Nuxt3)
WORKDIR /app/clients/web
RUN pnpm run generate

# 构建 Docs (VitePress)
WORKDIR /app/clients/docs
RUN pnpm run build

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
# Web -> /html/web (Nuxt output)
COPY --from=builder /app/clients/web/.output/public /usr/share/nginx/html/web
# Docs -> /html/docs (VitePress dist)
COPY --from=builder /app/clients/docs/.vitepress/dist /usr/share/nginx/html/docs

# 复制 Nginx 配置
COPY deploy/nginx/nginx.conf /etc/nginx/nginx.conf
COPY deploy/nginx/conf.d/ /etc/nginx/conf.d/

# 暴露端口 (80: Web, 81: Admin)
EXPOSE 80 81

CMD ["nginx", "-g", "daemon off;"]
