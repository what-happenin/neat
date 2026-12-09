---
title: 前端登录 / 登出与 Token 对接指南
lastUpdated: true
---

# 前端登录 / 登出与 Token 对接指南

> 这篇文档从“前端视角”整理：
>
> - 登录页面应该怎么调后端接口？
> - Token 保存在什么地方？
> - axios 请求如何自动带上 Token？
> - Token 过期后前端是怎么刷新 / 重新登录的？

主要参考代码：

- 登录页面：`clients/admin/src/pages/account/login.vue`
- Token 读写：`clients/admin/src/utils/auth.ts`（存取 key 集中在 `clients/admin/src/utils/storage.ts`）
- 请求封装与拦截器：`clients/admin/src/request/http.ts`
- 用户状态（Pinia）：`clients/admin/src/stores/user.ts`
- 路由守卫：`clients/admin/src/router/index.ts`

---

## 1. 整体流程总览

用一句话描述前端侧逻辑：

> 登录页提交账号/密码 + 验证码 → 拿到 AccessToken + RefreshToken → 存到 localStorage + Pinia →
> 之后所有 axios 请求自动在请求头带上 Authorization: Bearer xxx →
> 如果后端返回 401（Token 过期），前端自动用 RefreshToken 换新 Token →
> 换新失败或没有 RefreshToken -> 本地清登录态并跳回登录页（expireSession，不调后端登出）。

可以对照下面几个关键文件一起看。

---

## 2. Token 在前端是怎么存的

Token 读写封装在：`clients/admin/src/utils/auth.ts`；localStorage 的键名统一在
`clients/admin/src/utils/storage.ts` 的 `STORAGE_KEYS` 里定义。

### 2.1 存储位置与格式

键名定义（节选）：

```ts
// utils/storage.ts
export const STORAGE_KEYS = {
  token: 'admin_token', // 登录令牌
  lang: 'app_lang', // 界面语言
  // ...theme / menuUrl 等其它键
}
```

三个工具函数：

- 获取 Token（无令牌或解析失败时返回 `null`，空对象也视为无令牌）：

```ts
export function getToken(): TokenPair | null {
  const jsonStr = getItem(TokenKey)
  if (!jsonStr)
    return null
  const tokenObj: TokenPair = JSON.parse(jsonStr)
  return Object.keys(tokenObj).length > 0 ? tokenObj : null
}
```

- 存入 Token（`extra` 用于透传 `forceChangePassword` 等附加字段）：

```ts
export function setToken(accessToken: string, refreshToken: string, extra: Record<string, unknown> = {}): void {
  const token = { accessToken, refreshToken, ...extra }
  setItem(TokenKey, JSON.stringify(token))
}
```

- 删除 Token：

```ts
export function removeToken(): void {
  removeItem(TokenKey)
}
```

也就是说：
**Token 是以 JSON 字符串的形式保存在 `localStorage["admin_token"]` 里**，至少包含两个字段：

```json
{ "accessToken": "xxx", "refreshToken": "yyy" }
```

> 提示：`clients/admin/src/request/index.ts` 是兼容层，把 `getToken / setToken / removeToken` 挂到默认导出对象上，所以页面里可继续用 `http.getToken()`；真实实现都在 `utils/auth.ts`。

### 2.2 Pinia 中的用户状态

文件：`clients/admin/src/stores/user.ts`

关键结构（省略部分实现细节）：

```ts
export const useUserStore = defineStore('userStore', {
  state: (): UserState => ({
    // 无令牌时 getToken() 返回 null，这里兜底为空对象（isLoggedIn 依据 accessToken 判断）
    token: http.getToken() ?? {},
  }),
  getters: {
    isLoggedIn: (state): boolean => !!state.token.accessToken,
  },
  actions: {
    login(token: UserToken) {
      this.token = token
      const extra: Record<string, unknown> = {}
      if (token.forceChangePassword)
        extra.forceChangePassword = token.forceChangePassword
      http.setToken(token.accessToken!, token.refreshToken!, extra)
      // 被要求强制改密时先跳改密页，否则回首页
      router.push({ path: token.forceChangePassword ? '/identity/password' : '/' })
    },
    // 仅同步状态、不跳转（Token 自动刷新后调用，并触发菜单重载）
    updateToken(token: UserToken) { /* ... */ },
    // 只清本地：Pinia + localStorage + 权限缓存/动态路由；不发请求、不跳转
    clearSession() { /* ... */ },
    // 本地失效并跳 /login；**不调后端登出**（避免把该账号其它设备一起踢下线）
    expireSession() { /* ... */ },
    async logout() { /* 调后端登出 → clearSession → 跳 /login */ },
  },
})
```

