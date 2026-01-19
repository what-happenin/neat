---
title: 数据权限开发规范
order: 70
lastUpdated: true
---

# 数据权限开发规范 (Data Permission)

> **适用范围**: 后端开发人员

针对 **10人左右研发团队** 的规模，我们采用 **“单表组织 + 策略注入”** 的轻量级方案。

## 一、 核心模型设计

1.  **组织表 (`SysOrg`)**: 采用 **单表结构**，通过 `Type` 字段区分“学校”、“部门”或“班级”。
    *   **优势**: 统一过滤逻辑，避免 `SchoolId`, `ClassId` 多字段维护。
    *   **树形结构**: 利用 `Path` (如 `/1/5/12/`) 实现高效的“本部门及以下”查询。
2.  **多对多关联 (`SysUserOrg`)**: 用于处理 **跨部门/跨班级** 场景（如：老师A既教1班也教2班）。
3.  **权限模式 (`DataScopeMode`)**:
    *   `Self`: 仅自己 (个人数据)
    *   `OrgOnly`: 本部门 (班主任看本班)
    *   `OrgAndChild`: 本部门及子部门 (校长看全校)
    *   `Custom`: 自定义 (跨班级教学，需配合 `SysUserOrg`)
    *   `All`: 全部数据 (超管)

## 二、 实战场景举例

> **场景**: 某学校系统，有校长、班主任、科任老师三种角色。

| 角色 | 场景描述 | 配置方式 | 底层逻辑 (自动生成) |
| :--- | :--- | :--- | :--- |
| **普通老师** | 只能看自己上传的课件/作业 | `ScopeMode = Self` | `WHERE CreateId = @CurrentUserId` |
| **班主任** | 能看本班(3年2班)所有学生数据 | `ScopeMode = OrgOnly` | `WHERE OrgId = @MyClassId` |
| **校长** | 能看全校(含所有年级/班级)数据 | `ScopeMode = OrgAndChild` | `WHERE OrgId IN (SELECT Id FROM SysOrg WHERE Path LIKE '/School/%')` |
| **科任老师** | 同时教 **3年1班** 和 **3年2班** | `ScopeMode = Custom` <br> `SysUserOrg` 关联两个班级 | `WHERE OrgId IN (Class1_Id, Class2_Id)` |

## 三、 开发接入指南

业务开发人员 **无需编写任何过滤代码**，只需遵循以下步骤：

### 1. 实体继承接口
业务实体 (如 `Student`, `ExamPaper`) 必须继承 `IDataScoped` 或 `IDataScoped<long>`。

```csharp
public class Student : IDataScoped
{
    public long? OrgId { get; set; }      // 数据归属组织
    public int? CreateId { get; set; }    // 数据创建人
    // ...
}
```

### 2. 正常写查询

```csharp
// ✅ 正确: 直接查，过滤器会自动生效
public List<Student> GetStudents() {
    return _db.Students.ToList(); 
}

// ❌ errors: 不要手写 Where(x => x.OrgId == ...)
```

### 3. 特殊场景绕过
如需后台统计或特权操作，使用 `BypassQueryFilters`。

```csharp
_db.BypassQueryFilters = true;
var allData = _db.Students.ToList();
```
