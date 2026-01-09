# Repair Migration Script
$projectRoot = "c:\Users\hongj\source\my-projects\edua\server"
$modelRoot = "$projectRoot\Model"

Write-Host "Starting Repair..."

# 1. Move Models -> Entities
Write-Host "Moving Models content to Entities..."
if (Test-Path "$modelRoot\Models") {
    if (!(Test-Path "$modelRoot\Entities")) { New-Item -ItemType Directory -Path "$modelRoot\Entities" | Out-Null }
    Get-ChildItem -Path "$modelRoot\Models\*" -Recurse | Move-Item -Destination "$modelRoot\Entities" -Force
    Remove-Item "$modelRoot\Models" -Recurse -Force
}

# 2. Move ViewModels -> Dtos
Write-Host "Moving ViewModels content to Dtos..."
if (Test-Path "$modelRoot\ViewModels") {
    if (!(Test-Path "$modelRoot\Dtos")) { New-Item -ItemType Directory -Path "$modelRoot\Dtos" | Out-Null }
    Get-ChildItem -Path "$modelRoot\ViewModels\*" -Recurse | Move-Item -Destination "$modelRoot\Dtos" -Force
    Remove-Item "$modelRoot\ViewModels" -Recurse -Force
}

# 3. Consolidate Parameters (Retry)
Write-Host "Consolidating Parameter files..."
$paramDir = "$modelRoot\Dtos\Parameters"
if (Test-Path $paramDir) {
    
    # Move Base/Page Parameter to Abstractions if still there
    if (Test-Path "$paramDir\BaseParameter.cs") {
        Move-Item "$paramDir\BaseParameter.cs" "$modelRoot\Abstractions\Dtos\" -Force
    }
    if (Test-Path "$paramDir\PageParamater.cs") {
        Move-Item "$paramDir\PageParamater.cs" "$modelRoot\Abstractions\Dtos\" -Force
    }

    $paramFiles = Get-ChildItem -Path $paramDir -Filter "*.cs"
    foreach ($file in $paramFiles) {
        $baseName = $file.Name.Replace("Parameter.cs", "")
        if ($baseName -eq $file.Name) { $baseName = $file.Name.Replace("Paramater.cs", "") } 
        
        # Search for Dto file in Dtos (now populated)
        $targetDto = Get-ChildItem -Path "$modelRoot\Dtos" -Filter "$($baseName)*Dto.cs" -Recurse | Select-Object -First 1
        
        if ($targetDto) {
            $destDir = $targetDto.Directory.FullName
            Move-Item $file.FullName $destDir -Force
            Write-Host "Moved $($file.Name) to $destDir"
        } else {
             # Fallback map
            $fallbackMap = @{
                "ReportParameter.cs" = "$modelRoot\Dtos\Config"
                "GroupParameter.cs" = "$modelRoot\Dtos\Member"
                "OAuthParameter.cs" = "$modelRoot\Dtos\System"
            }
            if ($fallbackMap.ContainsKey($file.Name)) {
                 $targetDir = $fallbackMap[$file.Name]
                 if (Test-Path $targetDir) {
                    Move-Item $file.FullName $targetDir -Force
                    Write-Host "Moved $($file.Name) to $targetDir (Fallback)"
                 }
            }
        }
    }
    
    # Clean up empty dir
    if ((Get-ChildItem $paramDir).Count -eq 0) {
        Remove-Item $paramDir -Recurse -Force
    }
}

# 4. Fix Namespaces for moved parameters (Retry)
# Since they were moved just now, their namespace might still be Model.Dtos.Parameters (from the batch replace in previous run which saw them in Parameters folder)
# Wait, previous run saw them in ViewModels/Parameters, renamed to Model.Dtos.Parameters (because ViewModels -> Dtos).
# Now they are in Model/Dtos/Module/XxxParameter.cs
# We need to update their namespace to Model.Dtos.Module.

Write-Host "Fixing namespaces for moved Parameter files..."
# Helper function
function Replace-FileContent {
    param ([string]$Path, [scriptblock]$ReplacementLogic)
    $encoding = [System.Text.Encoding]::UTF8
    $content = [System.IO.File]::ReadAllText($Path, $encoding)
    $newContent = & $ReplacementLogic $content
    if ($content -ne $newContent) {
        [System.IO.File]::WriteAllText($Path, $newContent, $encoding)
        Write-Host "Updated: $Path"
    }
}

$dtoFiles = Get-ChildItem -Path "$modelRoot\Dtos" -Filter "*Parameter.cs" -Recurse
foreach ($file in $dtoFiles) {
    # e.g. ...\Model\Dtos\Learning\CourseParameter.cs
    $relPath = $file.Directory.FullName.Substring($modelRoot.Length) # \Dtos\Learning
    if ($relPath.StartsWith("\")) { $relPath = $relPath.Substring(1) }
    $nsSuffix = $relPath -replace "\\", "."
    $newNamespace = "Model.$nsSuffix"
    
    Replace-FileContent -Path $file.FullName -ReplacementLogic {
        param($c)
        return $c -replace "namespace Model\.Dtos\.Parameters", "namespace $newNamespace"
    }
}

Write-Host "Repair Complete!"