前端登录后的“单一事实来源”是这个 `userStore.token`，
`isLoggedIn` 只是判断有没有 `accessToken`。除 `login / logout` 外，
还有三个直接操作登录态的 action：`updateToken`（刷新后同步）、`clearSession`（仅清本地）、
`expireSession`（清本地并跳登录页）。

---

## 3. 登录接口如何对接

### 3.1 登录页面如何调后端

示例（账号模块登录页）：
`clients/admin/src/pages/account/login.vue`

核心逻辑（提交表单时，走生成客户端，禁止手写 URL）：

```ts
const authApi = createAuthApi(AuthorizeApi)

const res = await authApi.apiAuthV1AuthLoginPost({
  userName: datas.model.userName, // 注意字段是 userName，不是 username
  password: datas.model.password,
  codeKey: datas.model.codeKey,
  codeValue: datas.model.codeValue,
})
const data = (res.data as unknown as Tokens) || {}
userStore.login({
  accessToken: data.accessToken,
  refreshToken: data.refreshToken,
  forceChangePassword: data.forceChangePassword,
})
```

几个要点：

- 请求地址：`POST /api/auth/v1/auth/login`（由生成客户端 `AuthorizeApi.apiAuthV1AuthLoginPost` 封装，对应后端 `AuthorizeController` 的登录接口）；
- 提交数据结构要和后端 `LoginDto` 对上，字段名为 `userName / password / codeKey / codeValue`；
- 成功后，不要自己操作 localStorage，而是调用 `userStore.login(...)`：
    - 把 token 写入 Pinia；
    - 再写入 localStorage；
    - 然后跳转（默认首页 `/`；若 `forceChangePassword` 为真则跳改密页）。

如果你以后新增别的登录页面，只要：

1. 调用同一个登录接口（走对应的生成客户端方法）；
2. 在拿到 token 后同样调用 `userStore.login(tokenObj)`；
就能复用现有的 Token 管理逻辑。

### 3.2 登录状态检查：路由守卫

文件：`clients/admin/src/router/index.ts`

核心逻辑（用返回值表达跳转意图，不再用 `next()`）：

```ts
router.beforeEach(async (to) => {
  const userStore = useUserStore()
  const permissionStore = usePermissionStore()

  // 已登录但动态路由尚未装载：先装载，再按 path 重新导航
  if (userStore.isLoggedIn && !permissionStore.routesLoaded) {
    const ok = await permissionStore.loadRoutes()
    if (!ok)
      return permissionStore.loadRoutesUnauthorized ? '/login' : true
    return { path: to.path, query: to.query, hash: to.hash, replace: true }
  }

  // 没有命中任何路由 / 需要登录但未登录：一律回登录页
  if (to.matched.length === 0)
    return '/login'
  if (to.matched.some(record => record.meta.requiresAuth) && !userStore.isLoggedIn)
    return '/login'

  // 被要求强制改密时，除改密页外一律先跳改密页
  if (userStore.token.forceChangePassword && to.path !== '/account/force-password')
    return '/account/force-password'

  return true
})
```

也就是说：

- 全局守卫用「返回值表达跳转意图」`return '/login'`，不再调用 `next()`；
- 只有 `meta.requiresAuth = true` 的路由才检查登录；`isLoggedIn == false` 时回 `/login`；
- 已登录但动态菜单尚未装载时，先 `permissionStore.loadRoutes()` 再按原 path 重新导航；
- 被要求强制改密（`token.forceChangePassword`）时，除改密页外一律先跳 `/account/force-password`。

---

## 4. axios 如何自动带上 Authorization 头

所有请求封装在：`clients/admin/src/request/http.ts`

### 4.1 请求拦截器：自动加 Bearer Token

