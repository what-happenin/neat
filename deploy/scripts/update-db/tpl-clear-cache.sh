#!/usr/bin/env bash
# update-db 远程模板：清 Redis 权限缓存（新菜单/权限码立即生效）
docker exec neat-redis sh -c 'redis-cli --scan --pattern "Neat:v1:auth:perms:*" | while read k; do redis-cli del "$k"; done'
echo "perms cache cleared"