---
title: 02-optimization-suggestions
---

> **⚠️ 已废弃（2026-10-02）**：本文是早期基于 `AuthorizeFilter` + `ActionType` 拼接式权限提出的优化建议，所针对的旧机制**已随权限双轨收口删除**，其中「权限常量类 `Permissions`」等建议现已落地。请以[菜单权限开发指南](./development-guide.md)为准，本文仅作历史记录保留。

### 3. 菜单权限设计优化建议 (针对小团队、可复用、可拓展)

针对您目前基于 `AuthorizeFilter` 和 `ActionType` 枚举的设计，以下是无需大改代码架构的优化建议：

#### A. 提升开发体验与防错 (Developer Experience)

1. **权限常量类 (Permissions Constants)**:
    * 目前 ResourceName 是硬编码的字符串（如 "TestingQuestion"），容易拼写errors且难以维护。
    * **建议**: 创建一个静态类 `Permissions`，集中管理所有资源名称。
    * **示例**:

        ```csharp
        public static class Permissions {
            public const string Question = "TestingQuestion";
            public const string Member = "Member";
        }
        // 使用时: [AuthorizeFilter(Permissions.Question, ActionType.View)]
        ```

2. **Swagger 集成增强**:
    * **建议**: 扩展 Swagger 生成逻辑，自动读取 `AuthorizeFilter`，在 Swagger UI 的接口描述中自动标注所需的权限（如 "Requires: TestingQuestion.View"），方便前端查阅。

#### B. 增强灵活性 (Flexibility)

3. **支持自定义操作字符串**:
    * 目前 `ActionType` 是枚举，扩展新操作（如“审核”、“导出”、“分配”）需要修改底层枚举。
    * **建议**: `AuthorizeFilter` 增加重载，支持传入字符串类型的 Action。
    * **示例**: `[AuthorizeFilter("Order", "Audit")]`。这样无需修改枚举即可支持业务特定的操作权限。

#### C. 运行时与运维 (Runtime & Ops)

4. **权限自动发现/种子生成**:
    * **建议**: 编写一个工具或启动任务，通过反射扫描所有 Controller 的 `[AuthorizeFilter]`，自动生成或更新数据库中的权限资源列表。
    * **好处**: 防止代码中加了权限但数据库忘记配置，导致上线后 403 errors。对于小团队，这能极大减少手动维护数据库菜单配置的工作量。

#### D. 业务深度 (Business Logic)

5. **数据范围权限 (Data Scope)**:
    * 目前的 Filter 只控制了“能不能访问接口”，没控制“能访问哪些数据”（例如：只能看自己创建的题目）。
    * **建议**: 既然不改架构，可以在 `ActionType` 中扩充或约定特殊后缀，或者在 Service 层统一处理。最简单的做法是保持 Filter 不变，在 BaseService 中注入当前用户 ID，默认对数据做 `CreatorId == CurrentUserId` 的过滤（如果业务需要）。

这些建议旨在保持现有架构简单性的同时，减少由于手动配置带来的errors，并提高后续开发的效率。
