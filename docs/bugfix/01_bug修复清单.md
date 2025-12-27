### 1. Bug 复述

你指出的 Bug 如下（共 8 点）：

1.  **前端异常错误提示拦截优化**：需要优化错误拦截逻辑。
2.  **错误提示不明确**：当题目关联的题库不存在时，前端提示 "Request failed with status code 400"，没有展示后端返回的正确错误信息。
3.  **网络错误提示不准确**：后端服务未启动时，前端提示的 "Network Error" 不够友好/准确。
4.  **非管理员无法登录/获取信息报错**：除了管理员之外的账号无法登录。表现为能跳转进首页，但获取用户信息接口报错，功能无法点击。
5.  **请求日志缺失头信息**：请求日志中的 Request Headers 信息丢失。
6.  **系统设置加载报错（LINQ 错误）**：加载系统设置界面接口报错，导致题目上传读取不到配置。这是因为重新迁移后所有配置都没加载。
7.  **角色类型显示为数字**：普通用户的角色类型显示了一个数字（需要解释角色类型和角色名称的区别）。
8.  **注销登录未调用接口**：注销登录功能只在前端清除了状态，没有调用后端的注销接口。



---

### 2. 代码猜测与分析 (基于现有代码库)

我通过阅读代码，对上述 Bug 的成因进行了分析：

#### **Bug 1, 2, 3: 前端错误拦截与提示问题**
*   **代码位置**: `admin/src/request/index.js` (响应拦截器部分)
*   **分析**:
    *   目前的响应拦截器（`instance.interceptors.response`）主要只处理了 `401` (Token 过期) 的情况。
    *   **关于 400 错误 (#2)**: 当后端返回 400 状态码时（通常包含业务错误信息，如 `ResponseException` 抛出的消息），axios 会进入 `error` 回调。目前的拦截器直接 `return Promise.reject(error)`，没有提取 `error.response.data.message` 来弹窗提示。导致页面只能显示 axios 默认的 "Request failed with status code 400"。 已修复
    *   **关于网络错误 (#3)**: 当后端服务没启动时，axios 返回的 `error.response` 为空，`error.message` 通常是 "Network Error"。拦截器没有针对这种情况做判断和汉化处理（例如提示“连接服务器失败”）。 已修复

#### **Bug 4: 非管理员账号获取用户信息报错** 
*   **代码位置**: `server/API/Controllers/Manager/ManagerController.cs` 的 `GetInfo` 方法
*   **分析**:
    *   `GetInfo` 方法定义如下：
        ```csharp
        [HttpGet("/account/manager/info")]
        public async Task<IActionResult> GetInfo([FromQuery] BaseParameter param)
        ```
    *   **核心原因**: 该方法**缺少 `[Authorize]` 特性**。
    *   虽然代码中调用了 `_userService.GetUserId()`，但在没有 `[Authorize]` 保护的情况下，如果全局没有强制鉴权策略，该接口可能被视为匿名访问（或者 User Principal 未正确构建），导致 `GetUserId()` 返回 0。
    *   随后代码执行 `_managerService.QueryAsync(x => x.UserId == userId ...)`，因为 `UserId` 为 0，数据库查不到记录，从而抛出 "用户不存在或已删除" 的错误。
    *   这就是为什么用户能进入首页（前端可能有 Token），但加载用户信息接口失败。

#### **Bug 5: 请求日志缺失头信息**  已修复
*   **代码位置**: `server/Model/Entities/Manager/ManagerLogs.cs` 和 `GlobalRequestFilter.cs`
*   **分析**:
    *   虽然 `GlobalRequestFilter` 中编写了获取 Header 的逻辑，但是 **`ManagerLogs` 实体类中根本没有 `Headers` 这个属性字段**。
    *   Entity Framework Core 在保存日志时，因为数据库表和实体都没有这个字段，所以请求头信息被直接丢弃了，没有存入数据库。

#### **Bug 6: 系统设置接口报错 (LINQ 翻译错误)** 已修复
*   **代码位置**: `server/API/Controllers/System/SettingController.cs` (第 38 行左右)
*   **分析**:
    *   代码中使用了：`x.Type.Equals(type.ToString(), StringComparison.OrdinalIgnoreCase)`。
    *   **原因**: EF Core 的 LINQ Provider **不支持** 将 `StringComparison.OrdinalIgnoreCase` 翻译成 SQL 语句。这会导致运行时抛出 "could not be translated" 异常。
    *   这直接导致系统配置无法加载，进而影响所有依赖配置的功能（如题目上传）。

#### **Bug 7: 角色类型显示数字** 已修复
*   **代码位置**: `admin/src/pages/manager/list.vue`
*   **分析**:
    *   **角色类型 (RoleType)** 通常是一个枚举 (Enum) 或整数 ID（如 0, 1, 2），用于代码逻辑判断（例如 0=超级管理员, 1=普通管理员）。
    *   **角色名称 (RoleName)** 是用于显示的中文字符串（如 "超级管理员"）。
    *   前端列表可能直接显示了 `RoleType` 字段，或者是因为某些用户的 `Role` 关联为空，导致回退显示了类型 ID。
    *   **区别**: 类型是给程序看的唯一标识，名称是给用户看的。

#### **Bug 8: 注销登录未调用后端接口** 已修复
*   **代码位置**: `admin/src/stores/userStore.js`
*   **分析**:
    *   前端的 `logout` action 目前代码如下：
        ```javascript
        logout() {
            this.token = {};
            http.removeToken()
            router.replace({path: '/login'})
        }
        ```
    *   它只清除了浏览器的本地 Token，**完全没有发起网络请求**。
    *   后端 `AuthorizeController` 中其实是有注销接口的 (`/api/system/auth/logout`)，前端需要补上这个调用。

---
