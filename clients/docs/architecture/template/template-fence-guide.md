---
title: 模板剪裁架构测试围栏
order: 3
lastUpdated: true
tags: [template, 架构测试, 围栏, 剪裁, xUnit]
summary: "把底座剪裁从『文档约束 + 脚本执行』升级为『文档 + 脚本 + 测试围栏』三层机制：用最朴素的 xUnit 断言把模板边界围成可回归的自动验证闭环。"
---

# 模板剪裁架构测试围栏

Neat 的底座剪裁原本只有两层：一是**文档层**（白名单、边界说明、目录结构文档约束口径），二是**脚本层**（`scripts/template/prune_template.py` 实施剪裁、清理中央引用、执行编译校验）。这套机制能工作，但摩擦偏高——边界若被代码慢慢侵蚀，往往要等脚本执行或编译失败才暴露。

> **一句话结论**：在「文档 + 脚本」之上补一层**架构测试围栏**，让「可剪裁性」变成可执行、可验证、可回归的自动断言，而不是只靠文档记忆与人工自觉。

---

## 1. 三层围栏设计

### 1.1 第一层：原仓架构围栏测试

放在 `server/tests/UnitTests/Architecture/`。定位是快速、不依赖真实启动，主要检查路径、命名、引用与边界约束。

- **白名单域断言**：`server/src/Domain/Entities` 下的公开保留域必须落在 `KEEP_DOMAINS` 内；不应保留的业务域不得被误加入「必须保留列表」，且保留域名单与测试常量保持一致。
- **模板出口目录断言**：`server/src/Services` 必须存在 `Modules/` 与 `Shared/`；`BackgroundJobs` 只能位于 `Services/Shared/BackgroundJobs`，不得回到 `Services` 根下。
- **中央引用断言**：扫描 `AppDbContext.cs`、`Services/GlobalUsings.cs`、`Web/Program.cs` 等关键中央文件，检查是否残留已退出模板主线的模块引用、不该保留的 `Add{Module}Module()`、旧路径或旧命名空间。
- **公开边界断言**：`clients/web` 不纳入模板；`Payment` 整体不进入模板出口；测试产物、日志产物、运行时上传目录不得成为模板依赖前提。

### 1.2 第二层：剪裁结果验证测试

这一层实际执行剪裁再验证结果：

- **产物结构断言**：剪裁结果只保留允许的项目与目录，应移除的业务模块确实消失，`server/src`、`clients/admin`、`clients/docs` 等保留结构完整。
- **非法痕迹断言**：扫描剪裁结果是否残留 `DTcms` / `dtcms` 等已退出模板主线的旧业务命名与旧控制器 / 服务 / Seeder 引用。
- **可编译断言**：对剪裁结果执行 `dotnet build` 与 `pnpm build`，把「脚本跑完能编译」从脚本末尾的附带动作提升为正式验收的一部分。

执行入口可复用 `python scripts/template/prune_template.py --dry-run` 或专用模板变体验证入口，在临时目录 / 变体目录生成结果后再断言。

### 1.3 第三层：最小冒烟验证

放在 `server/tests/IntegrationTests/Template/`。不追求完整业务回归，只追求模板出口最小可用：进程能启动、核心公开模块的健康接口可访问、`System / Manager / OAuth / Notification / OpenApi` 的最小基础链路可用，且不为已退出主线的模块建立新的回归负担。

---

## 2. 核心原则 (Principles)

- **文档是说明书，测试才是围栏**：文档继续负责解释边界、说明口径、给人读；测试负责自动检查、阻止越界、给机器判定。
- **围栏优先检查边界，而非业务对错**：重点是哪些域允许存在、哪些路径允许出现、哪些引用不允许残留、剪裁结果是否仍可编译可运行。
- **必须低摩擦**：直接复用 `dotnet test`，断言尽量简单直白；能靠文件系统 / 代码文本 / 编译结果完成的，不优先上复杂 AST 平台。
- **必须围住产物**：既测原仓是否保持可剪裁状态，也测剪裁产物是否真的符合模板目标。

> **要点**：先用最朴素的测试把模板边界围起来，先把「可剪裁」变成可回归，再考虑更重的精细分析。

---

## 3. 落地方式 (How to Apply)

优先使用现有 `xUnit` + 文件系统扫描 + 文本断言 + 子进程调用脚本，不引入重量级架构分析依赖。建立专门测试分类 `UnitTests/Architecture/` 与 `IntegrationTests/Template/`，与普通业务测试区分，便于后续统一过滤执行。

统一执行入口（便于开发、AI 与后续 CI 调用）：

```powershell
dotnet test server/Neat.sln --filter "Category=TemplateFence"
```

可直接复用的资源：`scripts/template/prune_template.py`、《剪裁白名单与目录结构》、`scripts/template/variants/`、`server/tests/UnitTests`、`server/tests/IntegrationTests`——已足够支撑第一版围栏。

---

## 4. 达标口径 (Definition of Done)

当出现以下情况时测试应主动失败：新增了不应进入模板主线的模块残留、`BackgroundJobs` 被放回错误位置、中央文件重新引用已退出模板的模块、剪裁结果仍残留禁止的旧标识、模板出口缺失必要保留结构。

围栏应满足维护成本可接受：新增规则容易加、失败原因容易看懂、不要求维护者先理解一整套复杂框架。

---

**结论**：NEAT 底座剪裁不应继续只靠「文档说明 + 脚本执行」维持稳定，更合理的演进方向是补上一层**架构测试围栏**，让模板边界进入自动验证闭环。第一版不追求重型框架，只需把白名单、关键路径、中央引用、剪裁结果与最小冒烟链路围住，即可显著降低后续维护摩擦。

> **关联文档**：[项目模板化实施手册 (SOP)](project-template-sop.md)、《域与模块裁剪约定》（`../standards/domain-module-convention.md`）。
