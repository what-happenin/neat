# 🚀 进阶篇：自动化脚本与核心分支策略（感觉不太适合）

本文档是对 [02-project-template-sop.md](file:///c:/Users/hongj/source/my-projects/neat/docs/03-organized/project/02-project-template-sop.md) 的补充与进阶回答。
针对你提出的 **“脚本自动化”**、**“分支维护模式”** 以及 **“新项目后续升级”** 三大核心疑问，提供更深度的解决方案。

---

## 疑问 1：能否用脚本自动化“裁剪”过程？

**答案：可以，但建议“半自动化”。**

完全自动化（一键生成）非常困难，因为 C# 是强类型语言，删除文件后，`DbContext`、`Program.cs`、`AutoMapper` 等文件里的代码引用会报错，必须修改文件内容。

### 推荐方案：PowerShell 文件清理脚本 + 手动修复引用

我们可以写一个脚本，**只保留**你指定的“底座目录”，强制删除其他所有业务目录。

#### 🛠️ 脚本思路 (draft-prune.ps1)
此脚本采用 **Allowlist (白名单)** 模式。你只需要维护一份“底座清单”，脚本会删除清单以外的所有文件夹。

```powershell
# ⚠️ 伪代码示例 - 运行前请务必 Commit

$BasePath = "C:\Users\hongj\source\my-projects\neat\server"

# 1. 定义白名单 (Core Modules)
# 这些是我们要保留的“底座”
$AllowedControllers = @("System", "Manager", "OAuth", "Member", "Payment")
$AllowedEntities    = @("System", "Manager", "Member", "Payment")

# 2. 清理 Controllers
$ControllerPath = "$BasePath\API\Controllers"
Get-ChildItem $ControllerPath -Directory | ForEach-Object {
    if ($AllowedControllers -notcontains $_.Name) {
        Write-Host "🗑️ Deleting Business Controller: $($_.Name)"
        Remove-Item $_.FullName -Recurse -Force
    }
}

# 3. 清理 Entities
$EntityPath = "$BasePath\Model\Entities"
Get-ChildItem $EntityPath -Directory | ForEach-Object {
    if ($AllowedEntities -notcontains $_.Name) {
        Write-Host "🗑️ Deleting Business Entity: $($_.Name)"
        Remove-Item $_.FullName -Recurse -Force
    }
}

# ... 同理处理 Services, Client Views 等
```

#### ⚖️ 优缺点
*   **优点**：速度快，不会漏删文件。下次只需要更新脚本里的白名单即可。
*   **痛点**：脚本跑完后，项目**一定无法编译**。你需要手动打开 `AppDbContext.cs` 删除报错的 `DbSet<xxx>`，以及 `Program.cs` 里的服务注册。

---

## 疑问 2：有没有更好的方式？(推荐：Core 分支策略)

你提到的 **“保留底座分支 -> 更新 -> 合并到 Main”** 的思路，在软件工程中被称为 **Upstream/Downstream (上游/下游)** 模式。
这比“先做完再裁剪”更高级，也更专业。如果你能养成习惯，这确实是**更好**的方式。

### 🔄 方案对比

| 特性 | 方案 A：裁剪法 (当前 SOP) | 方案 B：核心分支法 (Upstream) |
| :--- | :--- | :--- |
| **工作流** | 先在 Main 随意开发，定期“大扫除”生成模板 | 先在 Core 分支开发通用功能，再合并到 Main 开发业务 |
| **模板来源** | 每次裁剪后的产物 | `Core` 分支本身 |
| **心智负担** | **低**。写代码时不用想“这是通用的吗？” | **中**。写代码前要想“这个功能是通用的吗？是的话切分支” |
| **代码质量** | 容易残留垃圾代码 | 底座永远纯净 |
| **适用人设** | 业务优先型、快速迭代型 | 架构师型、洁癖型 |

### ✅ 推荐流程 (如果你选择方案 B)

1.  **建立分支结构**：
    *   `core` 分支：**永远只放** System, Auth, RBAC 等通用底座代码。
    *   `main` 分支：**基于 core**，包含 Neat 的具体业务（DataOrg, Learning...）。

2.  **日常开发规则**：
    *   场景 1：修一个 **Login Bug**（通用）
        *   👉 `git checkout core` -> Fix -> Commit -> `git checkout main` -> `git merge core`
    *   场景 2：开发 **课程功能**（业务）
        *   👉 `git checkout main` -> Dev -> Commit

3.  **生成模板**：
    *   不需要裁剪！`core` 分支本身就是随时可用的模板。

---

## 疑问 3：新项目 (如 Train) 以后要不要合并底座更新？

**结论：强烈建议“脱钩”，不要合并。**

### ❌ 为什么不要合并？(The "Merge Hell")
假设你用模板创建了 `Train` 项目，并在 `Train` 里修改了 `User` 表（加了字段）。
三个月后，你的 `Neat-Core` 升级了 `User` 表（改了类型）。
当你尝试 `git merge` 时，会发生极其复杂的冲突。解决这些冲突的时间，通常比你直接把新功能代码 Copy 过去还要长。

对于个人开发者/小团队，**源码级合并**是成本极高的陷阱。

### ✅ 正确的维护姿势：独立演化 + 关键补丁

1.  **独立演化 (Detach)**：
    *   一旦 `Train` 项目从模板生成，它就有了自己的生命。
    *   不要尝试保持它和 `Neat` 同步。
    *   `Neat` 升级了 .NET 9，`Train` 如果没需求，就留在 .NET 8。

2.  **关键补丁 (Cherry-Pick / Manual)**：
    *   如果 `Neat` 发现了一个**致命安全漏洞**（比如 JWT 验证绕过）。
    *   做法：在 `Train` 项目中，参考 `Neat` 的修复代码，**手动修改**。

3.  **未来的终极方案 (NuGet)**：
    *   如果你真的希望所有项目能无痛升级底座。
    *   唯一的解法是：**将底座封装成 NuGet 包** (`Neat.Core.dll`)。
    *   新项目引用 DLL，不包含源码。升级只需 `Update-Package`。
    *   *注：这对目前阶段的你来说，工程复杂度过高，暂不推荐。*

---

## 📝 最终建议

结合你的现状（个人开发、追求效率、Neat 是活体）：

1.  **关于分支**：试行 **“核心分支策略 (Scheme B)”**。
    *   现在就去建一个 `core` 分支，把业务代码删干净。
    *   以后修通用 Bug 强迫自己切回 `core` 修。
    *   这样你就再也不用写“裁剪脚本”了。

2.  **关于新项目**：
    *   **Clone & Forget**。
    *   生成新项目后，切断与模板的联系，独立发展。
    *   不要为了“技术洁癖”去强行同步，那是大公司几百人团队才需要的基建工作。
