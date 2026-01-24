import axios from 'axios'
// import { useRouter } from 'vue-router'
import { ElLoading, ElMessage } from 'element-plus'

// http请求参数
const httpConfig = {
  isRefreshing: false, // 是否正在刷新的标记
  loadingInstance: null, // 加载效果实例
  requests: [], // 重试队列，每一项将是一个待执行的函数形式
}
/*
*请求封装
*参数示例 useHttp({method:'get',url:'auth/login',data:...})
*@params {method,url,data,loading,beforeSend,progress,success,successMsg,error,complete}
*/
export function useHttp(params) {
  // 获取配置变量
  const router = useRouter()
  const runConfig = useRuntimeConfig()
  // 获取token
  const tokens = useToken().token
  // 获取axios实例
  const instance = axios.create()
  // 服务端使用内部地址 (apiBase)，客户端使用公开地址 (baseURL)
  instance.defaults.baseURL = process.server ? (runConfig.apiBase || runConfig.public.baseURL) : runConfig.public.baseURL
  // 默认超时时间调整为 5 分钟，方便调试
  instance.defaults.timeout = runConfig.public.timeout || 300000
  instance.defaults.headers = { 'content-type': 'application/json' }
  // 如果有token带上
  if (tokens && tokens.accessToken) {
    instance.defaults.headers.Authorization = `Bearer ${tokens.accessToken}`
  }
  // 标准化参数
  params.method = params.method ? params.method.toLowerCase() : 'get'

  // axios响应拦截器
  instance.interceptors.response.use(response => response, async (error) => {
    const resp = error.response
    const originalRequest = error.config

    // 场景 1: Token 过期 (401)
    if (resp?.status === 401) {
      // 如果没有 refresh token，直接跳转登录
      if (!tokens || !tokens.refreshToken) {
        process.client && ElMessage.error('认证已失效，请重新登录')
        useToken().remove()
        await router.push('/account/login')
        return Promise.reject(error)
      }

      // 如果正在刷新，进入队列
      if (!httpConfig.isRefreshing) {
        const refreshConfig = error.config
        httpConfig.isRefreshing = true

        return new Promise((resolve, reject) => {
          axios({
            method: 'post',
            url: `${runConfig.public.baseURL}/auth/retoken`,
            headers: { 'content-type': 'application/json' },
            data: { refreshToken: tokens.refreshToken },
          })
            .then(async (res) => {
              // 兼容处理：获取 data (适配后端可能返回 { data: ... } 或直接返回 ...)
              const data = res.data.data || res.data
              const { accessToken, refreshToken } = data

              if (!accessToken) {
                throw new Error('Refresh failed: No access token received')
              }

              useToken().set(accessToken, refreshToken) // 存储Token
              
              refreshConfig.headers.Authorization = `Bearer ${accessToken}`

              // 重新发送队列中的请求
              httpConfig.requests.forEach(cb => cb(accessToken))
              httpConfig.requests = []

              resolve(axios(refreshConfig)) // 直接用axios实例
            })
            .catch(async (err) => {
              // 通知队列状态
              httpConfig.requests.forEach(cb => cb(null))
              httpConfig.requests = []
              // 刷新token失败，跳转到登录页面
              process.client && ElMessage.error('认证失败，请重新登录')
              useToken().remove()
              await router.push('/account/login')
              reject(err)
            })
            .finally(() => {
              httpConfig.isRefreshing = false
            })
        })
      }
      else {
        return new Promise((resolve, reject) => {
          httpConfig.requests.push((newToken) => {
            if (newToken) {
              originalRequest.headers.Authorization = `Bearer ${newToken}`
              resolve(axios(originalRequest)) // 直接用axios实例
            }
            else {
              reject(error)
            }
          })
        })
      }
    }
    // 403: 无权限
    else if (resp?.status === 403) {
      const msg = (resp && resp.data && resp.data.message) ? resp.data.message : '您没有权限执行此操作'
      process.client && ElMessage.error(msg)
    }

    return Promise.reject(error)
  })

  // 成功回调
  const handleSuccess = (res) => {
    // console.log('res', res.headers)
    const message = {
      status: res.status,
      contentType: res.headers['content-type'],
      // headers: res.headers, // 暴露完整 headers 以支持 Content-Disposition 获取
      pagination: res.headers['x-pagination'] ? JSON.parse(res.headers['x-pagination']) : {},
      data: res.data,
    }
    // 成功消息(服务端禁用)
    if (process.client && params.successMsg) {
      ElMessage.success(params.successMsg)
    }
    if (params.success) {
      params.success(message)
    }
    return message
  }

  // 错误回调
  const handleError = (error) => {
    const resp = error.response
    let messageContent = error.message || '请求失败'
    
    // 提取错误消息 (适配 Problem Details)
    if (resp && resp.data) {
      if (resp.data.errors && typeof resp.data.errors === 'object') {
        const errorArr = []
        for (const key in resp.data.errors) {
          if (Array.isArray(resp.data.errors[key])) {
            errorArr.push(resp.data.errors[key].join('; '))
          }
        }
        if (errorArr.length > 0)
          messageContent = errorArr.join('; ')
      }
      else if (resp.data.title) {
        messageContent = resp.data.title
      }
      else if (resp.data.message) {
        messageContent = resp.data.message
      }
      else if (typeof resp.data === 'string') {
        messageContent = resp.data
      }
    }

    const message = {
      status: resp?.status,
      message: messageContent,
      data: null,
    }
    
    // 网络错误(服务端禁用)
    if (!resp) {
      process.client && ElMessage.error(`网络错误：${error.message}`)
    }
    // 状态码处理
    else if (resp.status >= 400) {
      // 401/403 已在拦截器处理，这里主要处理显示
      if (resp.status !== 401 && resp.status !== 403) {
         process.client && ElMessage.error(message.message)
      }
    }

    // 错误回调
    if (params.error)
      params.error(message)

    return message
  }

  // 抛出实例调用
  return new Promise((resolve, reject) => {
    const config = {}
    config.url = params.url
    config.method = params.method
    // 上传文件
    if (params.method === 'file') {
      config.method = 'post'
      config.headers = { 'content-type': 'multipart/form-data' }
      config.onUploadProgress = params.progress
    }
    if (params.data)
      config.data = params.data
    if (params.params)
      config.params = params.params

    // 响应类型 (如 blob)
    if (params.responseType)
      config.responseType = params.responseType

    // 加载ElLoading(服务端禁用)
    if (process.client && params.loading && !httpConfig.loadingInstance) {
      httpConfig.loadingInstance = ElLoading.service({ body: true, lock: true })
    }
    // 请求前调用
    if (params.beforeSend)
      params.beforeSend()
    // 发送请求
    instance.request(config).then((res) => {
      // 成功回调
      resolve(handleSuccess(res))
    }).catch((error) => {
      // 错误回调
      reject(handleError(error))
    }).finally(() => {
      // 完成调用
      if (params.complete)
        params.complete()
      if (httpConfig.loadingInstance)
        httpConfig.loadingInstance.close()
    })
  })
}
