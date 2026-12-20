#!/usr/bin/env bash
# update-db 远程模板：执行幂等迁移 SQL（密码读服务器 .env，不外显）
# 占位符由 update-db.ps1 替换：{REMOTE_PATH} 项目目录、{SQL_NAME} sql 文件名
set -e
cd {REMOTE_PATH}
DB_PASSWORD=$(grep -E '^DB_PASSWORD=' .env | head -1 | cut -d= -f2- | tr -d '\r"')
DB_NAME=$(grep -E '^DB_NAME=' .env | head -1 | cut -d= -f2- | tr -d '\r"')
[ -z "$DB_NAME" ] && DB_NAME="neat"
docker cp /tmp/{SQL_NAME} neat-sqlserver:/tmp/ && \
docker exec neat-sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$DB_PASSWORD" -d "$DB_NAME" -b -i /tmp/{SQL_NAME}