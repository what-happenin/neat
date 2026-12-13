# ==============================================================================
# Neat 数据库一键更新脚本 update-db.ps1 —— 【开发机运行】（方案 A 落地，2026-12-13）
#
# 定位：把「表结构迁移 + 种子数据 + 权限缓存」三步 DB 更新固化成一条命令，
#       发版/功能升级后跑一次即可闭环；人工与 AI 都能用，不再摸不着头脑。
#       （与 deploy-neat.ps1 分工：deploy 只更新「代码→容器」，本脚本补「数据库」）
#
# 三步动作（可用开关跳过，-WhatIf 只看计划不动手）：
#   1 [migrate] 生成幂等迁移脚本（dotnet ef migrations script --idempotent，无新迁移时空脚本安全）
#               → Test/Prod：scp + sqlcmd（密码在服务器 .env 读，不进历史）执行；Local：直连 database update
#   2 [seed]    Test/Prod：重启 neat-api 重跑种子（seeder 已幂等加固）→ 轮询 healthy
#               → 检查日志「数据种子初始化失败」：有失败即报错退出（不再静默缺数据）
#               Local：提示你重启本地 dev server 以重跑种子
#   3 [cache]   Test/Prod：清 Redis Neat:v1:auth:perms:*（新菜单/权限立即生效）；Local：提示
#
# 实现要点：远程 bash 全部抽成模板（deploy/scripts/update-db/tpl-*.sh），脚本只做占位符替换 +
#           scp + ssh bash 执行，规避 PowerShell 引号/转义坑。
#
# 用法（在仓库根执行）:
#   .\deploy\scripts\update-db.ps1 -Env Test                 # 测试服：三步全跑
#   .\deploy\scripts\update-db.ps1 -Env Test -WhatIf         # 只预演计划
#   .\deploy\scripts\update-db.ps1 -Env Prod -SkipMigrate    # 生产：跳过补表（人工已补）只跑种子+缓存
#   .\deploy\scripts\update-db.ps1 -Env Local                # 本地开发库
# ==============================================================================
param(
    [ValidateSet('Test', 'Prod', 'Local')]
    [string]$Env = 'Test',
    [switch]$WhatIf,
    [switch]$SkipMigrate,
    [switch]$SkipSeed,
    [switch]$SkipCache
)

$RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
Set-Location $RepoRoot
$TplDir = Join-Path $PSScriptRoot 'update-db'

# 环境矩阵（与 deploy-neat.ps1 同源；DB 名在远程模板里从服务器 .env 读取）
$envMap = @{
    Test  = @{ ServerIP = '192.168.233.129'; User = 'hongjy'; RemotePath = '/home/hongjy/neat' }
    Prod  = @{ ServerIP = '192.168.1.200';   User = 'hongjy'; RemotePath = '/srv/app/neat' }
    Local = @{ ServerIP = '';                User = '';       RemotePath = '' }
}
$cfg = $envMap[$Env]
$failed = $false

Write-Host "== Neat 数据库更新（$Env 环境）==" -ForegroundColor Cyan

# ---------------------------------------------------------------- 1. 表结构
if (-not $SkipMigrate) {
    $sqlFile = Join-Path $env:TEMP "neat-schema-$(Get-Date -Format 'yyyyMMdd-HHmmss').sql"
    Write-Host "`n[1/3] 生成幂等迁移脚本..." -ForegroundColor Cyan
    dotnet ef migrations script --idempotent `
        --project server/src/DataAccess --startup-project server/src/Web `
        --context AppDbContext --output $sqlFile

    if ($LASTEXITCODE -ne 0) {
        Write-Host "  迁移脚本生成失败（dotnet ef 非零退出），请先修复构建/环境问题（如 .NET 10 SDK）。" -ForegroundColor Red
        $failed = $true
        Write-Host "  剩余步骤继续执行（幂等安全），最后统一汇总。" -ForegroundColor DarkGray
    }
    else {
        $hasSql = (Test-Path $sqlFile) -and ((Get-Item $sqlFile).Length -gt 0)
        if ($hasSql) {
            if ($WhatIf) {
                Write-Host "  [WhatIf] 将应用迁移脚本（$((Get-Item $sqlFile).Length) 字节）：$sqlFile" -ForegroundColor Yellow
            }
            elseif ($Env -eq 'Local') {
                Write-Host "  本地数据库直连更新（dotnet ef database update）..." -ForegroundColor Cyan
                dotnet ef database update --project server/src/DataAccess --startup-project server/src/Web --context AppDbContext
                if ($LASTEXITCODE -ne 0) { $failed = $true }
            }
            else {
                $sqlName = Split-Path $sqlFile -Leaf
                $remoteSh = Join-Path $env:TEMP "neat-exec-migrate-$(Get-Date -Format 'HHmmss').sh"
                $raw = (Get-Content -Raw (Join-Path $TplDir 'tpl-exec-migrate.sh'))
                $raw = $raw.Replace('{REMOTE_PATH}', $cfg.RemotePath).Replace('{SQL_NAME}', $sqlName)
                Set-Content -Path $remoteSh -Value $raw -Encoding ASCII

                Write-Host "  上传并执行迁移脚本（$($cfg.User)@$($cfg.ServerIP)）..." -ForegroundColor Cyan
                scp $sqlFile "$($cfg.User)@$($cfg.ServerIP):/tmp/"
                scp $remoteSh "$($cfg.User)@$($cfg.ServerIP):/tmp/"
                ssh "$($cfg.User)@$($cfg.ServerIP)" "bash /tmp/$(Split-Path $remoteSh -Leaf)"
                if ($LASTEXITCODE -ne 0) { $failed = $true }
            }
        }
        else {
            Write-Host "  无待应用迁移（幂等脚本为空），跳过。" -ForegroundColor DarkGray
        }
    }
}

