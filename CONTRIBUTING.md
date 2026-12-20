# 贡献指南 (Contributing)

感谢你愿意为 Neat 贡献代码。Neat 是一个 **.NET 10 + Vue 3 的全栈开发底座**，我们希望它保持「轻量、可裁剪、工程纪律清晰」这三个特质。

> **一句话原则**：任何改动都要让「构建 + 核心业务链路」保持可验证。

---

## 1. 环境准备

| 组件 | 版本 |
| :-- | :-- |
| .NET SDK | `10.0.x`（精确版本见 `server/global.json`） |
| Node.js | `20+`（推荐 22 LTS） |
| pnpm | `10`（**不要用 npm / yarn**，lockfile 为 v9.0） |
| Docker Desktop | 任意近期版本（提供 SQL Server 2019） |

```bash
git clone https://github.com/what-happenin/neat.git
cd neat
corepack enable          # 启用 pnpm
```

完整启动步骤见[快速开始](./clients/docs/guide/intro/快速开始.md)。

---

## 2. 分支策略

> 完整规则见[Git 工作流指南](./clients/docs/architecture/standards/Git工作流指南.md)。

仓库采用 **`main` + `dev` 双主线**：

| 分支 | 用途 |
| :-- | :-- |
| `main` | 生产主线，始终可部署。只接受来自 `release/*` 或 `hotfix/*` 的合并 |
| `dev` | 开发主线，日常开发的集散地。所有 `feat/*`、`fix/*` 合并至此 |

临时分支使用**目标版本号**命名（不用日期、不用工单号）：

| 类型 | 命名 | 基于 | 合并到 |
| :-- | :-- | :-- | :-- |
| 功能 | `feat/v<版本号>-<简述>` | `dev` | `dev` |
| 修复 | `fix/v<版本号>-<简述>` | `dev` | `dev` |
| 发布 | `release/v<版本号>` | `dev` | `main` & `dev` |
| 紧急修复 | `hotfix/v<版本号>-<简述>` | `main` | `main` & `dev` |

示例：`feat/v0.1.12-user-login`、`fix/v0.1.12-token-expiry`。

> ❌ **严禁**直接在 `main` 或 `dev` 上提交代码；❌ 不要用 `feat/login`、`feat/20260110-login` 这类命名。

---

## 3. 提交信息规范

采用 [Conventional Commits](https://www.conventionalcommits.org/)：

```text
<type>(<scope>): <subject>
```

| Type | 用途 |
| :-- | :-- |
| `feat` | 新功能 |
| `fix` | 缺陷修复 |
| `docs` | 文档修改 |
| `refactor` | 重构（不改行为） |
| `perf` | 性能优化 |
| `test` | 测试 |
| `chore` | 构建 / 工程化 / 辅助工具 |

示例：

- `feat(auth): 新增角色权限声明种子`
- `fix(admin): 修 pnpm12 allowBuilds 导致的构建失败`
- `docs(readme): 更新部署步骤`

> 小步提交：一个 commit 只做一件事。

---

## 4. 代码规范

按技术栈就近取用（SSOT 在文档站 `clients/docs/architecture/standards/`）：

| 领域 | 规范文档 |
| :-- | :-- |
| 后端分层 / 命名 / 异常 | [代码开发规范](./clients/docs/architecture/standards/代码开发规范.md) |
| 模块化与架构边界 | [模块化与架构规范](./clients/docs/architecture/standards/模块化与架构规范.md) |
| 实体与数据建模 | [实体与数据建模规范](./clients/docs/architecture/standards/实体与数据建模规范.md) |
| API 设计 | [API 设计规范](./clients/docs/architecture/standards/API设计规范.md) |
| 配置管理 | [配置管理规范](./clients/docs/architecture/standards/配置管理规范.md) |
| 文档治理 | [文档治理规范](./clients/docs/architecture/standards/文档治理规范.md) |
| 域与模块裁剪 | [域与模块裁剪约定](./clients/docs/architecture/standards/域与模块裁剪约定.md) |

### 几条硬红线

| 红线 | 说明 |
| :-- | :-- |
| **Migrations 只增不改** | `server/src/DataAccess/Migrations/` 是演进史，新增迁移，禁止改动历史迁移 |
| **审计字段不手动赋值** | `CreatedBy/Time`、`ModifiedBy/Time` 由 `AuditInterceptor` 自动注入 |
| **不手改生成代码** | `clients/admin/src/api/generated/` 下的接口代码由 openapi-generator 生成，改完后端 Swagger 需重新生成覆盖 |
| **不硬编码密钥** | 连接串、JWT 密钥、AccessKey 一律走配置或环境变量 |
| **写接口挂权限** | Controller 写操作需挂 `[PermissionAuthorize]` 并配对应权限码 |

---

## 5. 提交前自查

提交钩子只对「暂存的前端文件」跑 ESLint（保证提交速度），完整校验请手动执行或交给 CI：

```powershell
powershell -File scripts/ci/run-all-checks.ps1   # 后端编译 + 后端测试 + 前端校验 + 文档站校验
```

推送前自查：

- [ ] 后端 `dotnet build` 通过（0 警告 0 错误）
- [ ] 前端 `pnpm build` 通过
- [ ] 涉及数据库变更：新增迁移脚本，未改历史迁移
- [ ] 新增 / 修改接口已同步更新文档（目录 / 接口 / 命令 / 配置）
- [ ] 未提交 `.env`、`appsettings.Local.json`、`neat-secrets.md` 等敏感文件
- [ ] 重构类改动已做回归确认（现有功能不回退）

---

## 6. Pull Request

1. 从 `dev` 切出符合命名规范的分支，完成开发。
2. 推送后向 `dev` 发 PR，填写 PR 模板（变更内容 / 影响范围 / 验证方式 / 自查清单）。
3. 保持 `main` 与 `dev` 为受保护分支，PR 合并需通过 CI 校验。

---

## 7. 报告问题

- **缺陷**：用 `Bug 报告` Issue 模板，务必给出可复现步骤与环境信息。
- **功能建议**：用 `功能建议` Issue 模板，先说问题再说方案。
- **使用疑问**：用 `使用问题` Issue 模板，附上报错与已尝试的做法。
- **安全漏洞**：**不要公开 Issue**，按 [SECURITY.md](./SECURITY.md) 走私密漏洞报告。

---

## 8. 许可证

提交贡献即表示你同意你的代码以 **MIT 协议**开源（详见 [LICENSE](./LICENSE)）。