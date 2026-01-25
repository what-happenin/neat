---
title: 种子数据与架构优化策略
order: 4
lastUpdated: true
---

# 种子数据与架构优化策略

> **摘要**: 本文档基于《组织管理功能requirements》，针对种子数据、前端目录结构、组件封装及后端数据初始化策略进行补充说明与评估。

---

## 1. 种子数据requirements (Seed Data Requirements)

为了方便开发测试及演示，需补充以下“组织-用户-角色”联动数据。

### 1.1 扩展组织类型 (OrgType Expansion)
当前 `OrgType` 仅有 `School` 和 `Class`，需扩展以支持企业架构：
*   `Company` (公司/集团)
*   `Department` (部门)

### 1.2 预置组织数据 (Built-in Organizations)
**场景 A：教育版 (Education)**
2.  **未来科技大学** (Type: School)
    *   **电气1班**
    *   **电气2班**
3.  **光明职业技术学院** (Type: School)
    *   **软件1班**
    *   **软件2班**

**场景 B：企业版 (Enterprise)**
1.  **简序科技** (Type: Company)
    *   **总经办** (Type: Department)
    *   **技术中心** (Type: Department)
        *   **研发部**
        *   **测试部**
    *   **营销中心** (Type: Department)
        *   **华东大区** (Type: Department) -> **杭州分部**, **宁波分部**
        *   **北方大区** (Type: Department) -> **东北办事处**

### 1.3 预置管理人员 (Built-in Managers)
需创建具有代表性的账号，覆盖典型场景：
1.  `schooladmin` (关联: Neat 示范实验小学) -> 角色: `SchoolAdmin`
2.  `teacher` (关联: 一年级1班) -> 角色: `Teacher`
3.  `deptleader` (关联: 技术中心) -> 角色: `DeptManager` (需新增角色)
4.  `sales` (关联: 杭州分部) -> 角色: `Employee`

---

## 2. 前端架构评估 (Frontend Architecture Assessment)

### 2.1 目录结构调整
**现状**:
*   `admin/src/pages/setting`: 包含 `area` (区域), `menu` (菜单), `site` (站点) 等系统级配置。
*   `admin/src/pages/system/org`: 目前独立的组织管理。

**评估**:
*   `setting` 目录在本项目中实质充当了 "System Configuration" 的角色。
*   `SysOrg` (组织架构) 属于系统基础数据，与 `area` (行政区划) 和 `menu` (系统菜单) 性质高度相似。

**结论**:
*   **建议迁移**: 将 `admin/src/pages/system/org` 移动至 `admin/src/pages/setting/org`。
*   **收益**: 保持 `src/pages` 根目录整洁，避免出现仅包含一个子模块的 `system` 目录，维持项目结构的一致性。
*   **成本**: 极低 (仅需修改文件夹路径及 Router 配置)。

### 2.2 树形组件封装 (Tree Component Reuse) (暂时先不封装)
**现状**:
*   `setting/menu` (菜单树)
*   `setting/org` (组织树)
*   `testing/category` (分类树)

**评估**:
*   上述模块均涉及：树形展示、折叠/展开、图标显示、拖拽排序 (Sortable)、右键菜单或操作列。
*   目前各模块各自实现，存在代码重复 (Duplication)。

**结论**:
*   **建议封装**: 未来应提取 `TableTree` 或 `CommonTree` 组件。
*   **时机**: **P2 (中优先级)**。当前优先完成业务功能，待组织管理稳定后，可进行重构。
*   **功能点**: 统一封装 `el-table` 的树形模式配置、递归逻辑及拖拽排序接口对接。

---

## 3. 后端架构优化 (Backend Architecture Optimization)

### 3.1 种子数据重构 (Seeder Refactoring)
**现状**:
*   使用 `managers.json`, `users.json`, `roles.json` 等静态文件。
*   缺点：无法处理动态 ID 引用 (如 User 关联 Role 时需硬编码 ID)，密码 Hash 维护麻烦，多对多关系 (`UserRoles`) 难以直观维护。

**结论**:
*   **建议**: 废弃 JSON 方式，全面转向 **C# Seeder Classes** (继承 `IDataSeeder`)。
*   **实施方案**:
    1.  创建 `SysOrgSeeder.cs`: 代码中构建树形对象，自动处理 ParentId 引用。
    2.  创建 `SysUserSeeder.cs`: 使用 `PasswordHasher` 生成密码，通过变量引用 RoleId 和 OrgId，无需硬编码数字。
    3.  在 `DemoDataSeeder.cs` 中按顺序调用：`Role` -> `Org` -> `User` -> `Manager`。

---

## 4. 行动计划 (Action Plan)

1.  **文档确认**: 确认上述requirements与评估结论。
2.  **前端迁移**: 执行 `system/org` -> `setting/org` 的迁移。
3.  **枚举更新**: 更新后端 `OrgType` 枚举。
4.  **Seeder 开发**: 开发 `SysOrgSeeder` 和 `SysUserSeeder`，替换 JSON 数据源。
