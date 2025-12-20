# EDUA API Dockerfile（.NET 8，多阶段构建）
# 用途：构建并运行 Server/API 项目，供 edua-nginx 反代

# ========== 构建阶段 ==========
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 将整个仓库拷入镜像（简化，不做 csproj 逐层缓存优化）
COPY . .

# 还原与发布指定项目（Server/API/API.csproj）
RUN dotnet restore Server/API/API.csproj \
    && dotnet publish Server/API/API.csproj -c Release -o /app/publish --no-restore

# ========== 运行阶段 ==========
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# 复制发布输出
COPY --from=build /app/publish .

# 基本运行环境（监听 0.0.0.0:5000，生产环境，时区）
ENV ASPNETCORE_URLS=http://0.0.0.0:5000 \
    ASPNETCORE_ENVIRONMENT=Production \
    TZ=Asia/Shanghai

# 容器内暴露端口（供 nginx 反代）
EXPOSE 5000

# 入口：根据项目名，发布输出为 API.dll（对应 API.csproj）
ENTRYPOINT ["dotnet", "API.dll"]

