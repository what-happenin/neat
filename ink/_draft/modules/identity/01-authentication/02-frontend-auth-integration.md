---
title: 前端登录 / 登出与 Token 对接指南（Neat 管理端）
---

# 前端登录 / 登出与 Token 对接指南（Neat 管理端）

> 这篇文档从“前端视角”整理：  
> - 登录页面应该怎么调后端接口？  
> - Token 保存在什么地方？  
> - axios 请求如何自动带上 Token？  
> - Token 过期后前端是怎么刷新 / 重新登录的？

主要参考代码：

- 登录页面：
  - 旧版：`admin/src/pages/login/index.vue`
  - 新版账号模块：`admin/src/pages/account/login.vue`
- Token 管理与请求封装：
  - `admin/src/request/index.js`
  - `admin/src/stores/userStore.js`
- 路由守卫：
  - `admin/src/router/index.js`

---

## 1. 整体流程总览

用一句话描述前端侧逻辑：

> 登录页提交用户名/密码 + 验证码 → 拿到 AccessToken + RefreshToken → 存到 localStorage + Pinia →  
> 之后所有 axios 请求自动在请求头带上 Authorization: Bearer xxx →  
> 如果后端返回“Token 过期”，前端自动用 RefreshToken 换新 Token →  
> 换新失败或没有 RefreshToken -> 执行 logout，跳回登录页。

可以对照下面几个关键文件一起看。

---

## 2. Token 在前端是怎么存的