# ---------------------------------------------------------------- 2. 种子数据
if (-not $SkipSeed) {
    Write-Host "`n[2/3] 重跑种子数据..." -ForegroundColor Cyan
    if ($WhatIf) {
        Write-Host "  [WhatIf] 将重启 neat-api 重跑 seeder（已幂等）+ 检查种子日志" -ForegroundColor Yellow
    }
    elseif ($Env -eq 'Local') {
        Write-Host "  本地开发：请重启 dev server（dotnet run / IDE 调试）后重跑种子。" -ForegroundColor Yellow
    }
    else {
        $seedSh = Join-Path $env:TEMP "neat-seed-$(Get-Date -Format 'HHmmss').sh"
        Copy-Item (Join-Path $TplDir 'tpl-seed.sh') $seedSh

        scp $seedSh "$($cfg.User)@$($cfg.ServerIP):/tmp/"
        $seedOut = ssh "$($cfg.User)@$($cfg.ServerIP)" "bash /tmp/$(Split-Path $seedSh -Leaf)"
        Write-Host $seedOut
        if ($LASTEXITCODE -ne 0 -or $seedOut -match 'SEED_RESULT=FAIL') {
            $failed = $true
            Write-Host "  种子重跑异常或存在失败项，请按上方日志定位。" -ForegroundColor Red
        }
    }
}

# ---------------------------------------------------------------- 3. 权限缓存
if (-not $SkipCache) {
    Write-Host "`n[3/3] 清理权限缓存（新菜单/权限码立即生效）..." -ForegroundColor Cyan
    if ($WhatIf) {
        Write-Host "  [WhatIf] 将清 Redis Neat:v1:auth:perms:*" -ForegroundColor Yellow
    }
    elseif ($Env -eq 'Local') {
        Write-Host "  本地开发：通常无需清（可重启 Redis 或清 Neat:v1:auth:perms:*）。" -ForegroundColor Yellow
    }
    else {
        $cacheSh = Join-Path $env:TEMP "neat-cache-$(Get-Date -Format 'HHmmss').sh"
        Copy-Item (Join-Path $TplDir 'tpl-clear-cache.sh') $cacheSh

        scp $cacheSh "$($cfg.User)@$($cfg.ServerIP):/tmp/"
        ssh "$($cfg.User)@$($cfg.ServerIP)" "bash /tmp/$(Split-Path $cacheSh -Leaf)"
        if ($LASTEXITCODE -ne 0) { $failed = $true; Write-Host "  权限缓存清理失败，请检查 Redis 连接。" -ForegroundColor Red }
        else { Write-Host "  权限缓存已清。" -ForegroundColor DarkGray }
    }
}

# ---------------------------------------------------------------- 汇总
Write-Host "`n== 完成 ==" -ForegroundColor Green
if ($failed) {
    Write-Host "存在失败步骤，请按上方日志定位；修复后重跑本脚本（幂等安全）。" -ForegroundColor Red
    exit 1
}
else {
    Write-Host "数据库更新闭环完成（$Env 环境）。" -ForegroundColor Green
}