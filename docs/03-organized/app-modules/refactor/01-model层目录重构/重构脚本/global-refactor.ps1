
$targetDir = "c:\Users\hongj\source\my-projects\edua\server"
$files = Get-ChildItem -Path $targetDir -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch "Migrations" -and $_.FullName -notmatch "obj" -and $_.FullName -notmatch "bin" }

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Encoding UTF8 -Raw
    $originalContent = $content

    # 1. Fix Typo: PageParamater -> PageParameter
    $content = $content -replace "PageParamater", "PageParameter"

    # 2. Fix Full Namespace for PageParameter
    # Handle Model.ViewModels.PageParameter (after typo fix) -> Model.Abstractions.Dtos.PageParameter
    $content = $content -replace "Model\.ViewModels\.PageParameter", "Model.Abstractions.Dtos.PageParameter"
    # Handle Model.Dtos.PageParameter (if someone used that) -> Model.Abstractions.Dtos.PageParameter
    $content = $content -replace "Model\.Dtos\.PageParameter", "Model.Abstractions.Dtos.PageParameter"

    # 3. Global Namespace Migration
    # Use regex word boundaries or dots to avoid partial matches if necessary, but Model.Models is quite specific.
    $content = $content -replace "Model\.Models", "Model.Entities"
    $content = $content -replace "Model\.ViewModels", "Model.Dtos"

    if ($content -ne $originalContent) {
        Write-Host "Updating $($file.Name)"
        $content | Set-Content $file.FullName -Encoding UTF8
    }
}

Write-Host "Global refactoring complete."
