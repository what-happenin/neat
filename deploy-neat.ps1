# Deploy Neat Project
# Usage: ./deploy-neat.ps1

$ServerIP = "192.168.1.200"
$User = "hongjy"
$RemotePath = "/srv/app/neat"

Write-Host "1. Committing changes (Optional)..."
# git add .
# git commit -m "feat: auto deploy update"
# git push
Write-Host "Skipping git commit/push (Manual step required if changes need to be saved)."

Write-Host "`n2. Deploying to Server ($User@$ServerIP)..."

# SSH Command to pull and rebuild
# Enable BuildKit for faster builds
# Use --no-cache for neat-gateway to ensure docs are rebuilt correctly
$sshCmd = "export DOCKER_BUILDKIT=1 && cd $RemotePath && git pull && docker compose build --no-cache neat-gateway && docker compose up -d --build neat-gateway neat-api"

# Execute SSH
ssh $User@$ServerIP $sshCmd

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nDone! Visit:"
    Write-Host "  - Web: https://neat.hongjy.cn"
    Write-Host "  - Docs: https://neat.hongjy.cn/docs/"
    Write-Host "  - Admin: https://neat-admin.hongjy.cn"
} else {
    Write-Host "`nDeployment failed."
}
