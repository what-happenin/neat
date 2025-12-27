
$files = Get-ChildItem -Path "c:\Users\hongj\source\my-projects\edua\server\Model" -Recurse -Filter "*.cs"
$mappings = @{}

foreach ($file in $files) {
    $content = [System.IO.File]::ReadAllText($file.FullName)
    $namespace = ""
    if ($content -match "namespace\s+([\w\.]+)") {
        $namespace = $matches[1]
    }
    
    if ($namespace -ne "") {
        $matches = [regex]::Matches($content, "class\s+(\w+)")
        foreach ($match in $matches) {
            $className = $match.Groups[1].Value
            if (-not $mappings.ContainsKey($className)) {
                $mappings[$className] = $namespace
            }
        }
    }
}

$output = foreach ($key in $mappings.Keys) {
    "`"$key`" = `"$($mappings[$key])`";"
}
$output | Out-File -FilePath "c:\Users\hongj\source\my-projects\edua\server\mappings.txt" -Encoding UTF8
