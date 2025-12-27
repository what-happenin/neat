# Reorganize Files Based on Namespace
$projectRoot = "c:\Users\hongj\source\my-projects\edua\server"
$modelRoot = "$projectRoot\Model"

Write-Host "Starting Reorganization based on Namespace..."

function Get-Namespace {
    param ([string]$Path)
    $content = Get-Content $Path -TotalCount 50
    foreach ($line in $content) {
        if ($line -match "^\s*namespace\s+([\w\.]+)") {
            return $matches[1]
        }
    }
    return $null
}

function Move-To-Namespace-Folder {
    param ([string]$FilePath, [string]$Namespace)
    
    # Namespace: Model.Entities.Learning -> Path: Model\Entities\Learning
    # Remove "Model." prefix to get relative path from Model root
    if ($Namespace.StartsWith("Model.")) {
        $relPath = $Namespace.Substring(6).Replace(".", "\")
        $targetDir = "$script:modelRoot\$relPath"
        
        if ($FilePath.StartsWith($targetDir)) {
            # Already in correct place (or subfolder)
            return
        }
        
        if (!(Test-Path $targetDir)) {
            New-Item -ItemType Directory -Path $targetDir -Force | Out-Null
        }
        
        Move-Item $FilePath $targetDir -Force
        Write-Host "Moved $(Split-Path $FilePath -Leaf) to $targetDir"
    }
}

# 1. Process Entities
Write-Host "Processing Entities..."
$entityFiles = Get-ChildItem -Path "$modelRoot\Entities" -Filter "*.cs" -Recurse
foreach ($file in $entityFiles) {
    $ns = Get-Namespace $file.FullName
    if ($ns) {
        Move-To-Namespace-Folder $file.FullName $ns
    }
}

# 2. Process Dtos
Write-Host "Processing Dtos..."
$dtoFiles = Get-ChildItem -Path "$modelRoot\Dtos" -Filter "*.cs" -Recurse
foreach ($file in $dtoFiles) {
    $ns = Get-Namespace $file.FullName
    if ($ns) {
        # Special case for Parameters that might still have old namespaces? 
        # No, we updated namespaces in previous steps.
        # But wait, BaseParameter might be Model.Dtos (if I didn't fix it)
        # Let's check specific files first.
        
        if ($file.Name -eq "BaseParameter.cs" -or $file.Name -eq "PageParamater.cs") {
             $target = "$modelRoot\Abstractions\Dtos"
             if ($file.Directory.FullName -ne $target) {
                 Move-Item $file.FullName $target -Force
                 Write-Host "Moved Base/Page Parameter to Abstractions"
             }
             continue
        }

        Move-To-Namespace-Folder $file.FullName $ns
    }
}

# 3. Clean up empty directories in Entities/Dtos roots
Get-ChildItem -Path "$modelRoot\Entities" -Directory | Where-Object { (Get-ChildItem $_ -Recurse).Count -eq 0 } | Remove-Item -Force -Recurse
Get-ChildItem -Path "$modelRoot\Dtos" -Directory | Where-Object { (Get-ChildItem $_ -Recurse).Count -eq 0 } | Remove-Item -Force -Recurse

Write-Host "Reorganization Complete!"
