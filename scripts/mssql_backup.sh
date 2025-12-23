#!/bin/bash
# ==================================================================================
# SQL Server (in Docker) 数据库自动备份脚本
#
# 功能:
# 1. 对指定的数据库执行完整备份。
# 2. 备份文件以 "数据库名_日期_时间.bak" 格式命名。
# 3. 将备份文件存储在宿主机的指定目录中。
# 4. 自动删除指定天数之前的旧备份文件。
# 5. 记录详细的备份日志。
#
# 使用方法:
# 1. 根据您的环境修改下面的 "可配置参数" 部分。
# 2. 确保备份目录 (BACKUP_DIR) 存在且有写入权限。
# 3. 赋予脚本执行权限: chmod +x scripts/mssql_backup.sh
# 4. 手动执行测试: ./scripts/mssql_backup.sh
# 5. 添加到 cron 定时任务中，实现每日自动备份。
#    例如，每天凌晨2点执行:
#    0 2 * * * /home/honjgy/edua/scripts/mssql_backup.sh >> /home/honjgy/edua/deploy/logs/sql_backup.log 2>&1
#
# ==================================================================================

# --- 可配置参数 ---

# 数据库容器的名称 (来自 docker-compose.yml)
CONTAINER_NAME="edua-sqlserver"

# 需要备份的数据库名称
DB_NAME="EUDA" # !!! 请务必修改为您的实际数据库名 !!!

# 备份文件在宿主机上的存储目录
# 建议与 docker-compose.yml 中的数据卷目录放在一起，方便管理
BACKUP_DIR="./deploy/data/mssql_backups"

# SQL Server 的 sa 用户密码 (来自 docker-compose.yml)
SA_PASSWORD="Edua!234"

# 备份文件保留天数 (例如，3 表示保留今天、昨天、前天的备份)
RETENTION_DAYS=3

# --- 脚本主体 (通常无需修改) ---

# 获取当前日期和时间，用于文件名和日志
TIMESTAMP=$(date +"%Y%m%d_%H%M%S")
LOG_PREFIX="[$(date +"%Y-%m-%d %H:%M:%S")]"

echo "${LOG_PREFIX} --- 开始执行数据库备份任务 ---"

# 1. 检查并创建备份目录
if [ ! -d "${BACKUP_DIR}" ]; then
  echo "${LOG_PREFIX} 备份目录 ${BACKUP_DIR} 不存在，正在创建..."
  mkdir -p "${BACKUP_DIR}"
  if [ $? -ne 0 ]; then
    echo "${LOG_PREFIX} 错误：无法创建备份目录 ${BACKUP_DIR}。请检查权限。"
    exit 1
  fi
  echo "${LOG_PREFIX} 备份目录创建成功。"
fi

# 2. 定义备份文件名和在容器内的临时路径
BACKUP_FILE_NAME="${DB_NAME}_${TIMESTAMP}.bak"
CONTAINER_BACKUP_PATH="/var/opt/mssql/data/${BACKUP_FILE_NAME}" # 备份在容器内的路径
HOST_BACKUP_PATH="${BACKUP_DIR}/${BACKUP_FILE_NAME}"       # 备份在宿主机上的最终路径

echo "${LOG_PREFIX} 准备备份数据库 '${DB_NAME}' 到文件 '${BACKUP_FILE_NAME}'"

# 3. 在 Docker 容器内执行 T-SQL 备份命令
# 使用 /opt/mssql-tools/bin/sqlcmd 工具
# -S localhost   : 连接到本地数据库实例
# -U sa          : 使用 sa 用户
# -P "${SA_PASSWORD}" : 传入密码
# -Q "BACKUP..." : 执行的 T-SQL 查询
echo "${LOG_PREFIX} 正在执行 SQL Server 备份命令..."

# 优先尝试在数据库容器内部调用 sqlcmd (路径应为 /opt/mssql-tools/bin/sqlcmd)
if docker exec "${CONTAINER_NAME}" test -f /opt/mssql-tools/bin/sqlcmd ; then
  docker exec "${CONTAINER_NAME}" /opt/mssql-tools/bin/sqlcmd \
    -S localhost \
    -U sa \
    -P "${SA_PASSWORD}" \
    -Q "BACKUP DATABASE [${DB_NAME}] TO DISK = N'${CONTAINER_BACKUP_PATH}' WITH NOFORMAT, NOINIT, NAME = N'${DB_NAME}-full-backup', SKIP, NOREWIND, NOUNLOAD, STATS = 10"
  SQL_STATUS=$?
else
  echo "${LOG_PREFIX} 容器内未检测到 sqlcmd，改用临时 mssql-tools 容器执行备份..."
  docker run --rm --network container:"${CONTAINER_NAME}" \
    -e ACCEPT_EULA=Y \
    -e MSSQL_CLI_TELEMETRY=0 \
    mcr.microsoft.com/mssql-tools \
    /opt/mssql-tools/bin/sqlcmd \
      -S localhost \
      -U sa \
      -P "${SA_PASSWORD}" \
      -Q "BACKUP DATABASE [${DB_NAME}] TO DISK = N'${CONTAINER_BACKUP_PATH}' WITH NOFORMAT, NOINIT, NAME = N'${DB_NAME}-full-backup', SKIP, NOREWIND, NOUNLOAD, STATS = 10"
  SQL_STATUS=$?
fi

# 检查备份命令是否成功
if [ ${SQL_STATUS} -ne 0 ]; then
  echo "${LOG_PREFIX} 错误：数据库备份命令执行失败。"
  # 尝试清理容器内可能产生的失败的备份文件
  docker exec "${CONTAINER_NAME}" rm -f "${CONTAINER_BACKUP_PATH}" >/dev/null 2>&1
  exit 1
fi

echo "${LOG_PREFIX} 数据库备份命令执行成功。"

# 4. 将备份文件从容器复制到宿主机
# 注意：docker cp 的路径是 CONTAINER:PATH HOST_PATH
echo "${LOG_PREFIX} 正在将备份文件从容器 '${CONTAINER_NAME}' 复制到宿主机 '${HOST_BACKUP_PATH}'..."
docker cp "${CONTAINER_NAME}:${CONTAINER_BACKUP_PATH}" "${HOST_BACKUP_PATH}"

if [ $? -ne 0 ]; then
  echo "${LOG_PREFIX} 错误：从容器复制备份文件失败。"
  # 清理容器内的备份文件
  docker exec "${CONTAINER_NAME}" rm -f "${CONTAINER_BACKUP_PATH}"
  exit 1
  
fi

echo "${LOG_PREFIX} 文件复制成功。"

# 5. 清理容器内的临时备份文件
echo "${LOG_PREFIX} 正在清理容器内的临时备份文件..."
docker exec "${CONTAINER_NAME}" rm -f "${CONTAINER_BACKUP_PATH}"

# 6. 删除旧的备份文件
echo "${LOG_PREFIX} 正在清理 ${RETENTION_DAYS} 天前的旧备份..."
# find 命令:
# - 在 BACKUP_DIR 目录中查找
# - 类型为文件 (-type f)
# - 名称匹配 *.bak (-name "*.bak")
# - 修改时间在 RETENTION_DAYS 天前 (-mtime +${RETENTION_DAYS})
# - 找到后执行删除 (-exec rm {} \;)
find "${BACKUP_DIR}" -type f -name "*.bak" -mtime +$((RETENTION_DAYS - 1)) -print -exec rm {} \;

echo "${LOG_PREFIX} 旧备份清理完成。"
echo "${LOG_PREFIX} --- 数据库备份任务成功结束 ---"

exit 0