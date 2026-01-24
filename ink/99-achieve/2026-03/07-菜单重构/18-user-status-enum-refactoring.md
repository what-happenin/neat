# 用户状态枚举重构 (User Status Enum Refactoring)

## 1. 重构概述
本次重构主要统一了用户状态（Status）的枚举值处理，将原有的 `byte` 类型替换为强类型的 `UserAccountStatus` 枚举，以提高代码的可读性、类型安全性和维护性。

## 2. 修改内容

### 2.1 枚举定义
确认 `UserAccountStatus` 枚举继承自 `byte`，保证了与数据库现有字段类型的兼容性。

```csharp
public enum UserAccountStatus : byte
{
    Normal = 0,             // 正常
    PendingVerification = 1,// 待验证
    PendingReview = 2,      // 待审核
    Disable = 3             // 禁用
}
```

### 2.2 DTO 更新
- **MembersDto.cs**: 将 `MembersEditDto` 中的 `Status` 属性类型从 `byte` 修改为 `UserAccountStatus`。
- **ManagersDto.cs**: 确认 `ManagersEditDto` 已使用 `UserAccountStatus`。

### 2.3 服务层 (Services) 修复
修复了因类型不匹配导致的编译错误 (CS0019, CS0266)：
- **MemberService.cs**:
  - 移除了冗余的 `(byte)` 强制转换。
  - 修正了状态比较逻辑。
- **ManagerService.cs**:
  - 移除了冗余的 `(byte)` 强制转换。
  - 实现了 `ParseStatus` 方法，将导入时的字符串状态转换为 `UserAccountStatus` 枚举。
  - 修正了批量更新状态和查询过滤中的类型转换。

### 2.4 控制器 (API) 修复
- **MemberController.cs**:
  - 添加了 `using Model.Enums.System;` 引用。
  - 修正了 `GetCount`, `GetList`, `Audit` 等接口中的状态查询和比较逻辑，确保使用 `UserAccountStatus` 枚举。

## 3. 数据库影响
- **无需迁移**: 由于 `UserAccountStatus` 底层类型为 `byte`，与数据库中 `tinyint` 类型完全兼容，因此**不需要**生成数据库迁移脚本 (Migration)。
- 对现有数据无影响。

## 4. 验证结果
- 解决方案 `Neat.sln` 编译成功 (0 错误, 0 警告)。
- 验证了导入逻辑（通过代码审查），确保字符串状态能正确解析为枚举。

## 5. 后续建议
- 前端在传递状态值时，确保传递对应的整数值（0, 1, 2, 3）。
- 建议在后续开发中，涉及用户状态的地方统一使用 `UserAccountStatus` 枚举，避免使用魔术数字。
