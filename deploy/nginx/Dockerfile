# ==========================================
# Stage 1: 构建管理端 (Admin - Vue3)
# ==========================================
FROM node:18-alpine as admin-build
WORKDIR /app
# 复制 package.json 和 package-lock.json (如果有)
COPY clients/admin/package*.json ./
# 使用国内源安装依赖
RUN npm ci --registry=https://registry.npmmirror.com

# 复制源代码
COPY clients/admin/ .
# 执行构建 (输出到 dist)
RUN npm run build

# ==========================================
# Stage 2: 构建用户端 (Web - Nuxt3)
# ==========================================
FROM node:18-alpine as web-build
WORKDIR /app
COPY clients/web/package*.json ./
RUN npm ci --registry=https://registry.npmmirror.com

COPY clients/web/ .
# 生成静态站点 (输出到 .output/public)
RUN npm run generate

# ==========================================
# Stage 3: 最终 Nginx 运行时
# ==========================================
FROM nginx:1.25-alpine

# 设置时区为上海
RUN apk add --no-cache tzdata && \
    cp /usr/share/zoneinfo/Asia/Shanghai /etc/localtime && \
    echo "Asia/Shanghai" > /etc/timezone

# 复制构建产物
# 1. 管理端 -> /html/admin
COPY --from=admin-build /app/dist /usr/share/nginx/html/admin
# 2. 用户端 -> /html/web
COPY --from=web-build /app/.output/public /usr/share/nginx/html/web

# 暴露端口
EXPOSE 80
