# ==========================================
# Stage 1: Build Environment
# ==========================================
FROM node:20-slim as builder
WORKDIR /app

# Install pnpm via corepack (recommended for Node 16+)
RUN corepack enable && corepack prepare pnpm@latest --activate
RUN pnpm config set registry https://registry.npmmirror.com

# Copy workspace configs
COPY .npmrc pnpm-workspace.yaml package.json ./

# Copy packages/shared (dependency)
COPY packages/shared/package.json ./packages/shared/
COPY packages/shared/ ./packages/shared/

# Copy clients (Admin & Web)
COPY clients/admin/package.json ./clients/admin/
COPY clients/admin/ ./clients/admin/

COPY clients/web/package.json ./clients/web/
COPY clients/web/ ./clients/web/

# Remove package-lock.json to avoid registry.npmjs.org lock
RUN find . -name "package-lock.json" -delete

# Install dependencies (recursively for workspace)
# Note: No lockfile enforced since pnpm-lock.yaml might be missing
RUN pnpm install

# Build Admin (Vue3)
WORKDIR /app/clients/admin
RUN pnpm run build

# Build Web (Nuxt3)
WORKDIR /app/clients/web
RUN pnpm run generate

# ==========================================
# Stage 2: Nginx Runtime
# ==========================================
FROM nginx:1.25-alpine

# Set Timezone
RUN apk add --no-cache tzdata && \
    cp /usr/share/zoneinfo/Asia/Shanghai /etc/localtime && \
    echo "Asia/Shanghai" > /etc/timezone

# Copy artifacts from builder
# Admin -> /html/admin (Vue dist)
COPY --from=builder /app/clients/admin/dist /usr/share/nginx/html/admin
# Web -> /html/web (Nuxt output)
COPY --from=builder /app/clients/web/.output/public /usr/share/nginx/html/web

# Expose ports
EXPOSE 80
