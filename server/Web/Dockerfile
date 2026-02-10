#######################################################################
# 后端 API 镜像构建脚本（多阶段）                                       #
# 目标：把 Server/API 项目编译、发布并封装成轻量级运行时镜像。           #
# 使用方式：在仓库根运行 `docker compose build api` 即可触发。           #
#######################################################################

############################
# 1️⃣  构建阶段（编译、发布）
############################
# 使用官方 .NET 8 SDK 镜像：体积较大，但包含编译所需的完整工具链
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# 切换到工作目录 /src（标准习惯，随意但需与下文 COPY 路径一致）
WORKDIR /src

# `COPY . .` 直接把**仓库根**的所有源码复制进镜像；
# 如果仓库比较大可结合 .dockerignore 排除 node_modules、dist、.git 等冗余目录。
COPY . .

# dotnet restore：还原 NuGet 依赖
# dotnet publish：编译并发布 Release 版本到 /app/publish
#   --no-restore 代表跳过再次 restore，提高速度
RUN dotnet restore server/Web/Web.csproj \
 && dotnet publish server/Web/Web.csproj -c Release -o /app/publish --no-restore

############################
# 2️⃣  运行阶段（精简运行时）
############################
# 仅包含 ASP.NET Core 运行时的官方镜像，体积更小
FROM mcr.microsoft.com/dotnet/aspnet:8.0

# ---- 切换阿里云源 + 安装极简字体 ----
# 注意：两个 sed 替换放在同一对单引号内，避免 “unterminated regex” 报错
RUN sed -i 's|deb.debian.org|mirrors.aliyun.com|g;s|security.debian.org|mirrors.aliyun.com|g' \
       /etc/apt/sources.list.d/debian.sources \
    && apt-get update \
    && apt-get install -y --no-install-recommends fonts-dejavu-core fontconfig \
    && rm -rf /var/lib/apt/lists/*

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
