#######################################################################
# 后端 API 镜像构建脚本（多阶段）                                       #
# 目标：把 Server/API 项目编译、发布并封装成轻量级运行时镜像。           #
# 使用方式：在仓库根运行 `docker compose build api` 即可触发。           #
#######################################################################

############################
# 1️⃣  构建阶段（编译、发布）
############################
# 使用官方 .NET 10 SDK 镜像：体积较大，但包含编译所需的完整工具链
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# 切换到工作目录 /src（标准习惯，随意但需与下文 COPY 路径一致）
WORKDIR /src

# `COPY . .` 直接把**仓库根**的所有源码复制进镜像；
# 如果仓库比较大可结合 .dockerignore 排除 node_modules、dist、.git 等冗余目录。

# --- 优化开始：分层缓存 NuGet 还原 ---
# 1. 先复制 csproj (及相关配置文件)，保持目录结构
#    项目使用中央包管理（Directory.Packages.props），csproj 的 PackageReference 不含版本号，
#    必须在 restore 前把该文件放进镜像，否则 dotnet restore 报 NU1015 找不到版本。
#    Directory.Build.props / global.json 一并带上，保证 restore 环境与本地一致。
COPY server/Directory.Packages.props server/
COPY server/Directory.Build.props server/
COPY server/global.json server/
COPY server/src/Web/Web.csproj server/src/Web/
COPY server/src/Domain/Domain.csproj server/src/Domain/
COPY server/src/DataAccess/DataAccess.csproj server/src/DataAccess/
COPY server/src/Contracts/Contracts.csproj server/src/Contracts/
COPY server/src/Core/Core.csproj server/src/Core/
COPY server/src/Services/Services.csproj server/src/Services/

# 2. 还原依赖 (此时只有 csproj 变动才会触发重新下载)
RUN dotnet restore server/src/Web/Web.csproj

# 3. 复制剩余源码
COPY . .
# --- 优化结束 ---

# dotnet restore：还原 NuGet 依赖
# dotnet publish：编译并发布 Release 版本到 /app/publish
#   --no-restore 代表跳过再次 restore，提高速度
RUN dotnet publish server/src/Web/Web.csproj -c Release -o /app/publish --no-restore

############################
# 2️⃣  运行阶段（精简运行时）
############################
# 仅包含 ASP.NET Core 运行时的官方镜像，体积更小
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# ---- 切换阿里云源 + 安装极简字体 + curl ----
# 注意：.NET 10 运行时基础镜像已由 Debian 切换为 Ubuntu 24.04(noble)，
#       apt 源位于 /etc/apt/sources.list.d/ubuntu.sources（deb822），不再是 debian.sources，
#       故此处遍历常见源文件逐一替换，文件缺失即跳过，避免因路径不存在而构建失败。
# curl 用于容器 HEALTHCHECK 探测 /health/live（aspnet 运行时镜像默认不带 curl）
RUN set -eux; \
    for f in /etc/apt/sources.list.d/ubuntu.sources /etc/apt/sources.list.d/debian.sources /etc/apt/sources.list; do \
        [ -f "$f" ] || continue; \
        sed -i 's|deb.debian.org|mirrors.aliyun.com|g; s|security.debian.org|mirrors.aliyun.com|g; s|archive.ubuntu.com|mirrors.aliyun.com|g; s|security.ubuntu.com|mirrors.aliyun.com|g' "$f"; \
    done; \
    apt-get update; \
    apt-get install -y --no-install-recommends curl fonts-dejavu-core fontconfig; \
    rm -rf /var/lib/apt/lists/*

# （已改用 NoDependencies 版 Skia，无需再装 libSkiaSharp 依赖）

# 工作目录 /app —— 与发布输出保持一致
WORKDIR /app

# 复制上一阶段 publish 产物到当前镜像
COPY --from=build /app/publish .

# 环境变量：
#   ASPNETCORE_URLS         监听 0.0.0.0:5000
#   ASPNETCORE_ENVIRONMENT  生产环境
#   TZ                      时区，保持与宿主一致
ENV ASPNETCORE_URLS=http://0.0.0.0:5000 \
    ASPNETCORE_ENVIRONMENT=Production \
    TZ=Asia/Shanghai

# 暴露端口 5000（仅声明，真正映射在 docker-compose 中完成）
EXPOSE 5000

# 容器启动时执行：dotnet API.dll
# (注意名称需与项目输出 DLL 一致，如 API.csproj -> API.dll)
ENTRYPOINT ["dotnet", "Web.dll"]
