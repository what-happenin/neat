---
title: Neat 更新发布手册
order: 20
lastUpdated: true
category: devops/deployment
tags: [neat, release, deploy, migration]
summary: "Neat 日常发版全流程：代码提交合并 main 打 tag → 有迁移先补生产库 → deploy-neat.ps1 一键发布 → 公网三端验证。v0.1.13/v0.1.14 实战沉淀。"
---

# Neat 更新发布手册

> **日常发版 = 改库 + 一键脚本**，不需要在服务器上手工操作；本文是 v0.1.13 / v0.1.14 生产发布的完整流程沉淀。
> 环境与脚本细节见 [Neat 项目部署指南](./Neat项目部署指南.md)，本手册只讲"发版动作序列"。

## 一、发布核心结论

| 步骤 | 是否需要 | 说明 |
| :-- | :-- | :-- |
| 更新代码（提交 / 合并 / 打 tag） | ✅ 必做 | 一键脚本部署的是 **origin/main**，代码不进库就不会被部署 |
| 更新数据库迁移 | ⚠️ 视情况 | 本版本有新增迁移才需要；`Program.cs` **不自动执行 EF 迁移** |
| 跑一键部署脚本 | ✅ 必做 | `deploy/scripts/deploy-neat.ps1`，一条命令完成全量发布 |
| 服务器手工操作 | ❌ 不要 | 差异已固化进仓库，脚本自动 `git reset --hard` + 重建容器 |

> **一句话**：代码提交到 main 并打 tag 后，大多数发布 `.\deploy\scripts\deploy-neat.ps1` 一条命令就够了；**唯一多出来的动作是"有数据库迁移时先补迁移"**。

## 二、发布前置（代码侧）

```bash
# 1. 确认当前分支与改动（工作区必须干净，脚本会中止）
git status
git branch --show-current     # dev 开发

# 2. 版本号：改 appsettings.json 的 App:Version（SSOT，唯一基准）
#    server/src/Web/appsettings.json -> "Version": "vX.Y.Z"

# 3. 更新 CHANGELOG.md 与文档站版本变更日志（clients/docs/changes/版本变更日志.md）补该版本条目

# 4. 提交并合并到 main、打 tag
git add -A
git commit -m "feat(xxx): 本次改动说明"
git push origin dev
git checkout main
git merge dev --no-ff -m "chore(release): merge dev into main for vX.Y.Z"
git tag -a vX.Y.Z -m "Release vX.Y.Z"
git push origin main
git push origin vX.Y.Z
```

> **版本号与 tag 必须对齐**（v0.1.12 教训：`App:Version` 停在 v0.1.11；v0.1.13 教训：文档站版本日志与 Unreleased 需要同步搬移）。

## 三、数据库迁移（有迁移才需要）

### 3.1 确认生产库已应用的迁移

```bash
# 服务器上查询生产库迁移历史（容器内 sqlcmd 执行）
# ⚠️ sqlcmd 在 /opt/mssql-tools18/bin/sqlcmd（2019 CU32 镜像），不是 /opt/mssql-tools/bin
ssh hongjy@192.168.1.200
cd /srv/app/neat && set -a && . ./.env && set +a
docker exec neat-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$DB_PASSWORD" \
  -d neat_prod -Q "SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId"
```

### 3.2 生成本地增量迁移 SQL

```bash
dotnet ef migrations script <上次已应用的MigrationId> <最新MigrationId> \
  --project server/src/DataAccess --startup-project server/src/Web \
  --context AppDbContext --no-build --output "$env:TEMP\migrate.sql"
```

> 可在仓库根执行；注意带上 `-i`（幂等）让脚本带 `IF NOT EXISTS` 守卫，重复执行不报错。

### 3.3 上传并容器内执行

```bash
scp "$env:TEMP\migrate.sql" hongjy@192.168.1.200:/tmp/
ssh hongjy@192.168.1.200
docker cp /tmp/migrate.sql neat-sqlserver:/tmp/
docker exec neat-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$DB_PASSWORD" \
  -d neat_prod -b -i /tmp/migrate.sql
```

> 执行后清理服务器上的临时 SQL（`rm /tmp/migrate.sql`），不留敏感痕迹。
> ⚠️ **坑**：脚本含 filtered index（如唯一索引的 `WHERE ... IS NOT NULL`）时，必须给 SQL 开头加 `SET QUOTED_IDENTIFIER ON;`，否则报 `Msg 1934 (QUOTED_IDENTIFIER)`。

## 四、一键部署

```powershell
# 仓库根执行；默认 Prod、全量（网关 + API）
.\deploy\scripts\deploy-neat.ps1
# 可选：Frontend 仅前端 / Backend 仅后端 / -Env Test 测试机
```

脚本行为（无需服务器手工操作）：

1. 校验工作区干净 → 推送当前分支；
2. SSH 到服务器 `git reset --hard origin/<当前分支>`（服务器本地改动会被丢弃，差异已固化进仓库所以安全）；
3. `docker compose up -d --build` 重建容器（含前后端 + 文档站）；
4. 轮询等待目标容器 running 且 healthy（最多 120 秒）。

## 五、发布后验证

```powershell
# 公网三端可达（neatu.cn / 返回 301 跳 docs 属正常）
curl.exe -s -o NUL -w "site= %{http_code}`n" https://neatu.cn
curl.exe -s -o NUL -w "docs= %{http_code}`n" https://neatu.cn/docs/
curl.exe -s -o NUL -w "admin= %{http_code}`n" https://admin.neatu.cn/

# 容器健康
ssh hongjy@192.168.1.200 "docker ps --format '{{.Names}} {{.Status}}' | grep neat"

# 应用版本号确认
ssh hongjy@192.168.1.200 "docker exec neat-api grep -o '\"Version\": *\"[^\"]*\"' appsettings.json"
```

> 若本次新增了内置任务 / 种子数据，可在启动日志确认（`docker logs neat-api --since 5m | grep 种子`），例如周期任务"首次种子导入完成 / 调度注册完成"。

## 六、历史实战经验（勿回退）

- **生产数据库端口**：`docker-compose.yml` 映射 `14333->1433`（内网部署，开发机可直连；密码记录在私有 `neat-secrets.md`，不入库）。
- **测试 overlay** 不再重复映射 sqlserver 端口（主编排已提供 `14333`，避免冲突）。
- **域名**：脚本输出 neatu.cn / admin.neatu.cn（旧域名 neat.hongjy.cn 已退役）。
- **v0.1.14（2026-12）**：迁移含 5 项（PositionId / PositionCode 唯一索引 / Dict / CodeGen / SysRecurringJob），前置执行成功；周期任务种子由 API 启动时自动导入 3 条，无需手工 SQL。

## 一句话总结

日常发版：代码提交合并 main 打 tag →（有迁移就补 SQL）→ 跑 `deploy-neat.ps1` → 公网三端验证，全程不需要上服务器。