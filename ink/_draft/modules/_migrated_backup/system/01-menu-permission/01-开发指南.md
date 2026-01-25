---
title: 菜单权限开发指南
---

# 菜单权限开发指南

本文档详细说明如何在项目中添加和配置菜单权限。项目使用基于 `AuthorizeFilterAttribute` 和 `ActionType` 的权限控制机制，结合数据库中的菜单配置实现细粒度的权限管理。

## 1. 权限控制机制概述

系统的权限控制核心在于 `AuthorizeFilterAttribute` 过滤器。当请求进入 Controller 方法时，过滤器会执行以下逻辑：

1.  **生成权限标识**：根据传入的 `Resource` (资源名称) 和 `ActionType` (操作类型)，拼接成 `Resource.Action` 格式的权限字符串（例如 `TestingQuestion.View`）。
2.  **权限校验**：检查当前登录用户是否拥有该权限标识。如果校验失败，返回 403 Forbidden。

## 2. 核心组件

*   **AuthorizeFilterAttribute**: 自定义权限过滤器，位于 `server/API/Filters/AuthorizeFilterAttribute.cs`。
*   **ActionType**: 操作类型枚举，定义了 `Show`, `View`, `Add`, `Edit`, `Delete` 等通用操作。
*   **MenuSeeder**: 菜单数据种子，用于初始化系统菜单和对应的权限资源，位于 `server/DBFactory/Seeders/MenuSeeder.Data.cs`。

## 3. 开发步骤

在为新模块或现有模块添加权限控制时，请遵循以下步骤：

### 步骤 1: 在 MenuSeeder 中定义资源权限

在 `server/DBFactory/Seeders/MenuSeeder.Data.cs` 中，找到对应的菜单项配置，设置 `Controller` 和 `Resource` 字段。

*   **Controller**: 对应权限控制中的 **Resource Name**（注意：这里字段名虽为 Controller，实际用作 Resource 标识）。
*   **Resource**: 对应允许的 **ActionType** 列表，使用逗号分隔。

**示例代码 (`MenuSeeder.Data.cs`)**:

```csharp
new ManagerMenus {
    Id = 304,
    Title = "题目列表",
    // ... 其他菜单属性
    Controller = "TestingQuestion", // 定义 Resource Name
    Resource = "Show,View,Add,Edit,Delete" // 定义该资源下可用的操作类型
},
```

### 步骤 2: 在 Controller 中添加权限特性

在 Controller 的 Public 方法上添加 `[AuthorizeFilter]` 特性。

**语法**:
```csharp
[AuthorizeFilter("ResourceName", ActionType.Method)]
```

*   **ResourceName**: 必须与 `MenuSeeder` 中配置的 `Controller` 字段一致（例如 "TestingQuestion"）。
*   **ActionType**: 使用 `ActionType` 枚举指定当前方法对应的操作类型。

**常用 ActionType**:
*   `ActionType.View`: 查看详情、列表查询 (对应 GET 请求)
*   `ActionType.Add`: 新增、导入 (对应 POST 请求)
*   `ActionType.Edit`: 修改、更新 (对应 PUT/PATCH 请求)
*   `ActionType.Delete`: 删除 (对应 DELETE 请求)

**示例代码 (`QuestionController.cs`)**:

```csharp
[Route("api/testing/question")]
[ApiController]
public class QuestionController : ControllerBase
{
    // 列表查询权限
    [HttpGet]
    [AuthorizeFilter("TestingQuestion", ActionType.View)]
    public async Task<IActionResult> GetList([FromQuery] QuestionQuery query) { ... }

    // 新增权限
    [HttpPost]
    [AuthorizeFilter("TestingQuestion", ActionType.Add)]
    public async Task<IActionResult> Add([FromBody] QuestionReqDto reqDto) { ... }

    // 编辑权限
    [HttpPut("{id}")]
    [AuthorizeFilter("TestingQuestion", ActionType.Edit)]
    public async Task<IActionResult> Update([FromRoute] long id, [FromBody] QuestionReqDto reqDto) { ... }

    // 删除权限
    [HttpDelete("{id}")]
    [AuthorizeFilter("TestingQuestion", ActionType.Delete)]
    public async Task<IActionResult> Delete([FromRoute] long id) { ... }
}
```

## 4. 最佳实践

1.  **命名一致性**: 确保 Controller 中的 ResourceName 字符串与 `MenuSeeder` 中的 `Controller` 字段严格一致，区分大小写。
2.  **全面覆盖**: 建议对 Controller 的所有修改数据的方法（增删改）都添加权限控制。对于只读接口（如获取选项列表），视业务敏感度决定是否添加 `ActionType.View`。
3.  **粒度控制**: 如果一个 Controller 涉及多个业务实体，可以使用不同的 ResourceName，但需要在 `MenuSeeder` 中有对应的菜单项支持，或者在同一菜单下定义多个 Resource（需确认系统是否支持）。通常建议一个 Controller 对应一个 ResourceName。

## 5. 常见问题

*   **Q: 添加了 Attribute 但提示无权限？**
    *   A: 检查当前登录用户的角色是否已分配该菜单权限。检查 `MenuSeeder` 中的 `Resource` 字符串是否包含该 ActionType。检查 Controller 中的 ResourceName 拼写是否正确。
*   **Q: 如何处理自定义操作？**
    *   A: 目前 `ActionType` 是枚举类型。如果需要新的操作类型（如 `Audit` 审核），需要在 `ActionType` 枚举中添加定义，并在前端和后端同步更新。
