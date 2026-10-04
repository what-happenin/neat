param (
    [Parameter(Position=0)]
    [ValidateSet("All", "Frontend", "Backend")]
    [string]$Module = "All",

    # 目标环境：Prod=生产（默认，行为与旧版一致）；Test=内网测试机
    [ValidateSet("Prod", "Test")]
    [string]$Env = "Prod",

    [switch]$SkipGit = $false
)

# 部署 Neat 项目 —— 【在开发机器（Windows）上运行】
#
# 定位：本脚本是「开发机 → 服务器」的发布入口，与同目录的 update_app.sh 成对使用：
#   - 本脚本（开发机）：校验工作区干净 → git push → SSH 到服务器强制同步并重建容器；
#   - update_app.sh（服务器）：服务器本机 git pull + compose up，用于服务器侧更新。
#
# 环境差异：
#   - 生产（默认）：只用仓库根 docker-compose.yml；
#   - 测试（-Env Test）：额外叠加 deploy/compose/docker-compose.test.yml，
#     承载测试机与生产机的 3 处差异（环境切 Test、网络复用 hub_network、直连暴露 18080/18081）。
#     这些差异已固化进仓库，因此部署时的 git reset --hard 不再会冲掉服务器配置。
#
# 使用方法（在仓库根打开终端执行）:
#   第 1 个位置参数是模块，可省略（默认 All）：
#     All=网关+API 全发（默认） / Frontend=仅网关 / Backend=仅 API
#   -Env 选择目标环境，可省略（默认 Prod）：Prod=生产 / Test=内网测试机
#
#   .\deploy\scripts\deploy-neat.ps1                    # 生产，全部模块
#   .\deploy\scripts\deploy-neat.ps1 Frontend           # 生产，仅前端
#   .\deploy\scripts\deploy-neat.ps1 Backend            # 生产，仅后端
#   .\deploy\scripts\deploy-neat.ps1 -Env Test          # 测试，全部模块
#   .\deploy\scripts\deploy-neat.ps1 Backend -Env Test  # 测试，仅后端
#
# 关于 PowerShell 版本（换机器也不会踩坑）：
#   - 用 Windows 自带的「Windows PowerShell 5.1」即可，本脚本已兼容；
#   - pwsh 是需要另行安装的 PowerShell 7，装了也能跑，但不装毫无影响；
#   - 若提示「无法加载文件…未对文件进行数字签名」，属执行策略限制，执行一次即可：
#       Set-ExecutionPolicy -Scope CurrentUser RemoteSigned

# 脚本位于 deploy/scripts/ 下，上溯两级定位仓库根，确保后续 git 命令作用于正确的工作区
$RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
Set-Location $RepoRoot

# 各环境的服务器连接信息、编排参数与访问入口
$envMap = @{
    Prod = @{
        ServerIP   = "192.168.1.200"
        User       = "hongjy"
        RemotePath = "/srv/app/neat"
        ComposeArg = ""
        Urls       = @(
            "站点首页: https://neat.hongjy.cn",
            "接口文档: https://neat.hongjy.cn/docs/",
            "管理后台: https://neat-admin.hongjy.cn"
        )
    }
    Test = @{
        ServerIP   = "192.168.233.129"
        User       = "hongjy"
        RemotePath = "/home/hongjy/neat"
        ComposeArg = "-f docker-compose.yml -f deploy/compose/docker-compose.test.yml"
        Urls       = @(
            "站点/文档: http://192.168.233.129:18080/",
            "接口文档: http://192.168.233.129:18080/docs/",
            "管理后台: http://192.168.233.129:18081/"
        )
    }
}
$cfg = $envMap[$Env]
$ServerIP = $cfg.ServerIP
$User = $cfg.User
$RemotePath = $cfg.RemotePath
$ComposeArg = $cfg.ComposeArg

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
Write-Host "`n2. 远程: 正在部署至 $ServerIP (环境: $Env, 模块: $Module)..."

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
#    $ComposeArg 仅在测试环境非空，用于叠加测试机的编排覆盖文件
$sshCmd = "export DOCKER_BUILDKIT=1 && cd $RemotePath && git fetch --all && git reset --hard origin/$Branch && docker compose $ComposeArg up -d --build $targetServices"

Write-Host "   执行命令: $sshCmd"
ssh $User@$ServerIP $sshCmd
$deployRc = $LASTEXITCODE

# 3. 结果体检（轮询等待，避免「容器还没起完就判失败」）
#    为什么不能只看 compose 退出码：编排里写死了 container_name，compose 重建容器时要先把旧容器
#    改名腾位，这一步可能撞名并让 compose 返回非 0——但新容器其实已正常替换并跑起来了（实测出现过）。
#    故这里以目标容器的真实状态作为最终判据。
#    为什么要轮询：docker compose up -d 一返回就立刻 inspect 时，容器往往还停在 starting，
#    健康检查尚未通过，此刻体检必然误判失败。这里改为「最多等 120 秒、每 5 秒复查一次」，
#    直到所有目标容器 running 且健康为 healthy/无（未配健康检查）才判通过。
#    注意：刻意只用最简单的 docker inspect 形式（不含 $( ) 与 shell 变量）——复杂命令经
#    PowerShell → ssh 传参时引号会被层层吃掉，导致命令根本没执行（实测踩过这个坑）。
$verifyCmd = "docker inspect --format '{{.Name}} 状态={{.State.Status}} 健康={{if .State.Health}}{{.State.Health.Status}}{{else}}无{{end}}' $targetServices"

Write-Host "`n3. 结果体检（最多等待 120 秒）..."
$deadline = (Get-Date).AddSeconds(120)
$verifyOut = @()
while ($true) {
    $verifyOut = @(ssh $User@$ServerIP $verifyCmd)

    # 判据：至少探测到一个目标容器，且全部 running、健康值不为 starting/unhealthy
    $notRunning = @($verifyOut | Where-Object { $_ -notmatch '状态=running' })
    $unhealthy  = @($verifyOut | Where-Object { $_ -match '健康=(starting|unhealthy)' })
    if ($verifyOut.Count -gt 0 -and $notRunning.Count -eq 0 -and $unhealthy.Count -eq 0) {
        break
    }

    if ((Get-Date) -ge $deadline) {
        break
    }

    Write-Host "  容器尚未就绪，5 秒后复查..." -ForegroundColor DarkGray
    Start-Sleep -Seconds 5
}

$verifyOut | ForEach-Object { Write-Host "  $_" }

$notRunning = @($verifyOut | Where-Object { $_ -notmatch '状态=running' })
$unhealthy  = @($verifyOut | Where-Object { $_ -match '健康=(starting|unhealthy)' })
$deployOk = ($verifyOut.Count -gt 0 -and $notRunning.Count -eq 0 -and $unhealthy.Count -eq 0)

if (-not $deployOk) {
    Write-Host "`n[错误] 部署失败：等待 120 秒后目标容器仍未全部就绪（compose 退出码 $deployRc）。" -ForegroundColor Red
    exit 1
}

if ($deployRc -ne 0) {
    Write-Host "[提示] compose 退出码非 0（多为重建容器时的 container_name 改名冲突），但容器已正常就绪，按成功处理。" -ForegroundColor Yellow
}

Write-Host "`n[成功] 部署完成（$Env 环境）!" -ForegroundColor Green
foreach ($u in $cfg.Urls) {
    Write-Host "  - $u"
}