核心封装在：[admin/src/request/index.js](file:///c:/Users/hongj/source/my-projects/neat/admin/src/request/index.js)

### 2.1 存储位置与格式

配置部分：

```js
const httpConfig = {
  baseApi: config.baseApi,
  tokenKey: 'dtcms_admin_token', // Token 存取的 key
  isRefreshing: false,
  requests: [] // 刷新中的重试队列
}
```

三个工具函数：

- 获取 Token：

```js
const getToken = () => {
  let tokenObj = JSON.parse(window.localStorage.getItem(httpConfig.tokenKey))
  return tokenObj ? tokenObj : {}
}
```

- 存入 Token：

```js
const setToken = (accessToken, refreshToken) => {
  let token = { 'accessToken' : accessToken, 'refreshToken' : refreshToken }
  window.localStorage.setItem(httpConfig.tokenKey, JSON.stringify(token))
}
```

- 删除 Token：

```js
const removeToken = () => {
  window.localStorage.removeItem(httpConfig.tokenKey)
}
```

也就是说：  
**Token 是以 JSON 字符串的形式保存在 `localStorage["dtcms_admin_token"]` 里**，里面有两个字段：

```json
{ "accessToken": "xxx", "refreshToken": "yyy" }
```

### 2.2 Pinia 中的用户状态

文件：[admin/src/stores/userStore.js](file:///c:/Users/hongj/source/my-projects/neat/admin/src/stores/userStore.js)

关键结构：

```js
export const useUserStore = defineStore('userStore', {
  state: () => ({
    token: http.getToken(),
  }),
  getters: {
    isLoggedIn: (state) => {
      return !!state.token.accessToken
    }
  },
  actions: {
    login(token) {
      this.token = token;
      http.setToken(token.accessToken, token.refreshToken)
      router.push({path: '/'})
    },
    async logout() {
      try {
        await http.request({ url: '/auth/logout', method: 'post' });
      } catch (e) { console.error('Logout failed:', e); }
      this.token = {};
      http.removeToken()
      router.replace({path: '/login'})
    },
  },
})
```

前端登录后的“单一事实来源”是这个 `userStore.token`，  
`isLoggedIn` 只是判断有没有 `accessToken`。

---

## 3. 登录接口如何对接

### 3.1 登录页面如何调后端

示例（账号模块登录页）：  
[admin/src/pages/account/login.vue](file:///c:/Users/hongj/source/my-projects/neat/admin/src/pages/account/login.vue)

核心逻辑（提交表单时）：

```js
proxy.$api.request({
  method: 'post',
  url: '/auth/login',
  data: datas.model, // { username, password, codeKey, codeValue }
  beforeSend() { datas.btnLoading = true },
  success(res) {
    // 保存 Token，并跳转
    let tokenObj = {
      'accessToken': res.data.accessToken,
      'refreshToken': res.data.refreshToken
    };
    userStore.login(tokenObj);
  },
  complete() { datas.btnLoading = false }
})
```

几个要点：

- 请求地址：`/auth/login`（对应后端 AuthorizeController.Login）；
- 提交数据结构要和后端 `LoginDto` 对上，包括验证码 `codeKey / codeValue`；
- 成功后，不要自己操作 localStorage，而是调用 `userStore.login`：
  - 把 token 写入 Pinia；
  - 再写入 localStorage；
  - 然后跳转到首页 `/`。

如果你以后新增别的登录页面，只要：

1. 调用同一个 `/auth/login` 或对应的登录接口；
2. 在 success 回调里同样调用 `userStore.login(tokenObj)`；  
就能复用现有的 Token 管理逻辑。

### 3.2 登录状态检查：路由守卫

文件：[admin/src/router/index.js](file:///c:/Users/hongj/source/my-projects/neat/admin/src/router/index.js)

核心逻辑：

```js
router.beforeEach((to, from, next) => {
  const store = useUserStore()

  if (to.meta.title) {
    document.title = to.meta.title
  }

  if (to.matched.some(record => record.meta.requiresAuth)) {
    if (store.isLoggedIn) {
      next()
      return
    }
    next('/login')
  } else {
    next()
  }
})
```

也就是说：

- 只有 `meta.requiresAuth = true` 的路由才检查登录；
- 如果 `store.isLoggedIn == false`，直接跳到 `/login`；
- `isLoggedIn` 本质上就是“有没有 accessToken”。

---

## 4. axios 如何自动带上 Authorization 头

所有请求封装在：[admin/src/request/index.js](file:///c:/Users/hongj/source/my-projects/neat/admin/src/request/index.js)

### 4.1 请求拦截器：自动加 Bearer Token

```js
instance.interceptors.request.use(config => {
  const accessToken = getToken().accessToken
  if (accessToken) {
    config.headers.Authorization = `Bearer ${accessToken}`
  }
  // 多语言请求头
  config.headers['Accept-Language'] = localStorage.getItem('app_lang') || 'zh-CN'
  return config
}, error => Promise.reject(error))
```

这意味着：

- 只要 `localStorage` 里有 Token，每个请求都会自动带上：
  - `Authorization: Bearer {accessToken}`
- 页面代码层面，无需每次手动设置 Authorization 头。

### 4.2 响应拦截器：处理 Token 过期

```js
instance.interceptors.response.use(response => {
  return response;
}, error => {
  let resp = error.response
  if (resp && resp.status === 401 && resp.headers['token-expired']) {
    return refreshToken(error)
  }
  return Promise.reject(error)
});
```

约定：

- 如果后端认为 Token 已过期或无效，会返回：
  - HTTP 状态码：401
  - 响应头：`token-expired: true`（或类似的标记）
- 前端拦截到这种响应后，不会立刻跳登录，而是先尝试 `refreshToken(error)`。

### 4.3 刷新 Token 的前端实现

函数 `refreshToken` 定义在同一文件：

```js
const refreshToken = (error) => {
  const store = useUserStore()
  const config = error.response.config
  let reToken = getToken().refreshToken

  if (!reToken) {
    store.logout()
    return Promise.reject(error)
  }

  if (!httpConfig.isRefreshing) {
    httpConfig.isRefreshing = true
    return new Promise((resolve, reject) => {
      instance.post('/auth/retoken', { 'refreshToken': reToken }).then(res => {
        config.headers.Authorization = `Bearer ${res.data.accessToken}`
        setToken(res.data.accessToken, res.data.refreshToken)

        httpConfig.requests.forEach(cb => cb(res.data.accessToken))
        httpConfig.requests = []
        resolve(axios(config))
      }).catch(err => {
        reject(err)
      }).finally(() => {
        httpConfig.isRefreshing = false
      })
    })
  } else {
    return new Promise((resolve) => {
      httpConfig.requests.push((accessToken) => {
        config.headers.Authorization = `Bearer ${accessToken}`;
        resolve(axios(config));
      })
    })
  }
}
```

理解这个逻辑可以分 3 步：

1. **没有 RefreshToken**：  
   - 调用 `store.logout()`，清空本地 Token，跳登录。
2. **第一次触发刷新**：
   - 设置 `isRefreshing = true`；
   - 调用 `/auth/retoken`：
     - 成功：更新本地 Token（`setToken`），重试原请求；  
       同时执行等待队列里的其他请求；
     - 失败：直接 reject，外部可以再走统一errors提示。
3. **刷新期间有多个请求同时 401**：
   - 后面的请求不会再次去调 `/auth/retoken`；
   - 而是被放入 `requests` 队列，等待第一次刷新成功后统一重试。

这样做的好处：

- 避免多次同时刷新 Token；
- 使用 RefreshToken 完成无感知续期，用户体验更平滑。

---

## 5. 前端登出流程

登出逻辑统一封装在 Pinia 的 `userStore.logout` 中：

```js
async logout() {
  try {
    await http.request({
      url: '/auth/logout',
      method: 'post'
    });
  } catch (e) {
    console.error('Logout failed:', e);
  }
  this.token = {};
  http.removeToken()
  router.replace({path: '/login'})
},
```

关键步骤：

1. 尝试调用后端 `/auth/logout`（即便失败也会继续本地清理）；
2. 清空 Pinia 里的 `token`；
3. 删除 localStorage 中的 Token；
4. 重定向到 `/login`。

因此：

- 页面上所有“退出登录”按钮，都应该直接调用 `userStore.logout()`，避免各处自己操作 localStorage；
- 后端将来如果在 Logout 中增加更多逻辑（比如清空 RefreshToken），前端不需要改。

---

## 6. 示例：在任意页面使用当前 Token

有时候你需要显式地拿到 AccessToken（比如跳转到带 Token 的外部工具页面），  
可以参考 Hangfire 页面：  
[admin/src/pages/devtool/hangfire.vue](file:///c:/Users/hongj/source/my-projects/neat/admin/src/pages/devtool/hangfire.vue)

```js
const userStore = useUserStore()

const goHangfire = () => {
  const token = userStore?.token?.accessToken
  if (!token) {
    proxy.$message.error('尚未登录或令牌失效')
    return
  }
  window.location.href = `${config.baseApi}/admin/hangfire?access_token=${encodeURIComponent(token)}`
}
```

要点：

- 优先从 `userStore.token` 里拿 Token，而不是直接读 localStorage；
- 如果没有 Token，就提示“未登录或 Token 失效”，而不是硬跳链接。

---

## 7. 给你的前端改造建议

如果你后续要改登录相关的前端逻辑，可以遵循这几个小原则：

1. 所有 Token 读写都经由 `request/index.js` + `userStore`，不要分散到各个页面。
2. 登录成功后统一走 `userStore.login`，登出统一走 `userStore.logout`。
3. 新增任何需要登录的页面，只要在路由上加 `meta.requiresAuth = true` 即可。
4. 如果将来要接入“扫码登录/第三方登录”等方式：
   - 前端逻辑只需要在成功回调中拿到后端返回的 `{ accessToken, refreshToken }`；
   - 然后同样调用 `userStore.login(tokenObj)`，无需重复实现 Token 流程。

这样，后端认证逻辑怎么升级（刷新规则、锁定策略等），  
前端基本都可以通过现有封装自动适配。  

