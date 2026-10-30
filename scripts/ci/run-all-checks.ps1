<#
.SYNOPSIS
    NEAT 统一门禁：一次跑完后端编译、后端测试、前端校验、文档站校验。

.DESCRIPTION
    本脚本是「本地能跑、CI 也跑同一份」的入口（platform-agnostic）：
    GitHub Actions 的 .github/workflows/ci.yml 直接调用它，本地也可在提交前手动跑一遍，
    避免「CI 挂了但本地看不出来」。

    与 scripts/test/run-smoke.ps1 的分工：
      - run-smoke.ps1 只负责「后端冒烟子集」（UnitTests 全量 + IntegrationTests 的 Category=Smoke）；
      - 本脚本是它的超集：额外补上后端编译门禁、前端 lint/类型检查、文档站死链门禁。
      因此需要跑后端冒烟时，这里直接**复用** run-smoke.ps1，避免"冒烟的定义"出现两处。

    四道闸门分别拦什么：
      1. 后端编译      —— 编译不过连部署都免谈（含 Roslynator 分析器告警，见 server/Directory.Build.props）；
      2. 后端测试      —— 冒烟主链路 + 架构围栏（围栏测试保证分层/依赖方向不被回退）；
      3. 前端校验      —— ESLint + vue-tsc 类型检查 + 单测（clients/admin，pnpm ci）；
      4. 文档站校验    —— 死链与 index.md 缺失（scripts/build/check-docs.mjs）。

    脚本实现上的一个刻意取舍：
      每个闸门的原生命令都**直接写在脚本作用域**里执行，而不是塞进脚本块（scriptblock）后统一调用。
      原因：`$LASTEXITCODE` 在 `& { ... }` 子作用域中的传播行为不可靠，一旦读不到真实退出码，
      门禁就会"假绿"——这是比脚本啰嗦严重得多的问题。故采用显式的 Start-Gate / Complete-Gate 记账。

.PARAMETER FullTests
    后端集成测试跑全量，而不是只跑 Category=Smoke。
    建议：CI 用默认（快）；本地合并前、或每日定时任务用 -FullTests。

.PARAMETER SkipFrontend
    跳过前端校验与前端单测（例如只改了后端，或本机没装前端依赖时临时使用）。

.PARAMETER SkipDocs
    跳过文档站校验。

.PARAMETER Configuration
    后端构建配置，默认 Debug（CI 与本地一致，保持最快的反馈速度）。

.PARAMETER TestDb
    覆盖集成测试库连接串（等价于设置 NEAT_TEST_DB 环境变量），供容器化环境使用。

.EXAMPLE
    powershell -File scripts/ci/run-all-checks.ps1
    本地/CI 的标准用法：后端冒烟 + 前端 + 文档。

.EXAMPLE
    powershell -File scripts/ci/run-all-checks.ps1 -FullTests -SkipFrontend
    只关注后端时的完整回归（跑全部集成测试）。
#>
[CmdletBinding()]
param(
    [switch] $FullTests,
    [switch] $SkipFrontend,
    [switch] $SkipDocs,
    [string] $Configuration = 'Debug',
    [string] $TestDb
)

# 原生命令失败不应直接中断脚本——我们要跑完所有闸门，最后统一给出结论与退出码
$ErrorActionPreference = 'Stop'

# ---------------------------------------------------------------------------
# 路径解析：脚本位于 scripts/ci/，上溯两级即仓库根，保证从任意工作目录调用都正确
# ---------------------------------------------------------------------------
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$serverDir = Join-Path $repoRoot 'server'
$solution = Join-Path $serverDir 'Neat.sln'
$adminDir = Join-Path $repoRoot 'clients/admin'
$docsScript = Join-Path $repoRoot 'scripts/build/check-docs.mjs'

# 结果登记表：驱动最后的汇总与退出码，避免"中间失败但整体绿"的假象
$results = [System.Collections.Generic.List[object]]::new()

function Start-Gate {
    param(
        [Parameter(Mandatory)][string] $Name,
        [Parameter(Mandatory)][string] $Purpose
    )
    Write-Host ""
    Write-Host "============================================================" -ForegroundColor DarkGray
    Write-Host "[gate] $Name" -ForegroundColor Cyan
    Write-Host "       目的：$Purpose" -ForegroundColor DarkGray
    Write-Host "============================================================" -ForegroundColor DarkGray
    return [System.Diagnostics.Stopwatch]::StartNew()
}

function Complete-Gate {
    param(
        [Parameter(Mandatory)][string] $Name,
        [Parameter(Mandatory)] $Stopwatch,
        # 非 0 视为失败；调用方直接传 $LASTEXITCODE（在脚本作用域内读取，保证真实）
        [Parameter(Mandatory)][int] $ExitCode
    )
    $Stopwatch.Stop()
    $seconds = [math]::Round($Stopwatch.Elapsed.TotalSeconds, 1)
    $passed = ($ExitCode -eq 0)

    $results.Add([pscustomobject]@{ Name = $Name; Passed = $passed; Seconds = $seconds })

    if ($passed) {
        Write-Host "[gate] $Name 通过（${seconds}s）" -ForegroundColor Green
    }
    else {
        Write-Host "[gate] $Name 失败，退出码 $ExitCode（${seconds}s）" -ForegroundColor Red
    }
}

