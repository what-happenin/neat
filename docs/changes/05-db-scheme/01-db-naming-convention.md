---
title: 数据库架构与命名规范方案 (v2.0)
---

# 数据库架构与命名规范方案 (v2.0)

> **版本**: 2.0 (适配现有代码结构)  
> **适用**: 10人左右小团队、长期维护、多模块系统  
> **状态**: 待执行 (开发阶段建议直接重构)

---

## 一、 核心设计原则

1.  **模块化 (Modularization)**: 数据库表通过 `Schema` (架构) 进行物理隔离，与代码中的 `Module` (模块) 一一对应。
2.  **单数命名 (Singular Naming)**: 表名使用单数形式，消除 `User` vs `Users` 的歧义，代码类名与表名保持一致。
3.  **统一前缀 (Schema-based)**: 不再使用 `Sys_`, `Tb_` 等前缀，而是通过 `sys.Config` 这种方式自然区分。

---

## 二、 Schema (架构) 规划

根据 `SwaggerExtensions.cs` 和 `AppDbContext.cs` 的现状，定义以下 7 个核心 Schema：

| Schema | 说明 | 对应代码模块 | 包含内容示例 |
| :--- | :--- | :--- | :--- |
| **sys** | 系统核心 | `System`, `Manager`, `Identity` | 用户、角色、权限、配置、站点、区域 |
| **member** | 会员中心 | `Member` | 会员信息、余额、积分、等级 |
| **learning** | 学习中心 | `Learning` | 课程、章节、资源、学习记录 |
| **testing** | 测评中心 | `Testing` | 题库、试卷、考试、答题卡 |
| **article** | 内容管理 | `Article` | 文章、栏目、评论 |
| **order** | 订单支付 | `Order` | 订单、支付记录 |
| **app** | 应用扩展 | `Application`, `Job` | 广告、反馈、友情链接、定时任务 |

> **注意**: 
> 1. `Manager` (管理员) 相关表归入 `sys` 架构，视为系统管理的一部分。
> 2. `Identity` (ASP.NET Core Identity) 表归入 `sys` 架构。

---

## 三、 详细表映射方案 (Mapping)

请依据此表修改 `server/DBFactory/Configurations/*.cs` 中的配置。

### 1. 系统模块 (sys)
*配置类: `SystemModuleConfiguration.cs`, `IdentityModuleConfiguration.cs`, `ManagerModuleConfiguration.cs`*

| 实体类 (Entity) | 原表名 (Old) | **新表名 (Schema.Table)** |
| :--- | :--- | :--- |
| `ApplicationUser` | `Users` | **`sys.User`** |
| `ApplicationRole` | `Roles` | **`sys.Role`** |
| `ApplicationUserRole` | `UserRoles` | **`sys.UserRole`** |
| `ApplicationUserClaim` | `UserClaims` | **`sys.UserClaim`** |
| `ApplicationUserLogin` | `UserLogins` | **`sys.UserLogin`** |
| `ApplicationUserToken` | `UserTokens` | **`sys.UserToken`** |
| `ApplicationRoleClaim` | `RoleClaims` | **`sys.RoleClaim`** |
| `SysConfig` | `SysConfigs` | **`sys.Config`** |
| `Sites` | `Sites` | **`sys.Site`** |
| `Areas` | `Areas` | **`sys.Area`** |
| `Managers` | `Managers` | **`sys.Manager`** |
| `ManagerLogs` | `ManagerLogs` | **`sys.ManagerLog`** |
| `ManagerMenus` | `ManagerMenus` | **`sys.ManagerMenu`** |
| `NotifyTemplates` | `NotifyTemplates` | **`sys.NotifyTemplate`** |

### 2. 会员模块 (member)
*配置类: `MemberModuleConfiguration.cs`*

| 实体类 (Entity) | 原表名 (Old) | **新表名 (Schema.Table)** |
| :--- | :--- | :--- |
| `Members` | `Members` | **`member.Member`** |
| `MemberGroups` | `MemberGroups` | **`member.Group`** |
| `MemberRecharges` | `MemberRecharges` | **`member.Recharge`** |
| `MemberBalanceRecords`| `MemberBalanceRecords`| **`member.BalanceRecord`** |
| `MemberPointRecords` | `MemberPointRecords` | **`member.PointRecord`** |

### 3. 学习模块 (learning)
*配置类: `LearningModuleConfiguration.cs`*

