---
title: 前端多语言集成方案
---

# 前端多语言集成方案

## 1. requirements概述
本方案基于 Vue 3 + Element Plus 技术栈，采用 i18n 标准实现前端国际化。核心目标是支持动态语言切换、模块化语言包管理、以及与后端多语言方案的无缝集成（通过 Accept-Language 头）。方案需兼顾工程化规范（统一命名、自动化工具）与团队协作流程（变更审查、版本管理），并预留扩展接口以支持未来第三方集成与按需加载，最终形成完整的技术文档与标准示例。

---

## 2. 详细设计方案

### 2.1 技术选型与环境
*   **核心库**: `vue-i18n` (v9, Composition API模式)
*   **UI 框架支持**: `element-plus` 自带的多语言配置
*   **构建工具**: Vite
*   **存储**: `localStorage` (持久化用户选择) + JSON/TS 语言包

### 2.2 目录结构设计
建议在 `src` 下建立 `locales` 目录，按语言和模块拆分，便于维护和团队协作。

```text
src/
└── locales/
    ├── index.js          # i18n 初始化配置入口
    ├── zh-CN/            # 中文语言包目录
    │   ├── index.js      # 中文入口（聚合各模块）
    │   ├── common.js     # 通用词条
    │   ├── menu.js       # 菜单相关
    │   └── ...           # 其他业务模块
    └── en-US/            # 英文语言包目录
        ├── index.js      # 英文入口（聚合各模块）
        ├── common.js     # 通用词条
        └── ...
```

### 2.3 核心代码实现

#### 2.3.1 安装依赖
```bash
npm install vue-i18n
```

#### 2.3.2 语言包定义 (模块化示例)

**1. 模块文件 (src/locales/zh-CN/common.js)**
```javascript
export default {
  search: '搜索',
  reset: '重置',
  add: '新增',
  // ...
}
```

**2. 语言入口 (src/locales/zh-CN/index.js)**
```javascript
import zhCn from 'element-plus/dist/locale/zh-cn.mjs' // Element Plus 中文包
import common from './common'
import menu from './menu'

export default {
  el: zhCn, // 集成 Element Plus 语言包
  common,
  menu,
  // ...
}
```

#### 2.3.3 初始化 i18n (src/locales/index.js)
```javascript
import { createI18n } from 'vue-i18n'
import zhCN from './zh-CN'
import enUS from './en-US'

// 获取本地缓存语言，默认中文
const savedLang = localStorage.getItem('app_lang') || 'zh-CN'

const i18n = createI18n({
    legacy: false, // 使用 Composition API 模式
    globalInjection: true, // 全局注入 $t
    locale: savedLang,
    fallbackLocale: 'zh-CN',
    messages: {
        'zh-CN': zhCN,
        'en-US': enUS
    }
})

export default i18n
```

#### 2.3.4 挂载到 App (src/main.ts)
```typescript
import { createApp } from 'vue'
import App from './App.vue'
import ElementPlus from 'element-plus'
import i18n from './locales'

const app = createApp(App)

// 动态使用 Element Plus 的语言包
// 注意：需要在 App.vue 中配合 <el-config-provider :locale="locale"> 使用
app.use(i18n)
app.use(ElementPlus) 
app.mount('#app')
```

#### 2.3.5 App.vue 配置 (集成 Element Plus 国际化)
```html
<template>
  <el-config-provider :locale="elLocale">
    <router-view />
  </el-config-provider>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'

const { messages, locale } = useI18n()
// 获取当前 Element Plus 语言包
const elLocale = computed(() => messages.value[locale.value].el)
</script>
```

### 2.4 后端兼容性 (Axios 拦截器)
确保请求头携带 `Accept-Language`，与后端 `HttpLanguageContext` 对应。

