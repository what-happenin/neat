---
title: 数据权限体系优化与重构方案
order: 10
lastUpdated: true
---

# 数据权限体系优化与重构方案

> **状态**: Proposal (2026版)
> **作者**: System Architect

## 1. 现状诊断 (Diagnosis)

经过对 `AppDbContext`、`IDataScoped` 及中间件代码的深度审查，发现当前系统**代码实现实际上领先于文档**，但存在语义模糊和边界定义不清的问题。

### 核心矛盾
1.  **文档滞后**: `02gap-analysis.md` 称 "EF Core 全局过滤器尚未实现"，但 `AppDbContext` 中实际上已经包含了完整的 `HasQueryFilter` 逻辑 (支持 `AllowedOrgIds` 和 `ScopeMode`)。
2.  **语义耦合**: `CreateId` 被赋予了双重含义——既是 **审计字段 (CreatedBy)**，又是 **权限字段 (OwnerId)**。在 `AuditInterceptor` 中被同时处理，导致"代客下单"、"管理员代建"等场景下权限归属不清。
3.  **公共数据黑洞**: 当 `IDataScoped` 实体的 `OrgId` 为 `null` 时（通常代表公共/平台级数据），在 `OrgOnly` 等模式下会被过滤掉，导致数据不可见。

---

## 2. 语义重构定义 (Semantic Definition)

为了解决混淆，我们需要在架构层面明确以下定义（无需大规模重命名代码，但在逻辑上解耦）：

### 2.1 两个核心维度
| 维度 | 对应代码字段 | 语义定义 | 典型场景 |
| :--- | :--- | :--- | :--- |
| **所有权 (Ownership)** | `CreateId` | **Row-Level (行级)**<br>谁拥有这条数据？默认拥有者拥有最高处置权。 | 个人笔记、草稿、私有配置。 |
| **归属域 (Domain)** | `OrgId` | **Tenant/Org-Level (组织级)**<br>数据属于哪个组织？决定了谁能“看到”它。 | 班级试卷、部门报表、入库单。 |

### 2.2 权限判定公式
当前 `AppDbContext` 的过滤器逻辑是：
```csharp
Visible = IsSuperAdmin 
       || Scope.All 
       || (Scope.Self && Owner == Me) 
       || (Scope.Org && AllowedOrgs.Contains(Data.Org))
```
**优化建议**: 保持此逻辑，但明确 `OrgId` 为空的含义。

---

## 3. 架构优化建议 (Architecture Optimization)

### 3.1 解耦审计与权限 (Decouple Audit & Permission)
**问题**: `AuditInterceptor` 强制 `CreateId = CurrentUserId`。
**优化**:
*   **原则**: 允许显式指定 `CreateId`（所有者）。
*   **场景**: 客服(UserA) 代替 客户(UserB) 创建工单。
    *   `CreatedBy` (Audit) = UserA
    *   `CreateId` (Owner) = UserB
*   **代码调整**: 保持 `AuditInterceptor` 中 `if (scoped.CreateId <= 0)` 的判断，确保业务层可以手动指定 Owner。

### 3.2 解决公共数据可见性 (Public Data Visibility)
**问题**: `SysConfig` 或 `QuestionBank` 若无 `OrgId`，在组织模式下不可见。
**策略**:
1.  **显式接口分离**: 只有**私有/组织私有**的数据才实现 `IDataScoped`。**完全公共**的数据（如字典、省市区）**不应**实现此接口。
2.  **空值策略 (Null Policy)**:
    *   约定 `OrgId == null` 代表 **"Global/Unassigned"**。
    *   **过滤器修正**: 在 `Org` 模式下，是否允许看 Global 数据？
        *   方案 A (严格): 不允许，必须分配到 Org。
        *   方案 B (宽松): 允许，`|| e.OrgId == null`。
    *   **建议**: 采用 **方案 A (严格)**。对于确实需要全员可见的数据，要么不加权限控制，要么分配给 "根组织 (Root Org)"。

### 3.3 跨组织/多身份支持 (Cross-Org Support)
**现状**: 中间件中 V3 代码被注释。
**行动**:
*   启用 `SysUserOrg` 表（多对多关系）。
*   在 `DataScopeMiddleware` 中，当 `DataScope == Custom` 时，加载 `SysUserOrg` 中的 ID 列表到 `AllowedOrgIds`。
*   **性能优化**: 将 `AllowedOrgIds` 列表缓存到 Redis (Key: `user:auth:orgs:{uid}`), 避免每次请求查库。

---

## 4. 实施路线图 (Action Plan)

