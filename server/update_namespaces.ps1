$baseDirs = @("c:\Users\hongj\source\my-projects\edua\server\Model\Models", "c:\Users\hongj\source\my-projects\edua\server\Model\ViewModels")

foreach ($baseDir in $baseDirs) {
    if (Test-Path $baseDir) {
        $subDirs = Get-ChildItem -Path $baseDir -Directory
        foreach ($dir in $subDirs) {
            $folderName = $dir.Name
            # Base namespace logic
            if ($baseDir.EndsWith("\Models")) {
                $oldNs = "namespace Model.Models"
                $newNs = "namespace Model.Models.$folderName"
            } elseif ($baseDir.EndsWith("\ViewModels")) {
                $oldNs = "namespace Model.ViewModels"
                $newNs = "namespace Model.ViewModels.$folderName"
            } else {
                continue
            }
            
            Get-ChildItem -Path $dir.FullName -Filter "*.cs" | ForEach-Object {
                $content = Get-Content $_.FullName -Raw
                # regex escape for . is \.
                $oldNsRegex = [regex]::Escape($oldNs)
                if ($content -match "$oldNsRegex\s*[\r\n]+") {
                    $newContent = $content -replace "$oldNsRegex(\s*[\r\n]+)", "$newNs`$1"
                    Set-Content $_.FullName $newContent
                    Write-Output "Updated $($_.Name) to $newNs"
                }
            }
        }
    }
}
