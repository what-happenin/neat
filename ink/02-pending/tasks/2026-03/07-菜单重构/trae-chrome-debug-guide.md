# 使用 Trae 配置 Chrome 调试指南

本文档将指导你如何配置 Trae 以便直接在 IDE 中调试 Chrome 浏览器中的前端页面。

## 前置条件

1.  已安装 **Google Chrome** 浏览器。
2.  已安装 **Trae** (或 VS Code)。
3.  确保你的前端项目（如 Vue/React）已启动并运行（例如运行在 `http://localhost:5200`）。

## 步骤一：创建启动配置文件

1.  在 Trae 中打开你的项目根目录。
2.  找到或创建 `.vscode` 文件夹。
3.  在 `.vscode` 文件夹中创建或编辑 `launch.json` 文件。

## 步骤二：配置 launch.json

将以下配置复制到你的 `launch.json` 文件中。

```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "type": "chrome",
      "request": "launch",
      "name": "Debug Chrome",
      "url": "http://localhost:5200", 
      "webRoot": "${workspaceFolder}/admin/src",
      "sourceMaps": true,
      "userDataDir": "${workspaceFolder}/.vscode/chrome-debug-profile"
    }
  ]
}
```

### 关键配置项说明：

*   **url**: 你的前端项目运行地址。请根据实际情况修改端口号（例如 `http://localhost:3000` 或 `http://localhost:5200`）。
*   **webRoot**: 前端源代码的根目录。
    *   如果你的 `package.json` 在项目根目录，通常是 `${workspaceFolder}/src`。
    *   如果你的项目是多模块结构（如 `neat` 项目），且前端代码在 `admin` 目录下，则应设置为 `${workspaceFolder}/admin/src`。
*   **userDataDir**: 指定 Chrome 的用户数据目录。设置此项可以避免与你日常使用的 Chrome 实例冲突，每次调试都会启动一个干净的 Chrome 实例。

## 步骤三：启动调试

1.  确保你的前端开发服务器已经启动（例如运行了 `npm run dev`）。
2.  点击 Trae 左侧边栏的 **运行和调试 (Run and Debug)** 图标（或者按 `Ctrl+Shift+D`）。
3.  在顶部的下拉菜单中选择 **"Debug Chrome"**。
4.  点击绿色的 **开始调试 (Start Debugging)** 按钮（或按 `F5`）。

此时，Trae 会自动打开一个新的 Chrome 窗口并加载你的页面。

## 步骤四：开始调试

1.  **设置断点**：在 Trae 的代码编辑器中，找到你想要调试的 `.js` 或 `.vue` 文件，点击行号左侧的空白处设置红点（断点）。
2.  **触发操作**：在弹出的 Chrome 窗口中进行操作，触发相应的代码逻辑。
3.  **命中断点**：当代码执行到断点处时，Trae 会自动暂停执行。
4.  **查看变量**：
    *   鼠标悬停在变量上查看其值。
    *   在左侧的 **变量 (Variables)** 视图中查看当前作用域的所有变量。
    *   在 **调试控制台 (Debug Console)** 中输入表达式进行求值。

## 常见问题排查

### 1. 断点变成灰色（未绑定）
*   **原因**：通常是 `webRoot` 配置不正确，或者 Source Maps 未正确生成。
*   **解决**：
    *   检查 `launch.json` 中的 `webRoot` 是否指向了包含源代码的正确目录。
    *   确保 `vite.config.js` 或 `vue.config.js` 中开启了 Source Map（通常开发模式默认开启）。

### 2. 无法连接到 Chrome
*   **原因**：可能是 Chrome 已经在运行且未开启远程调试端口，或者端口被占用。
*   **解决**：确保使用了 `userDataDir` 配置，这样会启动一个独立的 Chrome 实例，避免与现有 Chrome 冲突。

### 3. 跨域问题
*   调试模式下的 Chrome 也是浏览器，依然受同源策略限制。如果遇到跨域问题，请确保后端配置了 CORS 或前端配置了代理。
