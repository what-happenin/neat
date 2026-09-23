param (
    [Parameter(Position=0)]
    [ValidateSet("All", "Frontend", "Backend")]
    [string]$Module = "All",

    [switch]$SkipGit = $false
)

# 部署 Neat 项目
# 使用方法:
#   ./deploy-neat.ps1              # 部署全部模块
#   ./deploy-neat.ps1 Frontend     # 仅部署前端
#   ./deploy-neat.ps1 Backend      # 仅部署后端

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $ScriptDir

$ServerIP = "192.168.1.200"
$User = "hongjy"
$RemotePath = "/srv/app/neat"

# 1. Git 操作
if (-not $SkipGit) {
    Write-Host "1. Git: 正在添加并推送更改..."
    git add .
    # 检查是否有需要提交的更改
    if ($(git status --porcelain)) {
        git commit -m "feat: 自动部署更新 $(Get-Date -Format 'yyyy-MM-dd HH:mm')"
        git push
    } else {
        Write-Host "   没有本地更改需要提交。直接执行推送..."
        git push
    }
} else {
    Write-Host "1. Git: 跳过提交/推送 (手动模式)..."
}

# 2. 远程部署
Write-Host "`n2. 远程: 正在部署至 $ServerIP (模块: $Module)..."

# 根据模块构建 Docker 命令
# 注意：移除了 --no-cache 以启用 Docker 分层缓存，提升构建速度
$targetServices = ""
switch ($Module) {
    "Frontend" { $targetServices = "neat-gateway" }
    "Backend"  { $targetServices = "neat-api" }
    "All"      { $targetServices = "neat-gateway neat-api" }
}

# 命令链：
# 1. 启用 BuildKit 引擎
# 2. 进入项目目录
# 3. 强制与 origin/main 同步 (确保代码为最新)
# 4. 执行 Docker Compose 编译并后台启动
$sshCmd = "export DOCKER_BUILDKIT=1 && cd $RemotePath && git fetch --all && git reset --hard origin/main && docker compose up -d --build $targetServices"

Write-Host "   执行命令: $sshCmd"
ssh $User@$ServerIP $sshCmd

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n[成功] 部署完成!"
    Write-Host "  - 站点首页: https://neat.hongjy.cn"
    Write-Host "  - 接口文档: https://neat.hongjy.cn/docs/"
    Write-Host "  - 管理后台: https://neat-admin.hongjy.cn"
} else {
    Write-Host "`n[错误] 部署失败。"
    exit 1
}