```ts
service.interceptors.request.use((config) => {
  // 1. 注入 Token
  const tokenObj = getToken()
  if (tokenObj && tokenObj.accessToken)
    config.headers.Authorization = `Bearer ${tokenObj.accessToken}`

  // 2. 多语言请求头
  config.headers['Accept-Language'] = getItem(STORAGE_KEYS.lang) || 'zh-CN'

  return config
}, error => Promise.reject(error))
```

这意味着：

- 只要 `localStorage` 里有 Token，每个请求都会自动带上：
    - `Authorization: Bearer {accessToken}`
- 页面代码层面，无需每次手动设置 Authorization 头。

### 4.2 响应拦截器：处理 Token 过期

```ts
service.interceptors.response.use((response) => {
  // ...
  return response.data
}, (error) => {
  const resp = error.response

  // 场景：logout / retoken 自身失败不重试
  if (error.config && (error.config.url.includes(AUTH_API_PATHS.logout) || error.config.url.includes(AUTH_API_PATHS.retoken)))
    return Promise.reject(error)

  if (resp && resp.status === 401) {
    // 被强制下线（登出/改密/禁用/改角色/注销）后端回写 token-revoked: true，直接清理登录态
    if (String(resp.headers['token-revoked']).toLowerCase() === 'true') {
      handleKickedOut()
      return Promise.reject(error)
    }
    return handleTokenRefresh(error)
  }

  if (resp && resp.status === 403) {
    /* 无权限：提示 data.message 或默认文案 */
  }

  return Promise.reject(error)
})
```

约定：

- Token 过期 / 无效统一按 **HTTP 状态码 `401`** 判定（不再依赖 `token-expired` 响应头）；
- 若响应头带 `token-revoked: true`（登出 / 改密 / 禁用 / 改角色 / 注销），说明会话已在服务端被吊销，直接清理登录态并提示，**不再走刷新**；
- 普通 `401` 才尝试 `handleTokenRefresh(error)` 用 RefreshToken 续期；
- `403` 代表「已认证但无权限」，只提示，不刷新、不跳登录。

### 4.3 刷新 Token 的前端实现

函数 `handleTokenRefresh` 定义在同一文件：

```ts
function handleTokenRefresh(error: AxiosError): Promise<unknown> {
  const store = useUserStore()
  const config = error.config as InternalAxiosRequestConfig
  const tokenObj = getToken()

  // 没有 RefreshToken：直接清登录态
  if (!tokenObj || !tokenObj.refreshToken) {
    handleUnauthorized()
    return Promise.reject(error)
  }

  if (!isRefreshing) {
    isRefreshing = true
    // 独立实例 + 生成客户端请求，避免拦截器干扰（不手写 URL）
    const refreshClient = axios.create({ baseURL: service.defaults.baseURL })
    const refreshApi = new AuthorizeApi(new AuthConfiguration({ basePath: '' }), '', refreshClient)

    return new Promise((resolve, reject) => {
      refreshApi.apiAuthV1AuthRetokenPost({ refreshToken: tokenObj.refreshToken })
        .then((res) => {
          const payload = res.data as unknown as { data?: Tokens } & Tokens
          const data: Tokens = payload.data || payload
          const { accessToken, refreshToken } = data
          setToken(accessToken, refreshToken as string)
          // 同步 Pinia Store 状态并触发菜单重载
          store.updateToken({ accessToken, refreshToken })

          // 重试队列中的请求
          requests.forEach(cb => cb(accessToken))
          requests = []

          // 重试当前请求
          config.headers.Authorization = `Bearer ${accessToken}`
          resolve(service(config))
        })
        .catch((err) => {
          requests.forEach(cb => cb(null))
          requests = []
          handleUnauthorized()
          reject(err)
        })
        .finally(() => {
          isRefreshing = false
        })
    })
  }
  else {
    // 正在刷新中：把请求加入队列，等首次刷新成功后统一重试
    return new Promise((resolve) => {
      requests.push((token) => {
        if (token) {
          config.headers.Authorization = `Bearer ${token}`
          resolve(service(config))
        }
        else {
          resolve(Promise.reject(new Error('Token refresh failed')))
        }
      })
    })
  }
}
```

理解这个逻辑可以分 3 步：

