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
# 刻意不再执行 `git add .` 与自动提交：
#   旧版无条件全量暂存 + 自动 commit，是 28MB 用户上传物与 10MB 数据库备份被提交进仓库的直接原因，
#   且会产生 "feat: 自动部署更新 <日期>" 这类无法回溯的提交信息。
# 现在只推送【已存在的提交】，提交这一步交回人工。
$Branch = (git rev-parse --abbrev-ref HEAD).Trim()

if (-not $SkipGit) {
    # 工作区必须干净：否则未提交的改动不会被部署，容易造成“部署了但没生效”的错觉
    if ($(git status --porcelain)) {
        Write-Host "[中止] 工作区存在未提交的改动，请先自行 review 并提交后再部署。" -ForegroundColor Red
        git status --short
        exit 1
    }

    if ($Branch -ne "main") {
        Write-Host "[警告] 当前分支为 $Branch（非 main），将部署该分支到服务器。" -ForegroundColor Yellow
    }

    Write-Host "1. Git: 推送分支 $Branch 的已有提交..."
    git push origin $Branch
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[中止] git push 失败。" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "1. Git: 跳过推送 (手动模式)，将部署本地分支 $Branch 对应的远端状态..."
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
# 3. 强制与 origin/<当前分支> 同步
#    ——旧版写死 origin/main，而上面 push 的是当前分支，从 feature 分支部署会静默部署到 main 的旧代码
# 4. 执行 Docker Compose 编译并后台启动
$sshCmd = "export DOCKER_BUILDKIT=1 && cd $RemotePath && git fetch --all && git reset --hard origin/$Branch && docker compose up -d --build $targetServices"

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
