# scripts 目录索引

本目录存放**仓库级工具脚本**，按「运行位置」分为五个子目录。脚本不参与后端编译；
其中只有 `build/` 下的脚本会随 gateway 镜像一起构建。

## 目录结构

```text
scripts/
├── build/      # 构建期门禁：构建流水线执行，需拷入镜像
├── ci/         # 全量门禁编排：本地与 CI 共用同一入口，不进镜像
├── compliance/ # 合规审计：依赖许可证扫描（本地/发布前复核，不进镜像）
├── docs/       # 文档维护：本地一次性执行
├── template/   # 模板剪裁：本地一次性执行
└── test/       # 测试入口：本地/CI 按需执行，不进镜像
```

## 脚本清单

| 脚本 | 用途 | 运行位置 | 引用点 |
| :--- | :--- | :--- | :--- |
| `build/check-docs.mjs` | 文档死链与 index.md 门禁 | 构建期（本地 + 镜像） | `clients/docs/package.json`、`deploy/nginx/Dockerfile` |
| `ci/run-all-checks.ps1` | 门禁总入口：后端编译 + 后端测试 + 前端校验 + 文档校验 | 本地 / CI | `.github/workflows/ci.yml` |
| `compliance/scan-licenses.mjs` | 扫描 NuGet + npm 全量依赖许可证，产出风险分级台账 | 本地一次性/发布前复核 | `NOTICE`、`clients/docs/ops/compliance/许可证台账.md` |
| `compliance/bench-baseline.mjs` | 核心接口（登录/用户列表/角色授权/仪表盘）p95 性能基线采样 | 本地一次性/发版前复测 | `clients/docs/ops/compliance/性能基线.md` |
| `test/run-smoke.ps1` | 后端冒烟子集（UnitTests 全量 + IntegrationTests 的 `Category=Smoke`） | 本地 / CI | `ci/run-all-checks.ps1` |
| `docs/fix-links.mjs` | 按 rename-map 批量修正文档链接 | 本地一次性 | 无（历史迁移辅助） |
| `docs/standardize-filenames.mjs` | 文档文件名去数字前缀 | 本地一次性 | 无（历史迁移辅助） |
| `template/prune_template.py` | 按白名单剪裁底座模板 | 本地一次性 | `clients/docs/architecture/template/` |
| `template/test-template-fence.ps1` | 模板边界测试围栏入口 | 本地一次性 | `server/tests/UnitTests/Architecture/` |

## 新增脚本的约定

- 先判断**运行位置**：构建期进 `build/`；门禁编排进 `ci/`；测试入口进 `test/`；文档维护进 `docs/`；模板相关进 `template/`；合规审计进 `compliance/`。
- 构建期脚本若被 `package.json` / `Dockerfile` 引用，**移动时必须同步改引用点**——`build/` 下的脚本会被 `COPY` 进镜像。
- 脚本内若用 `__dirname` 拼相对路径，**子目录层级变化会改变解析结果**，移动后需相应调整（如 `check-docs.mjs` 从 `scripts/` 移入 `scripts/build/` 后，上溯层级由一级改为两级）。
- 会**改写文件**的脚本（`docs/` 下两个），其默认目标目录应保持可预期；首次运行建议先加 `--dry-run` 预览。
- **PowerShell 脚本含中文时必须保存为带 BOM 的 UTF-8**：Windows PowerShell 5.1 无 BOM 时会按 ANSI 解码，
  中文会变成乱码并可能引发语法错误（`ci/run-all-checks.ps1` 曾因此报 `Array index expression is missing`）。