### Phase 1: 文档与代码对齐 (Immediate)
*   [x] **修正文档**: 更新 `01-architecture.md`，明确过滤器已实现。删除过时的 Gap Analysis。
*   [ ] **清理接口**: 检查 `IAuditableEntity` 和 `IDataScoped` 的使用，确保没有非必要的继承纠缠。

### Phase 2: 增强中间件 (High Priority)
*   [ ] **完善 Middleware**: 启用 `DataScopeMiddleware` 中的多组织加载逻辑（即使表暂时不存在，预留扩展槽）。
*   [ ] **Redis 缓存**: 引入缓存层存储 `AllowedOrgIds`，减轻 DB 压力。

### Phase 3: 业务落地 (Ongoing)
*   [ ] **全域排查**: 检查所有继承 `IDataScoped` 的实体，确认它们是否真的需要权限控制。不需要的（如系统基础配置）应移除接口。

## 5. 给开发者的建议 (Expert Advice)

1.  **不要过度设计**: 对于 10 人团队，不要引入动态 Expression Tree 构建器。目前的 `HasQueryFilter` + `AllowedOrgIds` 列表模式是性能与维护性的最佳平衡点。
2.  **Explicit is better than Implicit**: 在 Service 层写入数据时，尽量显式传入 `OrgId`，而不是完全依赖 Interceptor 自动推断。Interceptor 只是兜底。
3.  **Debug 友好**: 在 `DataScopeMiddleware` 中增加详细日志，打印 `CurrentUserId`, `ScopeMode`, `AllowedOrgIds`，否则权限问题出了 Bug 极难排查。

---

## 6. 核心疑问解答 (FAQ)

### Q1: CreateId/OrgId 够用吗？需要引入 OwnUserId 吗？
**不需要。**
`CreateId` 就是你的 "OwnUserId"（所有者ID）。
目前架构已经很清晰：
- **行级权限**: 看 `CreateId` (你是数据的所有者吗？)。
- **组织级权限**: 看 `OrgId` (数据属于你的部门吗？)。
**场景**: 校管(UserA) 创建题目。`CreateId`=UserA, `OrgId`=SchoolA。
- 如果 UserA 离职，管理员可以将题目 `CreateId` 改为 UserB，完成交接。
- 老师能看到校管的题，是因为老师的 `AllowedOrgIds` 包含了 SchoolA，触发了 `Scope.Org` 规则。

### Q2: 跨组织查看（如老师看超管数据）需要 SysUserOrg 吗？
**分情况讨论**：
1.  **常规情况 (同组织/上下级)**: 不需要 `SysUserOrg`。如果老师在 "一年级组" (Child)，超管在 "学校" (Parent)，且老师权限是 "本部门及上级" (较少见) 或者题目被分配到了 "一年级组"，自然可见。
2.  **跨部门 (兼职)**: 需要 `SysUserOrg`。例如数学老师(OrgA) 兼职物理教研组(OrgB)，通过 `SysUserOrg` 关联 OrgB 后，他的 `AllowedOrgIds` 会包含 OrgB，从而看到 OrgB 的数据。
3.  **超管数据 (OrgId=null)**: 见 Q4。

### Q3: 代码 `|| (Scope.Org && AllowedOrgs.Contains(Data.Org))` 是什么意思？
这是核心过滤逻辑的**伪代码**表示，翻译成人话就是：
> "如果当前用户处于**组织模式** (OrgOnly/OrgAndChild)，并且**这条数据的 OrgId** 在用户**允许访问的组织列表** (AllowedOrgs) 中，则允许访问。"

这正是你不需要写复杂 `Where` 条件的原因——EF Core 会自动帮你加上这个判断。

### Q4: 只有超管(无组织)创建的数据，别人怎么看？(OrgId == null)
这是一个经典设计问题。
- **现状**: 如果 `OrgId` 为空，普通用户在 "只看本部门" 模式下是**看不到**的 (黑洞)。
- **推荐做法**:
    1.  **超管不应创建业务数据**: 超管账号 (`admin`) 仅用于系统维护。如果需要创建"课程"，请使用一个具有具体身份的账号（如"教务处长"）。
    2.  **公共数据不设限**: 如果是"全平台公开课"，这类数据**不应该**实现 `IDataScoped` 接口。不实现接口就不受过滤器限制，所有人可见。
    3.  **根组织技巧**: 如果必须由超管创建且受控，可以建立一个虚拟的 "根组织 (Root Org)"，将超管挂在这个组织下，或者将数据 `OrgId` 手动指定为根组织 ID。

