# Smart encoding converter - handles GB2312, UTF-8 with/without BOM
param([switch]$WhatIf)

$files = Get-ChildItem -Path . -Filter "*.cs" -Recurse
$utf8NoBom = New-Object System.Text.UTF8Encoding $false
$gb2312 = [System.Text.Encoding]::GetEncoding("GB2312")
$count = 0
$skipped = 0

function Get-FileEncoding {
    param([string]$Path)

    $bytes = [byte[]](Get-Content $Path -Encoding Byte -TotalCount 3)

    # Check BOM
    if ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) {
        return "UTF8-BOM"
    }

    # Try to detect by content
    $content = Get-Content $Path -Raw -Encoding Byte
    $utf8Test = $null
    $gb2312Test = $null

    try {
        $utf8Test = [System.Text.Encoding]::UTF8.GetString($content)
        if ($utf8Test -match '[^\x00-\x7F]' -and $utf8Test -notmatch '�') {
            return "UTF8"
        }
    } catch {}

    try {
        $gb2312Test = $gb2312.GetString($content)
        if ($gb2312Test -match '[\u4e00-\u9fa5]') {
            return "GB2312"
        }
    } catch {}

    return "UTF8"
}

foreach ($file in $files) {
    try {
        $encoding = Get-FileEncoding -Path $file.FullName
        $content = $null

        # Read with correct encoding
        switch ($encoding) {
            "GB2312" {
                $content = [System.IO.File]::ReadAllText($file.FullName, $gb2312)
                $encodingLabel = "[GB2312]"
            }
            "UTF8-BOM" {
                $content = [System.IO.File]::ReadAllText($file.FullName, [System.Text.Encoding]::UTF8)
                $encodingLabel = "[UTF8-BOM]"
            }
            default {
                $content = [System.IO.File]::ReadAllText($file.FullName)
                $encodingLabel = "[UTF8]"
            }
        }

        if ($WhatIf) {
            Write-Host "Will convert $encodingLabel : $($file.Name)" -ForegroundColor Yellow
        } else {
            # Convert line endings to LF
            $content = $content -replace "`r`n", "`n"

            # Write as UTF-8 without BOM
            [System.IO.File]::WriteAllText($file.FullName, $content, $utf8NoBom)

            Write-Host "[OK] $encodingLabel -> [UTF8] : $($file.Name)" -ForegroundColor Green
            $count++
        }
    } catch {
        Write-Host "[FAIL] $($file.Name) - $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host "`nCompleted! Converted $count files" -ForegroundColor Cyan
