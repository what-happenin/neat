<#
.SYNOPSIS
    运行 NEAT 冒烟测试子集（UnitTests + IntegrationTests 中 Category=Smoke 的用例）。

.DESCRIPTION
    约定见 clients/docs/architecture/standards/测试规范.md：
    - 冒烟 = 部署后最小主链路 + 关键防线，用例均标记 [Trait("Category", "Smoke")]
    - IntegrationTests 需要可连通测试库；缺省回落 LocalDB 的 Neat_Test，可用 NEAT_TEST_DB 覆盖
    - 必须使用默认输出目录运行，否则 UnitTests/Architecture 围栏会因定位不到仓库根而失败

.PARAMETER IntegrationOnly
    只跑集成测试（跳过 UnitTests）。

.PARAMETER TestDb
    覆盖测试库连接串（等价于设置 NEAT_TEST_DB 环境变量）。

.EXAMPLE
    powershell -File scripts/test/run-smoke.ps1
    powershell -File scripts/test/run-smoke.ps1 -IntegrationOnly -TestDb "server=localhost;database=Neat_Test;uid=sa;pwd=***"
#>
[CmdletBinding()]
param(
    [switch] $IntegrationOnly,
    [string] $TestDb
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$serverDir = Join-Path $repoRoot 'server'

if (-not (Test-Path $serverDir)) {
    throw "未找到 server 目录：$serverDir"
}

if ($TestDb) {
    $env:NEAT_TEST_DB = $TestDb
    Write-Host "[smoke] 使用自定义测试库：$TestDb" -ForegroundColor Cyan
}

$failed = @()

if (-not $IntegrationOnly) {
    Write-Host "[smoke] UnitTests ..." -ForegroundColor Cyan
    dotnet test (Join-Path $serverDir 'tests/UnitTests/UnitTests.csproj') --nologo
    if ($LASTEXITCODE -ne 0) { $failed += 'UnitTests' }
}

Write-Host "[smoke] IntegrationTests (Category=Smoke) ..." -ForegroundColor Cyan
dotnet test (Join-Path $serverDir 'tests/IntegrationTests/IntegrationTests.csproj') --nologo --filter "Category=Smoke"
if ($LASTEXITCODE -ne 0) { $failed += 'IntegrationTests(Smoke)' }

if ($failed.Count -gt 0) {
    Write-Host "[smoke] 失败：$($failed -join ', ')" -ForegroundColor Red
    exit 1
}

Write-Host "[smoke] 全部通过" -ForegroundColor Green
