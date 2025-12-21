# Convert C# files to UTF-8 without BOM
param([switch]$WhatIf)

$files = Get-ChildItem -Path . -Filter "*.cs" -Recurse
$utf8NoBom = New-Object System.Text.UTF8Encoding $false
$gb2312 = [System.Text.Encoding]::GetEncoding("GB2312")
$utf8 = [System.Text.Encoding]::UTF8
$count = 0

foreach ($file in $files) {
    try {
        # Check BOM
        $bytes = [byte[]](Get-Content $file.FullName -Encoding Byte -TotalCount 3)
        $hasBOM = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)

        # Try different encodings
        $content = $null
        $detectedEncoding = "UTF8"

        # Try UTF-8 first
        try {
            $content = [System.IO.File]::ReadAllText($file.FullName, $utf8)
            $hasError = $content.Contains([char]0xFFFD)
            if ($hasError) {
                # Try GB2312
                $content = [System.IO.File]::ReadAllText($file.FullName, $gb2312)
                $detectedEncoding = "GB2312"
            } elseif ($hasBOM) {
                $detectedEncoding = "UTF8-BOM"
            }
        } catch {
            # Fallback to GB2312
            $content = [System.IO.File]::ReadAllText($file.FullName, $gb2312)
            $detectedEncoding = "GB2312"
        }

        if ($WhatIf) {
            Write-Host "[$detectedEncoding] $($file.Name)" -ForegroundColor Yellow
        } else {
            # Convert CRLF to LF
            $content = $content -replace "`r`n", "`n"

            # Write as UTF-8 without BOM
            [System.IO.File]::WriteAllText($file.FullName, $content, $utf8NoBom)

            Write-Host "[OK] [$detectedEncoding] -> [UTF8] $($file.Name)" -ForegroundColor Green
            $count++
        }
    } catch {
        Write-Host "[FAIL] $($file.Name)" -ForegroundColor Red
    }
}

if (-not $WhatIf) {
    Write-Host "`nCompleted! Converted $count files" -ForegroundColor Cyan
}
