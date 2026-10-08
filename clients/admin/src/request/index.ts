import { getToken, removeToken, setToken } from '../utils/auth'
import { loadEditor, loadFile, replaceEditor } from '../utils/url/file-url'
import config from '/public/config.js'

/**
 * [兼容层] 工具方法集合
 * 请求请直接使用 http.ts 导出的 axios 实例，或经由 client-factory 生成的 API 方法。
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
}
