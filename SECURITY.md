# 安全策略 (Security Policy)

## 支持范围 (Supported Versions)

| 版本 | 支持 |
| :--- | :--- |
| `main` 分支最新版本 | ✅ 接收安全报告 |
| `dev` 分支 | ✅ 接收安全报告 |
| 低于最新 Release 的历史版本 | ❌ 不再修补，建议升级到最新版 |

## 报告漏洞 (Reporting a Vulnerability)

**请不要通过公开 Issue 报告安全漏洞。**

发现安全问题时，请通过 GitHub 仓库的 **Security → Report a vulnerability**（私密漏洞报告）提交：

<https://github.com/what-happenin/neat/security/advisories/new>

报告请包含：

| 项 | 说明 |
| :-- | :-- |
| **漏洞类型** | 如 SQL 注入 / 越权 / 认证绕过 / 信息泄露 |
| **影响范围** | 受影响的模块、接口或文件路径 |
| **复现步骤** | 完整的请求示例或操作流程 |
| **影响评估** | 危害程度与前置条件 |
| **环境信息** | .NET 版本、部署方式（Docker / 裸机）、数据库版本 |

## 处置流程 (Process)

1. **确认收到**：维护者会在 3 个工作日内确认已收到报告。
2. **评估**：评估影响范围与修复优先级。
3. **修复**：确认漏洞后发布修复版本，并在 Release Notes 与本仓库更新日志中说明。
4. **致谢**：如报告者愿意，将在修复说明中公开致谢。

> 我们会尽力在 30 天内给出修复或缓解方案；若需要更长时间，会同步说明原因。

## 默认安全性 (Security by Default)

Neat 作为开发底座，默认提供以下安全能力，使用方仍需按自身场景加固：

| 能力 | 说明 |
| :-- | :-- |
| 权限授权 | 基于 `RoleClaim`（`ClaimType = "Permission"`）的功能权限校验 |
| 数据权限 | 行级数据权限过滤（All / Self / Org / OrgAndChild / Custom 五种模式） |
| 审计注入 | `CreatedBy/Time`、`ModifiedBy/Time` 由 EF Core 拦截器自动注入 |
| 限流 | 内置 `System.Threading.RateLimiting` 限流器，全局 + 端点两级 |
| 快速失败 | JWT 密钥缺失或短于 32 字节、数据库连接串缺失时启动即失败 |

## 部署注意 (Deployment Notes)

> ⚠️ **种子账号策略**：基线管理账号（`superadmin` / `admin` / `operator` / `auditor`，初始密码 `Qwe!23`，数据权限为全局）**仅**在 `Development` 环境创建，非开发环境不会灌入弱口令管理账号，生产部署需自行创建管理员账号并使用强随机密码。仅 `demo`（只读演示账号）在全环境创建，用于生产演示站，无增删改权限。详见[快速开始](../../clients/docs/guide/intro/快速开始.md)。

其他部署安全检查：

- `.env`（含 `DB_PASSWORD`、`JWT_SECRET_KEY`）已被 `.gitignore` 忽略，**严禁提交**。
- 生产环境请使用强随机的 JWT 密钥，不要沿用文档示例值。
- 数据库连接串建议开启加密（`Encrypt=True`）。
