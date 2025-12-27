# 1. Define Paths
$projectRoot = "c:\Users\hongj\source\my-projects\edua\server"
$modelRoot = "$projectRoot\Model"
$enumsRoot = "$modelRoot\Enums"

Write-Host "Starting Model Layer Refactoring (v2 - Encoding Safe)..."

# Helper to Read/Write UTF-8 safely
function Replace-FileContent {
    param (
        [string]$Path,
        [scriptblock]$ReplacementLogic
    )
    
    # Read with UTF-8 detection
    $encoding = [System.Text.Encoding]::UTF8
    $content = [System.IO.File]::ReadAllText($Path, $encoding)
    
    # Execute replacement logic
    $newContent = & $ReplacementLogic $content
    
    # Write back only if changed
    if ($content -ne $newContent) {
        [System.IO.File]::WriteAllText($Path, $newContent, $encoding)
        Write-Host "Updated: $Path"
    }
}

# 2. Create New Enums Directory Structure
Write-Host "Creating Enums directories..."
if (!(Test-Path "$enumsRoot\Learning")) { New-Item -ItemType Directory -Force -Path "$enumsRoot\Learning" | Out-Null }
if (!(Test-Path "$enumsRoot\Testing")) { New-Item -ItemType Directory -Force -Path "$enumsRoot\Testing" | Out-Null }
if (!(Test-Path "$enumsRoot\System")) { New-Item -ItemType Directory -Force -Path "$enumsRoot\System" | Out-Null }
if (!(Test-Path "$enumsRoot\Manager")) { New-Item -ItemType Directory -Force -Path "$enumsRoot\Manager" | Out-Null }

# 3. Move Enums (from Models/X/Enums to Enums/X)
Write-Host "Moving Enums..."
$modules = @("Learning", "Testing", "System", "Manager")
foreach ($mod in $modules) {
    $oldEnumPath = "$modelRoot\Models\$mod\Enums"
    if (Test-Path $oldEnumPath) {
        Get-ChildItem "$oldEnumPath\*.cs" | Move-Item -Destination "$enumsRoot\$mod\" -Force
        Remove-Item $oldEnumPath -Recurse -Force
        Write-Host "Moved Enums for $mod"
    }
}

# 4. Rename Main Directories
Write-Host "Renaming Models -> Entities and ViewModels -> Dtos..."
if (Test-Path "$modelRoot\Models") {
    Rename-Item "$modelRoot\Models" "Entities"
}
if (Test-Path "$modelRoot\ViewModels") {
    Rename-Item "$modelRoot\ViewModels" "Dtos"
}

# 5. Handle Abstractions/Dtos
Write-Host "Setting up Abstractions/Dtos..."
if (!(Test-Path "$modelRoot\Abstractions\Dtos")) {
    New-Item -ItemType Directory -Force -Path "$modelRoot\Abstractions\Dtos" | Out-Null
}

# Move Base Parameters
$paramDir = "$modelRoot\Dtos\Parameters"
if (Test-Path "$paramDir") {
    if (Test-Path "$paramDir\BaseParameter.cs") {
        Move-Item "$paramDir\BaseParameter.cs" "$modelRoot\Abstractions\Dtos\" -Force
    }
    if (Test-Path "$paramDir\PageParamater.cs") {
        Move-Item "$paramDir\PageParamater.cs" "$modelRoot\Abstractions\Dtos\" -Force
    }
}

