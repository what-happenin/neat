
$ErrorActionPreference = "Stop"

Write-Host "Building solution..."
dotnet build c:\Users\hongj\source\my-projects\edua\server\edua.sln
if ($LASTEXITCODE -ne 0) { Write-Error "Build failed"; exit 1 }

Write-Host "Dropping database..."
dotnet ef database drop -f -p c:\Users\hongj\source\my-projects\edua\server\DBFactory\DBFactory.csproj -s c:\Users\hongj\source\my-projects\edua\server\API\API.csproj
# Exit code might be non-zero if DB doesn't exist, so we ignore it or check specifically. But usually drop -f handles it.
# However, if it fails due to compilation error (which shouldn't happen if build passed), we want to know.

Write-Host "Adding Initial migration..."
dotnet ef migrations add Initial -p c:\Users\hongj\source\my-projects\edua\server\DBFactory\DBFactory.csproj -s c:\Users\hongj\source\my-projects\edua\server\API\API.csproj
if ($LASTEXITCODE -ne 0) { Write-Error "Migration add failed"; exit 1 }

Write-Host "Updating database..."
dotnet ef database update -p c:\Users\hongj\source\my-projects\edua\server\DBFactory\DBFactory.csproj -s c:\Users\hongj\source\my-projects\edua\server\API\API.csproj
if ($LASTEXITCODE -ne 0) { Write-Error "Database update failed"; exit 1 }

Write-Host "All done!"
