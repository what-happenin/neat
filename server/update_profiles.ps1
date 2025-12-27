$baseDir = "c:\Users\hongj\source\my-projects\edua\server\Model\Profiles"

if (Test-Path $baseDir) {
    $subDirs = Get-ChildItem -Path $baseDir -Directory
    foreach ($dir in $subDirs) {
        $folderName = $dir.Name
        
        $oldNs = "namespace Model.Profiles"
        $newNs = "namespace Model.Profiles.$folderName"
        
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
