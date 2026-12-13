#!/usr/bin/env bash
# update-db 远程模板：重启 neat-api 重跑种子（seeder 已幂等加固）+ 轮询健康 + 打印种子日志
set -e
docker restart neat-api >/dev/null
for i in $(seq 1 24); do
  S=$(docker inspect --format '{{.State.Status}}' neat-api 2>/dev/null || echo down)
  H=$(docker inspect --format '{{if .State.Health}}{{.State.Health.Status}}{{else}}healthy{{end}}' neat-api 2>/dev/null || echo starting)
  [ "$S" = "running" ] && [ "$H" != "starting" ] && [ "$H" != "unhealthy" ] && break
  sleep 5
done
echo "neat-api: $S / $H"
LOG=$(docker logs neat-api --since 3m 2>&1 | grep -E '数据种子初始化|种子初始化完成' | tail -5)
echo "$LOG"
# 机器可读结果标记（供 PS 端匹配，避免中文经 ssh 解码乱码导致误判）
if echo "$LOG" | grep -q '失败'; then
  echo 'SEED_RESULT=FAIL'
  exit 1
else
  echo 'SEED_RESULT=OK'
fi