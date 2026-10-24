# test-template-fence.ps1
# NEAT 底座剪裁架构测试围栏统一入口。
# 【在开发机器上运行】依赖 .NET SDK、Python 与 PowerShell（Windows 自带的 5.1 即可，无需装 pwsh）；
# 第 3 层还需可连通的测试库。
# 三层：
#   1. 原仓架构围栏测试（UnitTests/Architecture，快速、无需数据库）
#   2. 剪裁脚本 dry-run 健康检查（结构自检 + 删除集预览）
#   3. 模板最小冒烟（IntegrationTests/Template，需要可连通的测试库）
#
# 用法（在仓库根执行）：
#   .\scripts\template\test-template-fence.ps1            # 跑全三层
#   .\scripts\template\test-template-fence.ps1 -SkipSmoke # 跳过需要数据库的第三层

param(
    [switch]$SkipSmoke
)

# 任一步骤失败即终止，避免带着失败继续执行后续层
$ErrorActionPreference = "Stop"

# 脚本位于 scripts/template/ 下，上溯两级定位仓库根
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$unitTests = Join-Path $root "server/tests/UnitTests/UnitTests.csproj"
$integrationTests = Join-Path $root "server/tests/IntegrationTests/IntegrationTests.csproj"
$pruneScript = Join-Path $root "scripts/template/prune_template.py"

# ---- 第 1 层：原仓架构围栏测试（模板边界 / 中央引用等断言，不依赖数据库）----
Write-Host "=== [1/3] Source-repo architecture fence ===" -ForegroundColor Cyan
dotnet test $unitTests --filter "Category=TemplateFence" --nologo
if ($LASTEXITCODE -ne 0) {
    Write-Host "Layer 1 failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

# ---- 第 2 层：剪裁脚本 dry-run（只预览将删/将改，不落盘，用于验证删除集是否健康）----
Write-Host "=== [2/3] Prune script dry-run (health + delete-set preview) ===" -ForegroundColor Cyan
python $pruneScript --dry-run
if ($LASTEXITCODE -ne 0) {
    Write-Host "Layer 2 failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

# ---- 第 3 层：模板最小冒烟（需可连通的测试库；无库时用 -SkipSmoke 跳过）----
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
