
$entitiesModules = @("Apply", "Article", "Learning", "Manager", "Member", "Order", "System", "Testing")
$dtosModules = @("Apply", "Article", "Common", "Config", "Learning", "Login", "Manager", "Member", "Order", "System", "Testing")

# 1. DBFactory GlobalUsings.cs
$dbFactoryPath = "c:\Users\hongj\source\my-projects\edua\server\DBFactory\GlobalUsings.cs"
$dbFactoryContent = @"
// Auto-generated GlobalUsings for Entities
global using Model.Entities;
global using Model.Abstractions.Entities;
"@
foreach ($mod in $entitiesModules) {
    $dbFactoryContent += "`r`nglobal using Model.Entities.$mod;"
}
$dbFactoryContent | Set-Content $dbFactoryPath -Encoding UTF8
Write-Host "Created $dbFactoryPath"

# 2. Services GlobalUsings.cs
$servicesPath = "c:\Users\hongj\source\my-projects\edua\server\Services\GlobalUsings.cs"
$servicesContent = Get-Content $servicesPath -Encoding UTF8 -Raw
# Add missing modules if not present
foreach ($mod in $entitiesModules) {
    if ($servicesContent -notmatch "using Model.Entities.$mod") {
        $servicesContent += "`r`nglobal using Model.Entities.$mod;"
    }
}
foreach ($mod in $dtosModules) {
    if ($servicesContent -notmatch "using Model.Dtos.$mod") {
        $servicesContent += "`r`nglobal using Model.Dtos.$mod;"
    }
}
$servicesContent | Set-Content $servicesPath -Encoding UTF8
Write-Host "Updated $servicesPath"

# 3. API GlobalUsings.cs
$apiPath = "c:\Users\hongj\source\my-projects\edua\server\API\GlobalUsings.cs"
$apiContent = Get-Content $apiPath -Encoding UTF8 -Raw
# Add missing modules if not present
foreach ($mod in $entitiesModules) {
    if ($apiContent -notmatch "using Model.Entities.$mod") {
        $apiContent += "`r`nglobal using Model.Entities.$mod;"
    }
}
foreach ($mod in $dtosModules) {
    if ($apiContent -notmatch "using Model.Dtos.$mod") {
        $apiContent += "`r`nglobal using Model.Dtos.$mod;"
    }
}
$apiContent | Set-Content $apiPath -Encoding UTF8
Write-Host "Updated $apiPath"
