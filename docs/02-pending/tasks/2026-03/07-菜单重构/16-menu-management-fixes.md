# 后台菜单管理界面修复与优化说明

## 1. 状态筛选文案与逻辑修正
**问题现象**：
1. 列表页筛选框 Placeholder 为“显示状态”，选项为“显示/隐藏”，与实际业务需求“启用/禁用”不符。
2. 后端对状态 `0` 和 `1` 的处理逻辑与前端传值不一致（原逻辑 0=Active, 1=Inactive，容易混淆）。
3. 清空筛选时前端传递 `0` 可能导致后端误判。

**修复方法**：
- **前端 (`list.vue`)**：
  - 修改 Placeholder 为“启用状态”。
  - 选项改为：启用 (Value: 1), 禁用 (Value: 0)。
  - 清空筛选时，参数传递 `-1` (或 null) 而非 `0`。
- **后端 (`ManagerMenuService.cs`)**：
  - 修正状态过滤逻辑：`bool isActive = param.Status == 1;`，确保 `1` 对应启用，`0` 对应禁用。

## 2. 关键字搜索失效问题
**问题现象**：
搜索 `smart_refine` (智能清洗) 等隐藏菜单时无结果，且用户要求默认列表不显示隐藏菜单 (`isIncludeHidden: false`)。

**问题原因**：
原后端逻辑中，如果 `IsIncludeHidden=false`，则无条件过滤掉隐藏菜单。导致即使输入了关键字，也无法搜索到被隐藏的菜单项。

**修复方法**：
- **后端 (`ManagerMenuService.cs`)**：
  - 优化过滤逻辑：仅在 **未指定显示隐藏 且 未进行关键字搜索** 时，才过滤隐藏菜单。
  - `if (!param.IsIncludeHidden && string.IsNullOrWhiteSpace(param.Keyword))`
  - 这样保证在搜索模式下，即使用户默认不看隐藏菜单，也能通过关键字搜出隐藏的目标菜单。
- **前端 (`list.vue`)**：
  - 将 `isIncludeHidden` 参数默认值设为 `false`，保持列表默认整洁。

## 3. 菜单标题栏 UI 间距优化
**问题现象**：
菜单标题列中，图标、标题文字、"系统" Tag 标签挤在一起，缺乏视觉间距。

**修复方法**：
- 在 `list.vue` 中为图标增加 `margin-right: 8px`，为系统标签增加 `margin-left: 8px`。

## 4. 编辑弹窗 UI/UX 深度优化
**问题现象**：
1. 表单字段排布拥挤（一行3个）。
2. Tooltip 图标与标签文字未对齐。
3. 切换 Tab 页时弹窗高度跳动。
4. 开关控件旁边的文字冗余。

**修复方法**：
- **表单布局**：限制每行最多 2 个字段 (`el-col :span="12"`)。
- **对齐优化**：使用 `inline-flex` 布局 (`label-help` class) 确保 Tooltip 问号图标与文字完美垂直居中对齐。
- **尺寸优化**：弹窗宽度增加至 `1000px`，Tab 内容区域设置 `min-height: 450px` 防止高度抖动。
- **控件优化**：Switch 开关使用 `inline-prompt`，将“启用/禁用”文字集成到开关内部。

## 5. 系统菜单核心字段保护
**问题现象**：
系统内置菜单的核心字段允许修改，可能破坏系统功能。

**修复方法**：
- 在 `edit.vue` 中，对核心字段（Code, RouterPath, Component, Redirect, LinkUrl）增加禁用逻辑，仅允许修改名称、排序、备注等字段。

## 修改文件列表
- `admin/src/pages/manager/menu/list.vue`: 修复筛选逻辑、搜索参数、UI 间距。
- `admin/src/pages/manager/menu/edit.vue`: 全面优化弹窗 UI、Tooltip、字段布局及禁用逻辑。
- `server/Services/Manager/ManagerMenuService.cs`: 修正状态过滤逻辑，优化搜索可见性逻辑。