# ---------------------------------------------------------------------------
# 闸门 1：后端编译
# 目的：确保整解决方案可编译；分析器（Roslynator）与代码风格规则在构建期生效。
# ---------------------------------------------------------------------------
$sw = Start-Gate '后端编译' '确保整解决方案可编译；分析器与代码风格规则在构建期生效'
dotnet build $solution -c $Configuration --nologo
Complete-Gate '后端编译' $sw $LASTEXITCODE

# ---------------------------------------------------------------------------
# 闸门 2：后端测试
# 默认复用 scripts/test/run-smoke.ps1（冒烟 = 部署后最小主链路 + 关键防线）；
# -FullTests 时直接跑两个测试项目，覆盖全部用例（含非冒烟集成用例）。
# 架构围栏测试位于 UnitTests/Architecture，两种模式下都会执行——它是"分层不被回退"的保险丝。
# ---------------------------------------------------------------------------
$sw = Start-Gate '后端测试' '冒烟主链路 + 架构围栏测试（围栏=分层与依赖方向的保险丝）'
if ($FullTests) {
    if ($TestDb) { $env:NEAT_TEST_DB = $TestDb }
    dotnet test (Join-Path $serverDir 'tests/UnitTests/UnitTests.csproj') --nologo
    $unitExit = $LASTEXITCODE
    dotnet test (Join-Path $serverDir 'tests/IntegrationTests/IntegrationTests.csproj') --nologo
    $integrationExit = $LASTEXITCODE
    # 取两者中最差的结果：任一失败即失败
    $testExit = if ($unitExit -ne 0) { $unitExit } else { $integrationExit }
}
else {
    $smoke = Join-Path $repoRoot 'scripts/test/run-smoke.ps1'
    $smokeArgs = @{}
    if ($TestDb) { $smokeArgs['TestDb'] = $TestDb }
    & $smoke @smokeArgs
    $testExit = $LASTEXITCODE
}
Complete-Gate '后端测试' $sw $testExit

# ---------------------------------------------------------------------------
# 闸门 2.5：代码整洁（单行 XML 注释 / 冗余 #region 标注）
# 目的：对齐需求-01/02 的机器可检查部分——单行 <summary> 须为多行、
#       冗余 #region 管理员 标注须清零；违规即拦截推送（git/CI 双通道）。
# ---------------------------------------------------------------------------
$sw = Start-Gate '代码整洁' '单行 XML 注释与冗余 #region 标注门禁（scripts/ci/check-code-style.ps1）'
& (Join-Path $repoRoot 'scripts/ci/check-code-style.ps1')
Complete-Gate '代码整洁' $sw $LASTEXITCODE

# ---------------------------------------------------------------------------
# 闸门 3：前端校验（ESLint + vue-tsc 类型检查 + vitest 单测）
# 与提交钩子（clients/admin/.husky/pre-commit）互补：
# 钩子只检查暂存文件、只跑能自动修的规则；这里是全量 + 类型检查 + 单测，作为合并前的阻塞项。
# 单测是前端唯一的回归网（后端有集成测试兜底，前端此前为零），故与 lint 同属一道闸门，不作为可选项。
# ---------------------------------------------------------------------------
if (-not $SkipFrontend) {
    $sw = Start-Gate '前端校验' 'ESLint 全量规则 + vue-tsc 类型检查 + vitest 单测（pnpm verify）'
    if (-not (Test-Path (Join-Path $adminDir 'node_modules'))) {
        Write-Host "[gate] 前端依赖未安装：$adminDir/node_modules" -ForegroundColor Red
        $frontendExit = 1
    }
    else {
        # Push/Pop 保证不改变调用者的当前目录（本地连续执行多条命令时很重要）
        Push-Location $adminDir
        try {
            pnpm verify
            $frontendExit = $LASTEXITCODE
        }
        finally {
            Pop-Location
        }
    }
    Complete-Gate '前端校验' $sw $frontendExit
}
else {
    Write-Host "[gate] 前端校验 已按参数跳过（-SkipFrontend）" -ForegroundColor Yellow
}

# ---------------------------------------------------------------------------
# 闸门 4：文档站校验（死链 + 一级/二级目录 index.md）
# 该脚本同时被 clients/docs 的 build 引用；这里单独跑是为了在 CI 里给出更早、更清晰的失败信号。
# ---------------------------------------------------------------------------
if (-not $SkipDocs) {
    $sw = Start-Gate '文档站校验' '文档死链与 index.md 门禁（VitePress 构建的前置检查）'
    node $docsScript
    Complete-Gate '文档站校验' $sw $LASTEXITCODE
}
else {
    Write-Host "[gate] 文档站校验 已按参数跳过（-SkipDocs）" -ForegroundColor Yellow
}

# ---------------------------------------------------------------------------
# 汇总：任一闸门失败即以退出码 1 结束，让 CI/本地调用方拿到明确结论
# ---------------------------------------------------------------------------
Write-Host ""
Write-Host "==================== 门禁结果汇总 ====================" -ForegroundColor White
foreach ($r in $results) {
    $mark = if ($r.Passed) { 'PASS' } else { 'FAIL' }
    $color = if ($r.Passed) { 'Green' } else { 'Red' }
    Write-Host ("  [{0}] {1}  ({2}s)" -f $mark, $r.Name, $r.Seconds) -ForegroundColor $color
}

$failed = @($results | Where-Object { -not $_.Passed })
if ($failed.Count -gt 0) {
    Write-Host ""
    Write-Host "✖ 门禁未通过：$($failed.Name -join '、')" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "✓ 全部门禁通过" -ForegroundColor Green
exit 0