1. **没有 RefreshToken**：
   - 调用 `handleUnauthorized()`：弹窗提示后执行 `store.expireSession()`，清空本地 Token 并跳登录。
   - 注意这里**只做本地失效、不调后端 logout**（后端 logout 是全账号级踢出，误调会把该账号其它设备一起下线）。
2. **第一次触发刷新**：
   - 设置 `isRefreshing = true`；
   - 用独立实例调 `AuthorizeApi.apiAuthV1AuthRetokenPost`（即 `POST /api/auth/v1/auth/retoken`）：
     - 成功：更新本地 Token（`setToken`）+ 同步 Pinia（`store.updateToken`），重试原请求，同时执行等待队列里的其他请求；
     - 失败：清空队列、`handleUnauthorized()` 本地失效，再 reject。
3. **刷新期间有多个请求同时 401**：
   - 后面的请求不会再次去调 retoken；
   - 而是被放入 `requests` 队列，等待第一次刷新成功后统一重试。

这样做的好处：

- 避免多次同时刷新 Token；
- 使用 RefreshToken 完成无感知续期，用户体验更平滑。

---

## 5. 前端登出流程

登出逻辑统一封装在 Pinia 的 `userStore.logout` 中：

```ts
async logout() {
  // 调用后端注销接口（生成客户端，禁止手写 URL）
  try {
    await getAuthApi().apiAuthV1AuthLogoutPost()
  }
  catch (e) {
    console.error('Logout failed:', e)
  }
  this.clearSession() // 清 Pinia + localStorage + 权限缓存/动态路由
  router.replace({ path: '/login' })
},
```

关键步骤：

1. 尝试调用后端 `POST /api/auth/v1/auth/logout`（即便失败也会继续本地清理）；
2. `clearSession()`：清空 Pinia 里的 `token`、删除 localStorage 中的 Token，并重置权限缓存与动态路由；
3. 重定向到 `/login`。

因此：

- 页面上所有“退出登录”按钮，都应该直接调用 `userStore.logout()`，避免各处自己操作 localStorage；
- 后端将来如果在 Logout 中增加更多逻辑（比如清空 RefreshToken），前端不需要改；
- 与之相对，**会话已失效**（Token 过期 / 刷新失败 / 被踢出）时走的是 `userStore.expireSession()`，只清本地、**不调后端 logout**——因为后端 logout 是全账号级踢出，误调会把该账号在其它设备上的登录一起下线。

---

## 6. 示例：在任意页面使用当前 Token

有时候你需要显式地拿到 AccessToken（比如跳转到带 Token 的外部工具页面），
可以参考 Hangfire 页面：
`clients/admin/src/pages/devtool/hangfire.vue`

```ts
import { getBaseApi } from '@/config'

const userStore = useUserStore()

function goHangfire() {
  const token = userStore?.token?.accessToken
  if (!token) {
    proxy.$message.error('尚未登录或令牌失效')
    return
  }
  window.location.href = `${getBaseApi()}/admin/hangfire?access_token=${encodeURIComponent(token)}`
}
```

要点：

- 优先从 `userStore.token` 里拿 Token，而不是直接读 localStorage；
- 如果没有 Token，就提示“未登录或 Token 失效”，而不是硬跳链接；
- 基础地址用 `getBaseApi()`（来自 `@/config`）拼接。

---

## 7. 给你的前端改造建议

如果你后续要改登录相关的前端逻辑，可以遵循这几个小原则：

1. 所有 Token 读写都经由 `utils/auth.ts`（配合 `request/index.ts` 兼容层）+ `userStore`，不要分散到各个页面。
2. 登录成功后统一走 `userStore.login`，登出统一走 `userStore.logout`，会话失效统一走 `userStore.expireSession`。
3. 新增任何需要登录的页面，只要在路由上加 `meta.requiresAuth = true` 即可。
4. 如果将来要接入“扫码登录/第三方登录”等方式：
   - 前端逻辑只需要在成功后拿到后端返回的 `{ accessToken, refreshToken, forceChangePassword }`；
   - 然后同样调用 `userStore.login(tokenObj)`，无需重复实现 Token 流程。

这样，后端认证逻辑怎么升级（刷新规则、锁定策略等），
前端基本都可以通过现有封装自动适配。