# 6. Consolidate Parameters (Move files to Dto folders)
Write-Host "Consolidating Parameter files..."
if (Test-Path $paramDir) {
    $paramFiles = Get-ChildItem -Path $paramDir -Filter "*.cs"
    foreach ($file in $paramFiles) {
        # Heuristic: CourseParameter.cs -> Course (Look for folder or Dto)
        
        $baseName = $file.Name.Replace("Parameter.cs", "")
        if ($baseName -eq $file.Name) { $baseName = $file.Name.Replace("Paramater.cs", "") } 
        
        # Search for Dto file with similar name to find the right folder
        $targetDto = Get-ChildItem -Path "$modelRoot\Dtos" -Filter "$($baseName)*Dto.cs" -Recurse | Select-Object -First 1
        
        if ($targetDto) {
            $destDir = $targetDto.Directory.FullName
            Move-Item $file.FullName $destDir -Force
            Write-Host "Moved $($file.Name) to $destDir"
        } else {
            # Fallback map for known orphans if heuristics fail
            $fallbackMap = @{
                "ReportParameter.cs" = "$modelRoot\Dtos\Config" # Assuming
                "GroupParameter.cs" = "$modelRoot\Dtos\Member"
                "OAuthParameter.cs" = "$modelRoot\Dtos\System" # Or Login
            }
            
            if ($fallbackMap.ContainsKey($file.Name)) {
                 $targetDir = $fallbackMap[$file.Name]
                 if (Test-Path $targetDir) {
                    Move-Item $file.FullName $targetDir -Force
                    Write-Host "Moved $($file.Name) to $targetDir (Fallback)"
                 }
            } else {
                Write-Host "Could not find target for $($file.Name), keeping in place."
            }
        }
    }
    
    # Remove Parameters dir if empty
    if ((Get-ChildItem $paramDir).Count -eq 0) {
        Remove-Item $paramDir -Recurse -Force
    }
}

# 7. Batch Replace Namespaces
Write-Host "Updating Namespaces in all .cs files..."
$allCsFiles = Get-ChildItem -Path "$projectRoot" -Filter "*.cs" -Recurse

foreach ($file in $allCsFiles) {
    Replace-FileContent -Path $file.FullName -ReplacementLogic {
        param($c)
        
        # Replace Models -> Entities
        $c = $c -replace "namespace Model\.Models", "namespace Model.Entities"
        $c = $c -replace "using Model\.Models", "using Model.Entities"
        
        # Replace ViewModels -> Dtos
        $c = $c -replace "namespace Model\.ViewModels", "namespace Model.Dtos"
        $c = $c -replace "using Model\.ViewModels", "using Model.Dtos"
        
        # Replace Enums Namespaces (Generic replacement for moved enums)
        # We need to handle specific module enum namespaces
        $modules = @("Learning", "Testing", "System", "Manager")
        foreach ($mod in $modules) {
             # Old: Model.Models.Learning.Enums or Model.Entities.Learning.Enums (after first replace)
             # New: Model.Enums.Learning
             
             # Case 1: Was Model.Models... -> became Model.Entities...
             $c = $c -replace "namespace Model\.Entities\.$mod\.Enums", "namespace Model.Enums.$mod"
             $c = $c -replace "using Model\.Entities\.$mod\.Enums", "using Model.Enums.$mod"
             
             # Case 2: Direct Model.Models match (if strict ordering mattered)
             $c = $c -replace "namespace Model\.Models\.$mod\.Enums", "namespace Model.Enums.$mod"
             $c = $c -replace "using Model\.Models\.$mod\.Enums", "using Model.Enums.$mod"
        }

        # Fix Abstractions Namespace for moved files
        if ($file.FullName -like "*\Abstractions\Dtos\*") {
            $c = $c -replace "namespace Model\.Dtos\.Parameters", "namespace Model.Abstractions.Dtos"
        }
        
        return $c
    }
}

# 8. Special Namespace Fix for Moved Parameters
Write-Host "Fixing namespaces for moved Parameter files..."
$dtoFiles = Get-ChildItem -Path "$modelRoot\Dtos" -Filter "*Parameter.cs" -Recurse
foreach ($file in $dtoFiles) {
    # Calculate namespace from directory structure
    # e.g. C:\...\Model\Dtos\Learning\CourseParameter.cs -> Model.Dtos.Learning
    
    # Get path relative to Model root
    $relPath = $file.Directory.FullName.Substring($modelRoot.Length) # \Dtos\Learning
    if ($relPath.StartsWith("\")) { $relPath = $relPath.Substring(1) }
    
    $nsSuffix = $relPath -replace "\\", "."
    $newNamespace = "Model.$nsSuffix"
    
    Replace-FileContent -Path $file.FullName -ReplacementLogic {
        param($c)
        return $c -replace "namespace Model\.Dtos\.Parameters", "namespace $newNamespace"
    }
}

Write-Host "Refactoring Complete!"
