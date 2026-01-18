# 17-refactoring-proposal.md

## 1. Pinia Stores 命名重构方案

### 当前问题
`src/stores` 目录下文件命名风格不统一，存在 `userStore.js` 和 `enums.js` 混用的情况。

### 推荐方案
建议**去掉 `Store` 后缀**，使用更简洁的模块名。Pinia 的 Store 本质上就是模块化的状态管理，直接使用名词即可。

**文件重命名对照：**
- `userStore.js` -> `user.js`
- `permissionStore.js` -> `permission.js`
- `enums.js` -> `enums.js` (保持不变)
- `index.js` -> `index.js` (统一导出)

**代码修改示例：**

1.  **文件重命名**：直接在文件系统中修改。

2.  **`src/stores/index.js` 统一导出**：
    ```javascript
    import { useUserStore } from './user'
    import { usePermissionStore } from './permission'
    
    // 可以在这里统一导出，方便外部引用
    export {
        useUserStore,
        usePermissionStore
    }
    ```

3.  **组件引用修改**：
    ```javascript
    // Old
    import { useUserStore } from '@/stores/userStore'
    
    // New
    import { useUserStore } from '@/stores/user' 
    // 或者如果使用了 index.js 统一导出
    // import { useUserStore } from '@/stores'
    ```

### 实施步骤
1.  重命名文件。
2.  全局搜索替换引用路径 (`@/stores/userStore` -> `@/stores/user`)。
3.  测试应用是否正常启动。

---

## 2. SCSS 样式文件拆分与规划建议

### 当前问题
`src/assets/scss/style.scss` 承载了所有 CSS，导致文件过大，维护困难。

### 推荐目录结构
建议采用 **7-1 Pattern** 的简化版（Sass 官方推荐架构），将样式拆分为模块。

```
src/assets/scss/
├── base/              # 基础样式
│   ├── _reset.scss    # 浏览器重置
│   ├── _typography.scss # 字体排版
│   └── _base.scss     # 全局 HTML 元素样式
├── utils/             # 工具类 (变量、Mixin、函数)
│   ├── _variables.scss # 全局变量 (颜色、字体大小)
│   ├── _mixins.scss    # 混入
│   └── _functions.scss # 函数
├── components/        # 组件级样式 (Element Plus 覆盖等)
│   ├── _button.scss
│   ├── _card.scss
│   └── ...
├── layout/            # 布局相关
│   ├── _header.scss
│   ├── _sidebar.scss
│   └── ...
├── pages/             # 页面特定样式 (如果非 Scoped)
│   └── _login.scss
└── style.scss         # 主入口文件
```

### 文件内容规划

**`style.scss` (主入口)**
这个文件只负责 `@import` 其他文件，不写具体样式。

```scss
// 1. Utils (Variables, Mixins)
@import 'utils/variables';
@import 'utils/mixins';

// 2. Base
@import 'base/reset';
@import 'base/base';

// 3. Layout
@import 'layout/header';
@import 'layout/sidebar';

// 4. Components
@import 'components/card';
// ...
```

### 对 `main.js` 的影响
**结论：不会有负面影响。**

在 `main.js` 中，你依然只需要引入主入口文件：
```javascript
import './assets/scss/style.scss'
```

构建工具（Vite）会处理 SCSS 的 `@import`，将其编译成一个最终的 CSS 文件。拆分只是为了开发阶段的组织和维护，对最终产物的使用方式没有改变。

### 实施建议
1.  新建目录结构。
2.  将 `style.scss` 中的变量提取到 `utils/_variables.scss`。
3.  将通用的 Mixin 提取到 `utils/_mixins.scss`。
4.  按功能块逐步拆分大文件内容到对应子文件。
5.  确保 `style.scss` 正确 import 所有拆分后的文件。
