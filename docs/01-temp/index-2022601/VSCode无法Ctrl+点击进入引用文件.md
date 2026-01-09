```text
[问题定位] VSCode 无法 Ctrl+点击 “@/xxx” 路径跳转的原因与解决
—— 开始
本质：编辑器的跳转靠 TypeScript/JavaScript 语言服务解析“模块别名”。构建工具（Vite/Webpack）的 alias 生效 ≠ VSCode 语言服务就能识别。需要在项目根配置 jsconfig/tsconfig 的 baseUrl/paths，且包含 .vue 文件，Volar 接管 SFC 才能跳转。
—— 结束
```

一、先确认构建工具 alias（已用 Vite/Vue3 常见写法举例）

```ts:vite.config.ts
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import path from 'node:path'

export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, 'src'),
    },
  },
})
```

或 Webpack:

```js:vue.config.js
const path = require('path')
module.exports = {
  configureWebpack: {
    resolve: { alias: { '@': path.resolve(__dirname, 'src') } }
  }
}
```

二、让 VSCode 能解析 “@” 映射（TypeScript 项目）

```json:tsconfig.json
{
  "compilerOptions": {
    "baseUrl": ".",                  // 以项目根为基准
    "paths": {
      "@/*": ["src/*"]               // 关键：映射 @ 到 src
    },
    "types": ["vite/client"]         // Vite 环境类型声明
  },
  "include": [
    "src/**/*.ts",
    "src/**/*.d.ts",
    "src/**/*.tsx",
    "src/**/*.vue"                   // 关键：让语言服务扫描 .vue
  ],
  "exclude": ["node_modules", "dist"]
}
```

三、仅 JavaScript 项目则使用 jsconfig.json

```json:jsconfig.json
{
  "compilerOptions": {
    "baseUrl": ".",
    "paths": { "@/*": ["src/*"] },
    "checkJs": false
  },
  "include": ["src/**/*"]
}
```

四、VSCode 与插件设置（Vue3 推荐）

- 安装并启用 Volar 插件（替代 Vetur）。
- 设置接管模式（可选但推荐）：
  - VSCode 设置中启用：vue.enableTakeOverMode = true
- 使用工作区 TypeScript（可选）：设置 "typescript.tsdk" 指向 node_modules/typescript/lib
- 修改配置后：命令面板执行 “TypeScript: Restart TS server” 或重载窗口。

五、多工作区/Monorepo 注意

- jsconfig/tsconfig 要放在包含 src 的根目录。
- 若使用子包（packages/app），在子应用下放 tsconfig.app.json，并在根 tsconfig.json 使用 references；或在子应用单独配置 baseUrl/paths。

六、可选增强（仅改善体验，非必须）

- Path Intellisense 插件映射（便于自动补全）：

```json:settings.json
{
  "path-intellisense.mappings": { "@": "${workspaceFolder}/src" }
}
```

- ESLint 解析（仅为 import 校验，不影响跳转）：

```json:.eslintrc
{
  "settings": {
    "import/resolver": {
      "alias": { "map": [["@", "./src"]], "extensions": [".js", ".ts", ".vue"] }
    }
  }
}
```

七、Checklist（按序操作）

1) vite.config.ts/webpack alias: “@ -> src”
2) 根目录新增 tsconfig.json 或 jsconfig.json（见上）
3) 安装启用 Volar，必要时开启接管模式
4) VSCode 重启 TS 服务/重载窗口
5) 再次 Ctrl+点击 "@/components/..." 验证跳转

做到以上，import Pager from '@/components/table/Pager.vue' 这类路径在 VSCode 中即可正常 Ctrl+点击跳转。
