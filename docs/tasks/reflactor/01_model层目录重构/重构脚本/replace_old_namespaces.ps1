
$targetDir = "c:\Users\hongj\source\my-projects\edua\server"
$files = Get-ChildItem -Path $targetDir -Recurse -Filter *.cs

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Encoding UTF8
    $newContent = $content -replace "Model\.Models", "Model.Entities" `
                           -replace "Model\.ViewModels", "Model.Dtos"
    
    if ($content -ne $newContent) {
        Write-Host "Updating $($file.Name)"
        $newContent | Set-Content $file.FullName -Encoding UTF8
    }
}

Write-Host "Namespace replacement complete."
