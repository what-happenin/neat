---
title: theme-color-scheme文档
---

# theme-color-scheme文档

## 概述
本项目已实现主题色统一管理,菜单配色会自动跟随主题色变化。

## 配置位置
主题变量定义在: `src/assets/scss/style.scss`

## 主题变量说明

### Element Plus 主题色
```css
:root {
  /* 主色调 - 修改这个值即可改变整体主题色 */
  --el-color-primary: #1890ff;
  
  /* 主色调衍生色(自动跟随主色调) */
  --el-color-primary-light-3: #79bbff;
  --el-color-primary-light-5: #a0cfff;
  --el-color-primary-light-7: #c6e2ff;
  --el-color-primary-light-8: #d9ecff;
  --el-color-primary-light-9: #ecf5ff;
  --el-color-primary-dark-2: #337ecc;
}
```

### 菜单配色变量(自动跟随主题色)
```css
:root {
  /* 菜单主色 - 使用主题色 */
  --menu-primary-color: var(--el-color-primary);
  
  /* 菜单激活背景色 - 使用主题色 */
  --menu-active-bg: var(--el-color-primary);
  
  /* 菜单激活文字色 */
  --menu-active-text: #f3f3f3;
  
  /* 菜单悬停背景色 - 使用主题浅色 */
  --menu-hover-bg: var(--el-color-primary-light-9);
  
  /* 菜单图标色 - 使用主题色 */
  --menu-icon-color: var(--el-color-primary);
  
  /* 菜单普通文字色 */
  --menu-text-color: #606266;
  
  /* 菜单次要文字色 */
  --menu-text-secondary: #c0c0c0;
}
```

## 如何修改主题色

### 方式一:修改主色调(推荐)
只需修改 `--el-color-primary` 的值,菜单和所有按钮会自动跟随变化:

```css
:root {
  --el-color-primary: #1890ff; /* 改成你想要的颜色 */
}
```

### 方式二:单独调整菜单色
如果需要菜单使用不同的颜色,可以修改菜单变量:

```css
:root {
  /* 菜单使用独立的颜色 */
  --menu-active-bg: #ff6b6b;
  --menu-icon-color: #ff6b6b;
}
```

## 常见主题色方案

### 蓝色系(当前)
```css
--el-color-primary: #1890ff;
```

### 绿色系
```css
--el-color-primary: #52c41a;
```

### 紫色系
```css
--el-color-primary: #722ed1;
```

### 橙色系
```css
--el-color-primary: #fa8c16;
```

### 红色系
```css
--el-color-primary: #f5222d;
```

## 注意事项
1. 修改主题色后,需要重新编译项目才能生效
2. 建议使用色彩对比度检查工具,确保文字可读性
3. 如果需要更复杂的主题切换,建议使用 CSS 变量动态切换

## 影响范围
- ✅ Element Plus 所有组件(按钮、链接、表单等)
- ✅ 侧边栏菜单(图标、激活状态、悬停效果)
- ✅ 页面中所有使用主题色的元素

## 技术实现
- 使用 CSS 自定义属性(CSS Variables)
- 菜单组件 `DtMenu.vue` 中所有颜色使用变量引用
- 实现了主题色的统一管理和自动同步

