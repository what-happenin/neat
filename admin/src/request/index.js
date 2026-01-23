import { ElLoading, ElMessage } from 'element-plus'
import { getToken, removeToken, setToken } from '../utils/auth.js'
import { loadEditor, loadFile, replaceEditor } from '../utils/tools.js'
import service from './http.js'
import config from '/public/config.js'

/**
 * [兼容层] 基于 http.js 重构的 request 封装
 * 保持原有 API 签名，但内核替换为 http.js 以统一拦截器和认证逻辑
 */

export default {
  // API地址
  baseApi: config.baseApi,
  // 获取Token
  getToken,
  // 存入Token
  setToken,
  // 删除Token
  removeToken,
  // 转换成绝对地址（支持本地/OSS 单活）
  loadFile,
  // 将编辑器图片视频转换成绝对地址
  loadEditor,
  // 将编辑器图片视频转换成相对地址
  replaceEditor,

  /* 兼容旧版 request 方法
	* @param {method,url,data,loading,beforeSend,progress,success,successMsg,error,complete,completeMsg}
	*/
  request: (params) => {
    // 1. Loading 处理
    const loadingInstance = params.loading ? ElLoading.service({ body: true, lock: true }) : null

    // 2. BeforeSend 回调
    if (params.beforeSend)
      params.beforeSend()

    // 3. 参数转换
    const method = params.method ? params.method.toLowerCase() : 'get'

    // 构造 http.js (Axios) 配置
    const axiosConfig = {
      url: params.url,
      method,
      returnRaw: true, // 关键：要求 http.js 返回完整响应对象，保持兼容
    }

    // 数据参数映射
    if (method === 'get' || method === 'delete') {
      axiosConfig.params = params.params || params.data
    }
    else if (method === 'post' || method === 'put' || method === 'patch') {
      axiosConfig.data = params.data
    }

    // 特殊方法处理
    if (method === 'file') {
      axiosConfig.method = 'post'
      axiosConfig.headers = { 'Content-Type': 'multipart/form-data' }
      if (params.progress)
        axiosConfig.onUploadProgress = params.progress
    }
    else if (method === 'down') {
      axiosConfig.method = 'get'
      axiosConfig.responseType = 'blob'
      axiosConfig.params = params.params || params.data
    }

    // 4. 发起请求
    return new Promise((resolve, reject) => {
      service(axiosConfig)
        .then((res) => {
          if (loadingInstance)
            loadingInstance.close()

          // 兼容旧版 callback 逻辑
          // http.js 在 returnRaw=true 时返回的是 axios response object

          // 成功判断 (旧版逻辑: status 200/204)
          if (res.status === 200 || res.status === 204) {
            if (params.successMsg) {
              ElMessage.success(params.successMsg)
            }
            if (params.success)
              params.success(res)
            resolve(res)
          }
          else {
            // 理论上 axios 拦截器会拦截非 2xx，但保留此逻辑以防万一
            ElMessage.error(res.data?.message || '请求失败')
            if (params.error)
              params.error(res)
            // resolve(res) // 旧版这里似乎也是 resolve? 不，旧版 else 调用 callback 后结束，没有 reject
            // 但为了 await 生效，通常应该 reject 或 resolve。旧版 callback(res) 后 resolve(res)
            resolve(res)
          }
        })
        .catch((err) => {
          if (loadingInstance)
            loadingInstance.close()

          // 错误处理已经在 http.js 拦截器中统一处理了 (ElMessage)
          // 这里只需要触发回调

          if (params.error)
            params.error(err)

          // 触发 complete (错误时也触发)
          if (params.complete)
            params.complete(err)

          reject(err)
        })
        .finally(() => {
          // 成功时的 complete
          if (params.complete)
            params.complete()
        })
    })
  },
}
