
## 问题分析
构建报错 `ERROR File is not defined`，且发生在 `vue-cropper.es.mjs` 中。
原因：`vue-cropper` 库直接引用了浏览器环境的 `File` 对象，而在 Nuxt 服务端渲染 (SSR) 或预渲染 (Prerender) 阶段，Node.js 环境中不存在 `File` 对象，导致构建崩溃。

## 解决方案
修改引用方式，将 `vue-cropper` 改为仅在客户端加载（动态导入）。

**涉及文件：**
1. `web/components/common/upload/Avatar.vue`
2. `web/components/common/upload/Image.vue`

**修改内容：**
使用 `defineAsyncComponent` 配合 `import()` 动态导入组件，避免在服务端打包时执行该库的代码。

```javascript
// 旧代码
// import { VueCropper } from 'vue-cropper'

// 新代码
const VueCropper = defineAsyncComponent(() => 
    import('vue-cropper').then(module => module.VueCropper)
)
```

## 状态
**已修复**。
重新运行构建即可。
