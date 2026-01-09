# NEAT 项目代码版本控制与分支管理规范

> **适用范围**: 独立开发者 ~ 5-10人研发团队
> **版本**: V1.0
> **状态**: 草稿 (Draft)

## 1. 核心原则 (Core Principles)

本规范基于 **Git Flow** 的简化版（类 GitHub Flow + Develop），旨在平衡“独立开发的灵活性”与“团队协作的稳定性”。

*   **主干稳定**: `main` 分支永远保持可部署、无故障的状态。
*   **开发隔离**: 所有新功能、修复均在独立分支进行，严禁直接在 `main` 或 `develop` 上直接提交代码。
*   **代码审查**: 所有合并必须通过 Pull Request (PR) / Merge Request (MR) 进行，至少经过一次自我审查（独立开发）或他人审查（团队协作）。
*   **语义化版本**: 严格遵循 SemVer (v1.0.0) 进行版本发布。

---

## 2. 分支模型 (Branching Model)

我们采用双主线 + 辅助分支的策略。

### 2.1 常驻分支 (Protected Branches)

| 分支名 | 权限 | 说明 |
| :--- | :--- | :--- |
| **`main`** | 只读 (Protected) | **生产环境主线**。存放随时可发布到生产环境的代码。仅接受来自 `release/*` 或 `hotfix/*` 的合并。 |
| **`develop`** | 只读 (Protected) | **开发环境主线**。日常开发的集散地。包含最新的功能代码，可能不稳定。所有 `feature/*` 均合并至此。 |

> **独立开发特例**: 如果是单人开发，可省略 `develop` 分支，直接使用 `feature/*` -> `main` 的 GitHub Flow 模式。但建议保留 `develop` 以养成良好习惯。

### 2.2 临时分支 (Temporary Branches)

| 分支类型 | 命名规则 |以此为基准创建 | 合并回 | 说明 |
| :--- | :--- | :--- | :--- | :--- |
| **功能分支** | `feature/<日期/ID>-<简述>` | `develop` | `develop` | 用于开发新功能。 |
| **修复分支** | `bugfix/<日期/ID>-<简述>` | `develop` | `develop` | 用于修复开发阶段发现的 Bug。 |
| **发布分支** | `release/v<版本号>` | `develop` | `main` & `develop` | 准备发布新版本，只修 Bug 不加功能。 |
| **紧急修复** | `hotfix/<日期/ID>-<简述>` | `main` | `main` & `develop` | 修复生产环境紧急 Bug。 |

#### 命名示例
*   **功能**: `feature/20260110-user-login` (推荐使用日期+简述，避免依赖外部工单系统 ID)
*   **修复**: `bugfix/fix-typo`
*   **紧急**: `hotfix/v1.0.1-security-patch`

---

## 3. 工作流详解 (Workflow)

### 3.1 开发新功能 (Feature Development)

1.  **拉取最新代码**:
    ```bash
    git checkout develop
    git pull origin develop
    ```
2.  **创建功能分支**:
    ```bash
    git checkout -b feature/login-module
    ```
3.  **开发与提交**:
    *   遵循[提交信息规范](#4-提交信息规范-commit-message)。
4.  **推送到远程**:
    ```bash
    git push origin feature/login-module
    ```
5.  **发起合并请求 (PR/MR)**:
    *   源分支: `feature/login-module`
    *   目标分支: `develop`
    *   **Team Review**: 团队成员进行 Code Review。
    *   **Merge**: 审查通过后合并，并**删除**功能分支。

### 3.2 发布新版本 (Release)

1.  当 `develop` 分支积累了足够的功能，准备发布 v1.1.0：
    ```bash
    git checkout develop
    git checkout -b release/v1.1.0
    ```
2.  在 `release/v1.1.0` 上进行测试、修复 Bug、更新版本号文档。
3.  **完成发布**:
    *   **Step 1**: 合并到 `main` (发布生产)。
    *   **Step 2**: 打上标签 (Tag)。
        ```bash
        git tag -a v1.1.0 -m "Release v1.1.0"
        git push origin v1.1.0
        ```
    *   **Step 3**: 合并回 `develop` (同步修复)。
    *   **Step 4**: 删除 `release/v1.1.0` 分支。

### 3.3 紧急修复 (Hotfix)

1.  生产环境发现严重 Bug，需要立即修复（基于 v1.1.0）：
    ```bash
    git checkout main
    git checkout -b hotfix/v1.1.1-fix-crash
    ```
2.  修复 Bug 并测试。
3.  **完成修复**:
    *   合并到 `main` 并打 Tag `v1.1.1`。
    *   同时合并回 `develop` (确保开发版也修复了)。
    *   删除 `hotfix` 分支。

---

## 4. 提交信息规范 (Commit Message)

建议采用 **Angular 社区规范**，格式如下：

```text
<type>(<scope>): <subject>
```

### 4.1 Type 类别
*   **feat**: 新功能 (feature)
*   **fix**: 修补 bug
*   **docs**: 文档修改 (documentation)
*   **style**: 格式调整 (不影响代码运行的变动)
*   **refactor**: 重构 (即不是新增功能，也不是修改bug的代码变动)
*   **perf**: 性能优化
*   **test**: 增加测试
*   **chore**: 构建过程或辅助工具的变动

### 4.2 示例
*   `feat(auth): add jwt token validation`
*   `fix(order): fix calculation error in total price`
*   `docs(readme): update deployment steps`

---

## 5. 团队协作建议 (Team Best Practices)

1.  **小步提交**: 尽量保持每个 Commit 颗粒度小，只做一件事。
2.  **勤同步**: 每天开发前先 `git pull origin develop`，减少冲突。
3.  **不要提交配置文件**: 如 `appsettings.Development.json` 或 `.env` (包含密钥的文件)，应放入 `.gitignore`。
4.  **Code Review**:
    *   **独立开发者**: 即使自己写，合并前也建议在网页端看一遍 Diff，常能发现拼写错误或调试代码。
    *   **团队**: 评论要友善且具体，不仅指出问题，最好提供改进建议。

---

## 6. 参考资料

*   [GitHub Flow 官方文档](https://docs.github.com/get-started/quickstart/github-flow)
*   [Atlassian Git Flow 教程](https://www.atlassian.com/git/tutorials/comparing-workflows/gitflow-workflow)
*   [Conventional Commits (提交规范)](https://www.conventionalcommits.org/)