### Q5: "重构审计基类" 是什么意思？(L56)
目前代码中：
`AuditableEntity : IAuditableEntity, IDataScoped`
这意味着：**所有** 继承 `AuditableEntity` 的表（包括日志、字典、配置）都**强制**拥有了 `OrgId` 并受权限控制。
**问题**: 字典表 `SysDict` 里的数据通常是全员可读的，但因为继承了基类，被迫受控，导致还需要手动 `IgnoreQueryFilters`。
**解耦建议**:
- **拆分**: 让 `AuditableEntity` 只保留 `CreatedTime`, `CreatedBy` (审计)。
- **组合**: 只有真正需要隔离的业务表（如 `ExamPaper`），才同时继承 `AuditableEntity` **和** `IDataScoped`。
这样，公共数据表就不再受权限逻辑干扰，天然全员可见。

---

## 7. 深度场景解析 (Scenario Deep Dive)

### 7.1 核心痛点：超管建号，用户自己看不见？
**场景描述**: 超管 (SuperAdmin) 在后台给用户 (UserA) 创建了一个账号或一条数据。UserA 登录后，在列表中看不到这条数据。
**原因分析**:
- **机制**: 当前 `AuditInterceptor` 默认将 `CreateId` 设为 `CurrentUserId` (即 SuperAdmin)。
- **结果**: 数据变成了 `CreateId: SuperAdmin`。
- **冲突**: UserA 的权限是 `Self` (仅看自己)，过滤器条件是 `CreateId == UserA`。显然 `SuperAdmin != UserA`，所以看不见。
**解决方案**:
- **原理**: 区分 **"操作人 (Operator)"** 与 **"所有人 (Owner)"**。
- **操作**: 超管在创建数据时，必须**显式**指定 `CreateId = UserA.Id`。
- **代码层**: `AuditInterceptor` 只有在 `CreateId` 为空/0 时才自动填充。业务代码中手动赋值即可覆盖自动逻辑。这样 `CreatedBy` 记录了 "SuperAdmin (操作审计)"，而 `CreateId` 记录了 "UserA (权限归属)"。

### 7.2 业务规则 vs 数据权限：界限在哪里？
**疑问**: 超管创建公开课程、老师看多个班级，这些算数据权限吗？
**架构定界**:
1.  **通用数据权限 (Data Scope)**: 解决 **"行政归属与安全隔离"**。
    - 比如：A校老师不能看B校数据；普通员工不能看经理数据。
    - **实现**: `IDataScoped` + 全局过滤器 (`OrgId`, `CreateId`)。
    - **特点**: **非业务相关**，是底层的安全基座。
2.  **具体业务规则 (Business Rule)**: 解决 **"业务流程与状态可见性"**。
    - 比如：课程是否发布 (`IsPublished`)、是否公开 (`IsPublic`)、是否已分配给某班 (`ClassId`)。
    - **实现**: 在 Service 层手动写 `.Where(x => x.IsPublic)`。
    - **特点**: **高度定制**，随业务变化。

**扩展性论证 (Why this design?)**:
- **OrgId 的本质**: `OrgId` 就是 **"数据归属域"**。它回答了 "这条数据属于哪个地盘"。这套设计利用了组织架构的天然层级（树形），以极低的成本解决了 90% 的企业级权限需求（上下级、部门隔离）。
- **灵活性**:
    - 对于 **公开课程**: 它本质上是"无归属"或"全域归属"的。可以不实现 `IDataScoped` (纯业务控制)，或者 `OrgId=Root` (全员可见)。
    - 对于 **跨班级教学**: 这是典型的 `Scope.Custom` 场景。利用 `SysUserOrg` 表，将老师关联到多个班级 (OrgA, OrgB)，中间件会自动把这些 OrgId 注入到 `AllowedOrgIds`，过滤器自动放行。

### 7.3 哪些场景需要扩展开发？(Out of Scope)
当前的 `RBAC + DataScope` 体系能覆盖绝大多数管理后台需求，但以下场景需要**额外**开发业务逻辑：
1.  **基于关系的可见性**: "只能看我好友的动态"、"只能看我关注的人"。 -> 需在业务层 Join 关系表。
2.  **基于流程的动态权限**: "审批单在A节点时只有A能看，流转到B时A不可见"。 -> 需结合工作流引擎。
3.  **单条数据共享**: "把这条特定的文档分享给 UserC"。 -> 需要 `SysUserSharedData` (ACL) 表，无法仅靠 OrgId 覆盖。
4.  **复杂公私域切换**: "私有线索转化公海池"。 -> 涉及 `OrgId` 的置空与重新分配逻辑。

**总结**: 
数据权限 (Filter) 负责 **"能看到哪些桶里的数据"** (安全底线)。
业务逻辑 (Where) 负责 **"从桶里挑出哪些具体数据"** (业务需求)。
两者是**叠加关系** (`Filter && Where`)，互不冲突，共同构成完整的权限体系。
