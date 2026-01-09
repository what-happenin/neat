
$entitiesModules = @("Apply", "Article", "Learning", "Manager", "Member", "Order", "System", "Testing")
$dtosModules = @("Apply", "Article", "Common", "Config", "Learning", "Login", "Manager", "Member", "Order", "System", "Testing")

# IServices GlobalUsings.cs
$iservicesPath = "c:\Users\hongj\source\my-projects\edua\server\IServices\GlobalUsings.cs"
$content = @"
// Auto-generated GlobalUsings for IServices
global using Model.Entities;
global using Model.Abstractions.Entities;
global using Model.Dtos;
global using Model.Abstractions.Dtos;
"@

foreach ($mod in $entitiesModules) {
    $content += "`r`nglobal using Model.Entities.$mod;"
}
foreach ($mod in $dtosModules) {
    $content += "`r`nglobal using Model.Dtos.$mod;"
}

$content | Set-Content $iservicesPath -Encoding UTF8
Write-Host "Created $iservicesPath"
