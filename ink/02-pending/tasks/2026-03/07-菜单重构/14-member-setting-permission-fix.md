# 会员参数设置权限修复方案

## 1. 问题描述
用户反馈校管账号访问“会员设置” -> “参数设置”时，提示“您没有权限执行此操作: `member:setting:view`”。
虽然在角色授权界面已勾选“查看”权限，但依然报错。

## 2. 原因分析
这是由于**数据库/种子数据定义**与**后端代码验证**不一致导致的：
1.  **代码要求**：后端 `SettingController` 在访问配置接口时，明确要求 `[PermissionAuthorize(Permissions.Member.Setting.View)]`，即权限字符串为 `member:setting:view`。
2.  **数据定义**：数据库中（由 `MenuSeeder` 导入）“参数设置”菜单的权限被定义为 `member:config:view`（对应 `Permissions.Member.Config.View`）。
3.  **结果**：用户被授予的是 `member:config:view`，但系统要求的是 `member:setting:view`，导致权限校验失败。

## 3. 修复方案

### 3.1 后端代码修复
我们已经对后端进行了热修复，强制将“参数设置”菜单的权限映射更正为系统要求的标准值。

1.  **MenuSeeder.Data.cs 更新**：
    - 将 `member_config` 菜单的权限定义从 `Permissions.Member.Config.View` 修改为 `Permissions.Member.Setting.View`。
    - 确保新部署的环境数据正确。

2.  **ManagerMenuService.cs 热补丁**：
    - 在 `QueryListAsync`（菜单展示）和 `QueryListByRoleIdAsync`（角色授权）中添加了内存修正逻辑。
    - 即使数据库中存储的是旧的 `member:config:view`，程序运行时也会自动将其视为 `member:setting:view`。

### 3.2 **[重要] 用户操作步骤**
由于修复改变了权限标识（从 `config` 变为 `setting`），现有的角色授权数据会失效（因为旧的授权记录的是旧标识）。
**请务必执行以下操作以生效：**

1.  **进入角色授权**：
    - 使用超级管理员账号，进入“系统管理” -> “身份管理” -> “角色管理”。
    - 点击校管角色的“授权”按钮。
2.  **重新勾选权限**：
    - 找到“会员设置” -> “参数设置”。
    - 您会发现原本勾选的“查看/修改”可能变成了**未勾选**状态（这是正常的，因为旧权限已废弃）。
    - **重新勾选**“显示”、“查看”、“修改”等权限。
3.  **保存并重新登录**：
    - 点击保存。
    - 让校管账号**退出登录并重新登录**。
4.  **验证**：
    - 重新登录后，访问“参数设置”页面，应该可以正常显示且无权限报错。

## 4. 技术细节
- **文件变更**：
    - `server/DBFactory/Seeders/System/MenuSeeder.Data.cs`: 修正种子数据。
    - `server/Services/Manager/ManagerMenuService.cs`: 添加运行时补丁。
- **权限变更**：
    - 旧：`member:config:view` / `member:config:edit`
    - 新：`member:setting:view` / `member:setting:edit`