```typescript
// src/utils/request.ts
import axios from 'axios'
import i18n from '@/locales'

const service = axios.create({ /* ... */ })

service.interceptors.request.use(
    config => {
        // 从 i18n 实例获取当前语言
        // 注意：在非组件中使用 i18n.global.locale.value
        const currentLang = i18n.global.locale.value 
        config.headers['Accept-Language'] = currentLang
        return config
    },
    error => Promise.reject(error)
)
```

### 2.5 语言切换组件 (src/components/common/LangSwitch.vue)
封装通用的语言切换组件，支持自定义颜色样式，方便在不同背景下复用。

```html
<template>
  <el-dropdown trigger="click" @command="handleLangChange" class="lang-switch">
    <span class="el-dropdown-link" :class="props.colorClass">
      {{ locale === 'zh-CN' ? '中文' : 'En' }}
      <el-icon class="el-icon--right"><ArrowDown /></el-icon>
    </span>
    <template #dropdown>
      <el-dropdown-menu>
        <el-dropdown-item command="zh-CN">简体中文</el-dropdown-item>
        <el-dropdown-item command="en-US">English</el-dropdown-item>
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>

<script setup>
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { ArrowDown } from '@element-plus/icons-vue'
import { useEnumStore } from '../../stores/enums.js'

const props = defineProps({
  colorClass: {
    type: String,
    default: ''
  }
})

const { locale } = useI18n()
const enumStore = useEnumStore()

const handleLangChange = (lang) => {
  locale.value = lang
  localStorage.setItem('app_lang', lang)
  // 清除枚举缓存，确保重新加载语言
  enumStore.clear() 
  location.reload()
}
</script>

<style scoped>
.el-dropdown-link {
  cursor: pointer;
  display: flex;
  align-items: center;
  outline: none;
}
</style>
```

### 2.6 开发与协作规范
1.  **命名规范**:
    *   **模块化**: `模块名.功能.字段` (例: `login.form.username`)
    *   **通用词**: `common.action` (例: `common.submit`)
2.  **开发流程**:
    *   开发人员在 `zh-CN.ts` 中添加中文词条。
    *   定期 (如每周) 将新增词条同步给翻译人员或使用工具翻译到 `en-US.ts`。
3.  **代码中使用**:
    *   Template: `\{\{ $t('login.title') \}\}`
    *   Script: `const { t } = useI18n(); const msg = t('common.success');`

### 2.7 扩展性说明
*   **按需加载**: 未来若语言包体积过大，可利用 `import()` 动态导入 `messages`，然后使用 `i18n.global.setLocaleMessage` 动态设置。
*   **服务端热更新**: 可在应用启动时调用后端 API 获取最新的 JSON 语言包，覆盖本地配置。

### 3. 使用指南

#### 3.1 模板中使用 (Template)
在 Vue 模板中，使用 `$t()` 方法获取多语言文本。

```html
<template>
  <el-button>{{ $t('common.search') }}</el-button>
  <el-input :placeholder="$t('common.placeholder.input')" />
</template>
```

#### 3.2 脚本中使用 (Script Setup)
在 `<script setup>` 中，使用 `useI18n` hook。

```javascript
<script setup>
import { useI18n } from 'vue-i18n'
import { ElMessage } from 'element-plus'

const { t } = useI18n()

const handleSubmit = () => {
  ElMessage.success(t('common.success'))
}
</script>
```

#### 3.3 非组件文件使用 (JS/TS Files)
在普通 JS/TS 文件（如路由、API 拦截器）中，需引入 `i18n` 实例。

```javascript
import i18n from '@/locales/index.js'

// 使用 global.t
const message = i18n.global.t('common.error')
// 获取当前语言
const currentLang = i18n.global.locale.value
```

#### 3.4 切换语言
```javascript
import { useI18n } from 'vue-i18n'

const { locale } = useI18n()

const changeLanguage = (lang) => {
  locale.value = lang
  localStorage.setItem('app_lang', lang)
  // 建议刷新页面以确保所有状态重置
  window.location.reload()
}
```
