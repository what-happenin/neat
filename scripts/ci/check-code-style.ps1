<#
.SYNOPSIS
    NEAT 代码整洁门禁：单行 XML 注释 / 冗余 #region 违规即失败。

.DESCRIPTION
    对齐需求-01/02（代码注释规范与兼容性清理 / 控制器代码整洁化）的机器可检查部分，作为 git/CI 拦截：
      1. 禁止单行紧凑 XML 注释（同行的 `/// <summary>说明</summary>`）——须为多行格式；
      2. 禁止冗余 `#region 管理员` 标注（整个 Areas/Admin 本来就是管理员接口）。
    生成代码 / 迁移 Designer / scriban 模板 / 前端 / docs 不在扫描范围。

    用法：本地手动跑，或由 scripts/ci/run-all-checks.ps1 作为一道闸门调用。
    命中任一违规 → 输出清单并以退出码 1 结束（拦截推送，需修复后重跑）。
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$scanRoots = @(
    (Join-Path $repoRoot 'server/src'),
    (Join-Path $repoRoot 'server/tests')
)

# 豁免：生成代码 / 迁移 Designer 快照 / scriban 模板 / 二进制产物
$excludeDirSegments = @('Templates', 'bin', 'obj', 'TestResults')
$excludeFileNamePatterns = @('Designer\.cs$', '\.g\.cs$', 'fix-config-baseline\.sql$')

$violations = [System.Collections.Generic.List[string]]::new()

$skipDir = {
    param([string]$path)
    foreach ($seg in $excludeDirSegments) {
        if ($path -match [regex]::Escape("\$seg") -or $path -match [regex]::Escape("/$seg")) { return $true }
    }
    return $false
}

$skipFile = {
    param([string]$path)
    foreach ($pat in $excludeFileNamePatterns) {
        if ($path -match $pat) { return $true }
    }
    return $false
}

foreach ($root in $scanRoots) {
    if (-not (Test-Path $root)) { continue }
    $files = Get-ChildItem -Path $root -Recurse -Filter *.cs -File | Where-Object {
        -not (& $skipDir $_.FullName) -and -not (& $skipFile $_.FullName)
    }
    foreach ($file in $files) {
        $matches = Select-String -Path $file.FullName -Pattern '<summary>[^<\r\n]*</summary>|^\s*#region\s+管理员' -Encoding UTF8
        foreach ($m in $matches) {
            $violations.Add($file.FullName + ":" + $m.LineNumber + "  " + $m.Line.Trim())
        }
    }
}

if ($violations.Count -gt 0) {
    Write-Host "FAIL: code-style gate blocked ($($violations.Count) violation(s)):" -ForegroundColor Red
    foreach ($v in $violations) { Write-Host "  $v" -ForegroundColor Yellow }
    Write-Host "  Fix: convert single-line <summary>xxx</summary> to multi-line XML (see keel rules/projects/modern-net/dotnet-coding-standards.md §7)." -ForegroundColor DarkGray
    exit 1
}

Write-Host "PASS: code-style gate (no single-line XML doc comments, no redundant admin regions)" -ForegroundColor Green
exit 0
