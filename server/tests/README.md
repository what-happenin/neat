# tests

`server/tests/` 下的测试工程与运行说明。**约定与约束以 [测试规范](../../clients/docs/architecture/standards/测试规范.md) 为准**，本文件只讲"怎么跑起来"。

## 工程

| 工程 | 内容 | 需要数据库 |
| :--- | :--- | :--- |
| `UnitTests` | 纯逻辑单测 + 架构围栏（`Architecture/`） | 否 |
| `IntegrationTests` | Web 全链路集成测试（真实 SQL Server） | 是 |

## 运行

```bash
# 冒烟子集（日常回归首选）
dotnet test server/tests/IntegrationTests/IntegrationTests.csproj --filter "Category=Smoke"

# 全量
dotnet test server/Neat.sln
```

Windows 下也可用脚本（等价于冒烟子集）：`powershell -File scripts/test/run-smoke.ps1`

## 测试库

- 默认使用 LocalDB：`Server=(localdb)\MSSQLLocalDB;Database=Neat_Test`（无需额外配置）。
- 容器或共享库场景用环境变量覆盖：`NEAT_TEST_DB="server=...;database=Neat_Test;uid=...;pwd=..."`
- **不要指向开发库**。若提示"测试库结构过期"，说明测试库是旧迁移集残留，删除该库后重跑即可（迁移会自动重建）。

## 注意

- 运行前请**停止本地正在运行的服务实例**：`dotnet test` 会先构建 `src/Web`，而运行中的 Web 进程锁住 `src/Web/bin` 时会直接报 MSB3021/MSB3027。
- 集成测试**必须串行**（`AssemblyInfo.cs` 已关闭并行），且每个用例结束回滚事务——因此用例之间不应存在数据依赖。
- 运行 `UnitTests` 请使用**默认输出目录**；构建到临时目录会让 `Architecture/` 围栏测试因找不到仓库根而失败。
- 每个测试类各自启动一个宿主（`IClassFixture<NeatTestFactory>`），进程内缓存（权限缓存、踢出时间戳、登录失败计数）不跨测试类共享，但**跨同一测试类的用例是共享的**——涉及这些状态的用例需在 `finally` 中显式恢复。
