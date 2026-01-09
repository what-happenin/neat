# NPM 包管理开发指南

本文档旨在规范前端项目（Vue/React 等）中 NPM 包的安装、移除及镜像源配置，帮助开发人员解决下载慢、依赖冲突等常见问题。

## 1. 基础命令速查

| 操作 | 命令 (npm) | 命令 (yarn) | 命令 (pnpm) |
| :--- | :--- | :--- | :--- |
| **安装依赖** (根据 package.json) | `npm install` | `yarn` | `pnpm install` |
| **安装指定包** (生产依赖) | `npm install <package>` | `yarn add <package>` | `pnpm add <package>` |
| **安装指定包** (开发依赖) | `npm install -D <package>` | `yarn add -D <package>` | `pnpm add -D <package>` |
| **移除包** | `npm uninstall <package>` | `yarn remove <package>` | `pnpm remove <package>` |
| **更新包** | `npm update <package>` | `yarn upgrade <package>` | `pnpm update <package>` |

## 2. 镜像源配置 (解决下载慢)

国内网络环境直接访问 npm 官方源 (`registry.npmjs.org`) 往往较慢或失败，建议使用淘宝镜像源 (现已更新为 `npmmirror.com`)。

### 2.1 临时使用 (推荐用于单次安装)
```bash
# 以安装 vue3-json-viewer 为例
npm install vue3-json-viewer --registry=https://registry.npmmirror.com
```

### 2.2 全局配置 (永久生效)
```bash
# 设置镜像源
npm config set registry https://registry.npmmirror.com

# 验证配置
npm config get registry
# 输出: https://registry.npmmirror.com/
```

### 2.3 使用 nrm 工具管理源 (推荐)
`nrm` 是一个方便的 npm 源管理器，可以快速切换源。

```bash
# 1. 安装 nrm
npm install -g nrm

# 2. 查看可用源
nrm ls

# 3. 切换到淘宝源
nrm use taobao
```

## 3. 常见问题处理

### 3.1 依赖安装报错 (如 ERESOLVE unable to resolve dependency)
这是由于 npm 7+ 版本对依赖冲突检查更严格导致的。

*   **方案 A (推荐)**: 检查 `package.json` 中的依赖版本，尝试升级相关包以消除冲突。
*   **方案 B (暴力)**: 使用 `--legacy-peer-deps` 参数忽略对等依赖检查。
    ```bash
    npm install --legacy-peer-deps
    ```

### 3.2 样式文件找不到 (Failed to resolve import)
例如引入 `vue3-json-viewer` 报错：`Failed to resolve import "vue3-json-viewer/dist/index.css"`。

*   **原因**: 包的版本更新可能导致文件结构变化。
*   **解决**:
    1.  查看 `node_modules/<package_name>` 目录，确认真实文件路径。
    2.  修改引入路径。例如 v2 版本中 CSS 路径变为：
        ```javascript
        import "vue3-json-viewer/dist/vue3-json-viewer.css"
        ```

### 3.3 删除 node_modules 重装
当遇到莫名其妙的依赖问题时，"重启大法"往往有效：

**Windows (PowerShell):**
```powershell
Remove-Item -Recurse -Force node_modules
Remove-Item package-lock.json
npm install
```

**Mac/Linux:**
```bash
rm -rf node_modules package-lock.json
npm install
```

## 4. 实战案例：安装 vue3-json-viewer

1.  **安装包**：
    ```bash
    npm install vue3-json-viewer
    ```
    
2.  **注册插件** (`main.js`)：
    ```javascript
    import JsonViewer from 'vue3-json-viewer'
    // 注意：检查 node_modules 确认 CSS 路径，v2.x 版本通常如下
    import "vue3-json-viewer/dist/vue3-json-viewer.css" 
    
    const app = createApp(App)
    app.use(JsonViewer)
    ```

3.  **使用组件**：
    ```html
    <json-viewer :value="jsonData" copyable boxed sort expanded></json-viewer>
    ```