| 实体类 (Entity) | 原表名 (Old) | **新表名 (Schema.Table)** |
| :--- | :--- | :--- |
| `Course` | `Courses` | **`learning.Course`** |
| `Chapter` | `Chapters` | **`learning.Chapter`** |
| `Content` | `Contents` | **`learning.Content`** |
| `Resource` | `Resources` | **`learning.Resource`** |
| `CourseCategory` | `CourseCategories` | **`learning.Category`** |

### 4. 测评模块 (testing)
*配置类: `TestingModuleConfiguration.cs`*

| 实体类 (Entity) | 原表名 (Old) | **新表名 (Schema.Table)** |
| :--- | :--- | :--- |
| `QuestionBank` | `QuestionBanks` | **`testing.QuestionBank`** |
| `Question` | `Questions` | **`testing.Question`** |
| `TestPaper` | `TestPapers` | **`testing.Paper`** |
| `AnswerSheet` | `AnswerSheets` | **`testing.AnswerSheet`** |

### 5. 文章模块 (article)
*配置类: `ArticleModuleConfiguration.cs` (需确认是否存在)*

| 实体类 (Entity) | 原表名 (Old) | **新表名 (Schema.Table)** |
| :--- | :--- | :--- |
| `Articles` | `Articles` | **`article.Article`** |
| `ArticleCategorys` | `ArticleCategorys` | **`article.Category`** |
| `ArticleComments` | `ArticleComments` | **`article.Comment`** |

### 6. 应用与其他 (app/order)

| 实体类 (Entity) | 原表名 (Old) | **新表名 (Schema.Table)** |
| :--- | :--- | :--- |
| `OrderPayments` | `OrderPayments` | **`order.Payment`** |
| `Adverts` | `Adverts` | **`app.Advert`** |
| `Feedbacks` | `Feedbacks` | **`app.Feedback`** |
| `Jobs` | `Jobs` | **`sys.Job`** (归入系统) 或 `app.Job` |

---

## 四、 迁移实施步骤 (Migration Guide)

由于当前处于 **开发阶段** 且允许 **删除数据库**，推荐采用 **"Drop & Re-create"** 策略。

### 第一步：修改代码配置
修改 `server/DBFactory/Configurations/*.cs` 中的 `ToTable` 方法。

**示例代码 (IdentityModuleConfiguration.cs):**
```csharp
public void Configure(EntityTypeBuilder<ApplicationUser> builder)
{
    // 旧代码: builder.ToTable("Users");
    // 新代码:
    builder.ToTable("User", "sys"); // 表名: User, 架构: sys
}
```

**示例代码 (SystemModuleConfiguration.cs):**
```csharp
public void Configure(EntityTypeBuilder<SysConfig> builder)
{
    // 旧代码: builder.ToTable("SysConfigs");
    // 新代码:
    builder.ToTable("Config", "sys"); 
}
```

### 第二步：清理数据库
1. 删除本地数据库 (Drop Database)。
2. 删除项目中 `Migrations` 文件夹下的所有迁移文件 (如果有)。

### 第三步：重新生成迁移与数据库
在 `server` 目录下执行命令：

```powershell
# 1. 添加初始迁移
dotnet ef migrations add InitSchema -o DBFactory/Migrations

# 2. 应用到数据库
dotnet ef database update
```

### 第四步：数据种子 (Seeding)
您的 `JsonDataSeeder.cs` 已经实现了对 Schema 的支持：
```csharp
var schema = entityType?.GetSchema() ?? "dbo";
// ...
await _context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{schema}].[{tableName}] ON");
```
因此，**不需要修改 Seeder 代码**，只需确保 JSON 数据文件 (`DataSeed/*.json`) 中的字段名与实体属性一致即可（通常不需要变动）。

---

## 五、 后续维护规范

1. **新增表**:
   - 确定所属模块 -> 确定 Schema。
   - 在对应模块的 `Configuration` 文件中配置 `builder.ToTable("Name", "schema")`。
   - 实体类名尽量与表名一致 (PascalCase)。

2. **跨模块关联**:
   - 尽量通过 ID 关联，避免跨 Schema 的强外键约束（视业务复杂度而定，微服务化准备）。
   - 代码中通过 `Include` 加载时，EF Core 会自动处理 Schema。

3. **团队协作**:
   - 任何人修改数据库结构，必须生成新的 Migration (`Add-Migration xxx`)。
   - 禁止私自手动修改数据库表结构。
