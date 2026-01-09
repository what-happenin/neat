
$mappingsContent = Get-Content "c:\Users\hongj\source\my-projects\edua\server\mappings.txt" -Encoding UTF8
$TypeToNamespace = @{}
foreach ($line in $mappingsContent) {
    if ($line -match '"(.+)"\s*=\s*"(.+)";') {
        $TypeToNamespace[$matches[1]] = $matches[2]
    }
}

# Override/Ensure critical ones
$TypeToNamespace["BaseParameter"] = "Model.Abstractions.Dtos"
$TypeToNamespace["PageParameter"] = "Model.Abstractions.Dtos"

$files = Get-ChildItem -Path "c:\Users\hongj\source\my-projects\edua\server\Model" -Recurse -Filter "*.cs"

foreach ($file in $files) {
    $content = [System.IO.File]::ReadAllText($file.FullName)
    $lines = [System.IO.File]::ReadAllLines($file.FullName)
    $newLines = [System.Collections.Generic.List[string]]::new($lines)
    $modified = $false
    $currentNamespace = ""
    
    # Find current namespace
    if ($content -match "namespace\s+([\w\.]+)") {
        $currentNamespace = $matches[1]
    }

    # Collect existing usings
    $existingUsings = @()
    foreach ($line in $lines) {
        if ($line -match "^\s*using\s+([\w\.]+);") {
            $existingUsings += $matches[1]
        }
    }

    $usingsToAdd = @()

    foreach ($key in $TypeToNamespace.Keys) {
        $targetNamespace = $TypeToNamespace[$key]
        
        # Skip if already in current namespace
        if ($currentNamespace -eq $targetNamespace) { continue }
        
        # Skip if already used
        if ($existingUsings -contains $targetNamespace) { continue }
        
        # Check if type is used in file
        # Regex: boundary + type + boundary
        if ($content -match "\b$key\b") {
            if ($usingsToAdd -notcontains $targetNamespace) {
                $usingsToAdd += $targetNamespace
            }
        }
    }

    if ($usingsToAdd.Count -gt 0) {
        Write-Host "Adding usings to $($file.Name): $($usingsToAdd -join ', ')"
        
        # Insert usings after the last system using or at the top
        $insertIndex = 0
        $lastUsingIndex = -1
        
        for ($i = 0; $i -lt $newLines.Count; $i++) {
            if ($newLines[$i] -match "^\s*using") {
                $lastUsingIndex = $i
            }
        }

        if ($lastUsingIndex -ne -1) {
            $insertIndex = $lastUsingIndex + 1
        }

        foreach ($ns in $usingsToAdd) {
            $newLines.Insert($insertIndex, "using $ns;")
            $insertIndex++
        }
        
        [System.IO.File]::WriteAllLines($file.FullName, $newLines)
    }
}
