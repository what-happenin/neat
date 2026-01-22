---
title: 前端组件重构任务：移除 Dt 前缀
---

# 前端组件重构任务：移除 Dt 前缀

## 1. 重构方案

### 1.1 目标
将 `admin/src/components` 目录下所有以 `Dt` 开头的组件重命名，移除 `Dt` 前缀，并同步更新所有引用。

### 1.2 策略
*   **文件重命名**：`DtEditor.vue` -> `Editor.vue`
*   **内容替换**：
    *   `import DtEditor` -> `import Editor`
    *   `components: { DtEditor }` -> `components: { Editor }`
    *   `<DtEditor>` -> `<Editor>`
    *   `<dt-editor>` -> `<editor>` (kebab-case)
*   **特殊映射**（为避免冲突）：
    *   `DtMenu` -> `TreeMenu` (避免与 HTML `<menu>` 冲突)
    *   `DtLocation` -> `LocationBar` (避免与 `window.location` 混淆)
    *   `DtConfig` -> `SiteConfig` (避免通用词冲突)

### 1.3 潜在风险与规避
*   **命名冲突**：已通过特殊映射表规避已知高风险词汇。
*   **全局组件注册**：脚本已包含 `main.js` 的扫描替换。

---

## 2. 执行脚本

脚本位置：`scripts/dev/refactor_frontend.py`

### 执行记录
- **时间**：2025-12-27
- **状态**：已执行
- **结果**：
  - 共扫描并处理 17 个组件。
  - 修改了 85 个引用文件。
  - 完成了文件重命名。

### 脚本内容备份

```python
import os
import re
import sys

# 配置
PROJECT_ROOT = r'c:\Users\hongj\source\my-projects\edua\admin\src'
COMPONENTS_DIR = os.path.join(PROJECT_ROOT, 'components')
# 需要扫描并替换内容的文件类型
TARGET_EXTENSIONS = ('.vue', '.js', '.ts')

# 特殊映射表：旧名称 -> 新名称 (不包含 .vue 后缀)
SPECIAL_MAPPINGS = {
    'DtMenu': 'TreeMenu',      
    'DtLocation': 'LocationBar', 
    'DtConfig': 'SiteConfig',    
}

def get_rename_map():
    # ... (详见实际脚本文件)
    pass
```

## 3. 后续验证
请运行项目验证功能：
```bash
cd admin
npm run dev
```
检查重点：
1. 侧边栏菜单 (`TreeMenu`) 是否正常显示。
2. 顶部面包屑导航 (`LocationBar`) 是否正常。
3. 全局配置页面 (`SiteConfig`) 是否正常。
