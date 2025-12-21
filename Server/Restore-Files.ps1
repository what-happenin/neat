# Restore files from Git
Write-Host "Restoring all .cs files from Git..." -ForegroundColor Yellow

git checkout HEAD -- "*.cs"

Write-Host "`nFiles restored! Now you can run Convert-Encoding.ps1 again" -ForegroundColor Green

