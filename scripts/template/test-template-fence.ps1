# test-template-fence.ps1
# NEAT 底座剪裁架构测试围栏统一入口。
# 三层：
#   1. 原仓架构围栏测试（UnitTests/Architecture，快速、无需数据库）
#   2. 剪裁脚本 dry-run 健康检查（结构自检 + 删除集预览）
#   3. 模板最小冒烟（IntegrationTests/Template，需要可连通的测试库）
#
# 用法：
#   pwsh scripts/template/test-template-fence.ps1            # 跑全三层
#   pwsh scripts/template/test-template-fence.ps1 -SkipSmoke # 跳过需要数据库的第三层

param(
    [switch]$SkipSmoke
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$unitTests = Join-Path $root "server/tests/UnitTests/UnitTests.csproj"
$integrationTests = Join-Path $root "server/tests/IntegrationTests/IntegrationTests.csproj"
$pruneScript = Join-Path $root "scripts/template/prune_template.py"

Write-Host "=== [1/3] Source-repo architecture fence ===" -ForegroundColor Cyan
dotnet test $unitTests --filter "Category=TemplateFence" --nologo
if ($LASTEXITCODE -ne 0) {
    Write-Host "Layer 1 failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "=== [2/3] Prune script dry-run (health + delete-set preview) ===" -ForegroundColor Cyan
python $pruneScript --dry-run
if ($LASTEXITCODE -ne 0) {
    Write-Host "Layer 2 failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

if ($SkipSmoke) {
    Write-Host "=== [3/3] Skipped (integration smoke requires a live test DB) ===" -ForegroundColor Yellow
}
else {
    Write-Host "=== [3/3] Template minimal smoke (requires test DB) ===" -ForegroundColor Cyan
    dotnet test $integrationTests --filter "Category=TemplateFence" --nologo
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Layer 3 failed." -ForegroundColor Red
        exit $LASTEXITCODE
    }
}

Write-Host "`nTemplate fence passed." -ForegroundColor Green
