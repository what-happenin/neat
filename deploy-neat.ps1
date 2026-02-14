param (
    [Parameter(Position=0)]
    [ValidateSet("All", "Frontend", "Backend")]
    [string]$Module = "All",
    
    [switch]$SkipGit = $false
)

# Deploy Neat Project
# Usage: 
#   ./deploy-neat.ps1              # Deploy All
#   ./deploy-neat.ps1 Frontend     # Deploy Frontend only
#   ./deploy-neat.ps1 Backend      # Deploy Backend only

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $ScriptDir

$ServerIP = "192.168.1.200"
$User = "hongjy"
$RemotePath = "/srv/app/neat"

# 1. Git Operations
if (-not $SkipGit) {
    Write-Host "1. Git: Adding and Pushing changes..."
    git add .
    # Check if there are changes to commit
    if ($(git status --porcelain)) {
        git commit -m "feat: auto deploy update $(Get-Date -Format 'yyyy-MM-dd HH:mm')"
        git push
    } else {
        Write-Host "   No local changes to commit. Pushing anyway..."
        git push
    }
} else {
    Write-Host "1. Git: Skipping commit/push (Manual mode)..."
}

# 2. Remote Deployment
Write-Host "`n2. Remote: Deploying to $ServerIP (Module: $Module)..."

# Construct Docker commands based on module
# Note: Removed --no-cache to enable Docker Layer Caching for faster builds
$targetServices = ""
switch ($Module) {
    "Frontend" { $targetServices = "neat-gateway" }
    "Backend"  { $targetServices = "neat-api" }
    "All"      { $targetServices = "neat-gateway neat-api" }
}

# Command chain:
# 1. Enable BuildKit
# 2. Go to dir
# 3. Force sync with origin/main (Ensure code is up-to-date)
# 4. Touch file to force cache invalidation (Docker caching issue workaround)
# 5. Docker Compose Build (No Cache) & Up
$sshCmd = "export DOCKER_BUILDKIT=1 && cd $RemotePath && git fetch --all && git reset --hard origin/main && touch clients/web/components/common/PageFooter.vue && docker compose build --no-cache $targetServices && docker compose up -d $targetServices"

Write-Host "   Executing: $sshCmd"
ssh $User@$ServerIP $sshCmd

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n[SUCCESS] Deployment finished!"
    Write-Host "  - Web: https://neat.hongjy.cn"
    Write-Host "  - Docs: https://neat.hongjy.cn/docs/"
    Write-Host "  - Admin: https://neat-admin.hongjy.cn"
} else {
    Write-Host "`n[ERROR] Deployment failed."
    exit 1
}
